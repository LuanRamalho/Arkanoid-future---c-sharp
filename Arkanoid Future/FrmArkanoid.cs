using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ArkanoidFuture
{
    public partial class FrmArkanoid : Form
    {
        // --- Entidades do Jogo ---
        private List<Block> blocks = new List<Block>();
        private List<Ball> balls = new List<Ball>();
        private List<Laser> activeLasers = new List<Laser>();
        private List<Bonus> activeBonuses = new List<Bonus>();
        private List<Bonus> activePowerups = new List<Bonus>(); // Gerenciador de expiração (15s)
        private Rectangle paddle = new Rectangle(0, 0, 180, 22);

        // --- Recursos e Motor ---
        private Image backgroundImage;
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private int currentScore = 0;
        private int highscore = 0;
        private int lives = 3;

        // --- Estados de Power-up ---
        private bool hasLaserPowerup = false;
        private bool hasPowerBallMode = false;
        private DateTime lastLaserShot = DateTime.Now;
        private TimeSpan laserCooldown = TimeSpan.FromMilliseconds(200);

        public FrmArkanoid()
        {
            // Configurações de Fullscreen e Performance
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.Cursor = Cursors.Cross;
            this.BackColor = Color.Black;

            // Carregamento de Background
            try {
                backgroundImage = Image.FromFile("arkanoid future.png");
            } catch {
                backgroundImage = new Bitmap(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
            }

            highscore = Highscore.Load();

            this.Load += (s, e) => {
                InitLevel();
                gameTimer.Interval = 16; // ~60 FPS
                gameTimer.Tick += GameLoop;
                gameTimer.Start();
            };
        }

        private void InitLevel()
        {
            blocks.Clear();
            balls.Clear();
            activeLasers.Clear();
            activeBonuses.Clear();
            activePowerups.Clear();
            
            // Reset de Estados
            hasLaserPowerup = false;
            hasPowerBallMode = false;
            paddle.Width = 180;

            // Configuração: 15 colunas x 12 linhas
            int cols = 15;
            int rows = 12;
            float screenWidth = (float)this.ClientRectangle.Width;
            float blockW = screenWidth / cols;
            int blockH = 32;
            int topOffset = 100;

            Color[] rowColors = { 
                Color.Magenta, Color.Cyan, Color.Lime, Color.Yellow, 
                Color.OrangeRed, Color.DeepSkyBlue, Color.Purple, Color.Gold,
                Color.SpringGreen, Color.HotPink, Color.Turquoise, Color.Crimson
            };

            for (int r = 0; r < rows; r++)
            {
                Color rowColor = rowColors[r % rowColors.Length];
                int points = (rows - r) * 10;

                for (int c = 0; c < cols; c++)
                {
                    blocks.Add(new Block(
                        (int)(c * blockW), 
                        r * blockH + topOffset, 
                        (int)Math.Ceiling(blockW), 
                        blockH, 
                        rowColor, 
                        points
                    ));
                }
            }

            // Posicionamento Inicial
            paddle.Y = this.Height - 80;
            paddle.X = (this.Width / 2) - (paddle.Width / 2);
            balls.Add(new Ball(this.Width / 2, paddle.Y - 50));
        }

        private void GameLoop(object sender, EventArgs e)
        {
            UpdatePhysics();
            this.Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            paddle.X = e.X - (paddle.Width / 2);
            if (paddle.Left < 0) paddle.X = 0;
            if (paddle.Right > this.Width) paddle.X = this.Width - paddle.Width;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (hasLaserPowerup && e.Button == MouseButtons.Left)
            {
                if (DateTime.Now - lastLaserShot > laserCooldown)
                {
                    activeLasers.Add(new Laser(paddle.Left + 15, paddle.Top));
                    activeLasers.Add(new Laser(paddle.Right - 15, paddle.Top));
                    lastLaserShot = DateTime.Now;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighSpeed;

            // 1. Fundo
            g.DrawImage(backgroundImage, 0, 0, this.Width, this.Height);

            // 2. Blocos
            foreach (var b in blocks.Where(x => !x.IsDestroyed))
            {
                using (SolidBrush br = new SolidBrush(b.Color))
                    g.FillRectangle(br, b.Rect);
                g.DrawRectangle(Pens.Black, b.Rect);
            }

            // 3. Bônus Caindo
            foreach (var bns in activeBonuses)
            {
                using (SolidBrush br = new SolidBrush(bns.ItemColor))
                    g.FillEllipse(br, bns.Rect);
            }

            // 4. Lasers e Paleta
            foreach (var l in activeLasers)
                g.FillRectangle(Brushes.Red, l.Rect);

            g.FillRectangle(Brushes.Cyan, paddle);

            // 5. Bolas (Cor muda no modo PowerBall)
            foreach (var ball in balls)
            {
                Brush ballBrush = hasPowerBallMode ? Brushes.Orange : Brushes.White;
                g.FillEllipse(ballBrush, ball.Rect);
            }

            // 6. HUD (Vidas e Score)
            string hud = $"SCORE: {currentScore:D6}  |  RECORD: {highscore:D6}  |  LIVES: {lives}";
            using (Font f = new Font("Segoe UI", 22, FontStyle.Bold))
            {
                e.Graphics.DrawString(hud, f, Brushes.Black, 22, 22);
                e.Graphics.DrawString(hud, f, Brushes.Yellow, 20, 20);
            }

            if (activePowerups.Count > 0)
            {
                e.Graphics.DrawString("POWER-UP ACTIVE!", new Font("Segoe UI", 12, FontStyle.Italic), Brushes.Cyan, 20, 65);
            }
        }

        private void UpdatePhysics()
        {
            // --- GESTÃO DE TEMPO DOS BÔNUS (15s) ---
            for (int i = activePowerups.Count - 1; i >= 0; i--)
            {
                if ((DateTime.Now - activePowerups[i].ActivatedAt).TotalSeconds > 15)
                {
                    var p = activePowerups[i];
                    if (p.Type == BonusType.ExpandPaddle) paddle.Width = 180;
                    if (p.Type == BonusType.Laser) hasLaserPowerup = false;
                    if (p.Type == BonusType.PowerBall) hasPowerBallMode = false;
                    activePowerups.RemoveAt(i);
                }
            }

            // --- FÍSICA DOS LASERS ---
            for (int i = activeLasers.Count - 1; i >= 0; i--)
            {
                activeLasers[i].Update();
                if (activeLasers[i].Rect.Bottom < 0) { activeLasers.RemoveAt(i); continue; }

                foreach (var b in blocks.Where(x => !x.IsDestroyed))
                {
                    if (activeLasers[i].Rect.IntersectsWith(b.Rect))
                    {
                        b.IsDestroyed = true;
                        currentScore += b.Points;
                        activeLasers.RemoveAt(i);
                        break;
                    }
                }
            }

            // --- FÍSICA DAS BOLAS E COLISÕES ---
            for (int i = balls.Count - 1; i >= 0; i--)
            {
                var ball = balls[i];
                
                // Predição Anti-Tunneling
                RectangleF nextPos = ball.Rect;
                nextPos.X += ball.VelocityX;
                nextPos.Y += ball.VelocityY;

                // Colisão com Paleta
                if (ball.VelocityY > 0 && (ball.Rect.IntersectsWith(paddle) || nextPos.IntersectsWith(paddle)))
                {
                    ball.Rect.Y = paddle.Top - ball.Rect.Height - 1;
                    float paddleCenter = paddle.X + (paddle.Width / 2f);
                    float ballCenter = ball.Rect.X + (ball.Rect.Width / 2f);
                    float hitOffset = (ballCenter - paddleCenter) / (paddle.Width / 2f);
                    
                    ball.VelocityX = ball.Speed * 0.8f * hitOffset;
                    float vx2 = ball.VelocityX * ball.VelocityX;
                    float s2 = ball.Speed * ball.Speed;
                    ball.VelocityY = -(float)Math.Sqrt(Math.Max(1f, s2 - vx2));
                    continue;
                }

                ball.Update();

                // Paredes
                if (ball.Rect.Left < 0 || ball.Rect.Right > this.Width) ball.BounceX();
                if (ball.Rect.Top < 0) ball.BounceY();

                // Queda da Bola (Sistema de Vidas)
                if (ball.Rect.Top > this.Height)
                {
                    balls.RemoveAt(i);
                    if (balls.Count == 0)
                    {
                        lives--;
                        if (lives > 0)
                        {
                            balls.Add(new Ball(this.Width / 2, paddle.Y - 60));
                            ResetCurrentPowerups();
                        }
                    }
                    continue;
                }

                // Colisão com Blocos (Modo PowerBall "Rasgar")
                foreach (var b in blocks.Where(x => !x.IsDestroyed))
                {
                    if (ball.Rect.IntersectsWith(b.Rect))
                    {
                        b.IsDestroyed = true;
                        currentScore += b.Points;
                        
                        // Drop Aleatório
                        if (new Random().Next(100) < 15)
                            activeBonuses.Add(new Bonus(b.Rect.X, b.Rect.Y, (BonusType)new Random().Next(4)));

                        if (!hasPowerBallMode) { ball.BounceY(); break; }
                    }
                }
            }

            // --- BÔNUS CAINDO ---
            for (int i = activeBonuses.Count - 1; i >= 0; i--)
            {
                activeBonuses[i].Update();
                if (activeBonuses[i].Rect.IntersectsWith(paddle))
                {
                    var b = activeBonuses[i];
                    b.ActivatedAt = DateTime.Now;
                    activePowerups.Add(b);
                    ApplyBonusEffect(b.Type);
                    activeBonuses.RemoveAt(i);
                }
                else if (activeBonuses[i].Rect.Top > this.Height) activeBonuses.RemoveAt(i);
            }

            // --- Condições de Fim ---
            if (lives <= 0) { gameTimer.Stop(); MessageBox.Show("GAME OVER!"); this.Close(); }
            if (blocks.All(x => x.IsDestroyed)) InitLevel();
            if (currentScore > highscore) 
            {
                highscore = currentScore;
                // Salva instantaneamente no JSON para não perder em caso de crash ou fecho inesperado
                Highscore.Save(highscore); 
            }

            if (lives <= 0) 
            {
                gameTimer.Stop();
                // Garantia final de salvamento
                Highscore.Save(highscore); 
                MessageBox.Show($"GAME OVER! Pontuação Final: {currentScore}");
                this.Close();
            }
        }

        private void ApplyBonusEffect(BonusType type)
        {
            switch (type)
            {
                case BonusType.ExpandPaddle: paddle.Width = 350; break;
                case BonusType.Laser: hasLaserPowerup = true; break;
                case BonusType.PowerBall: hasPowerBallMode = true; break;
                case BonusType.ExtraBall:
                    if (balls.Count > 0)
                    {
                        balls.Add(new Ball(paddle.X, paddle.Y - 50) { VelocityX = -5 });
                        balls.Add(new Ball(paddle.Right, paddle.Y - 50) { VelocityX = 5 });
                    }
                    break;
            }
        }

        private void ResetCurrentPowerups()
        {
            hasLaserPowerup = false;
            hasPowerBallMode = false;
            paddle.Width = 180;
            activePowerups.Clear();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) this.Close();
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}