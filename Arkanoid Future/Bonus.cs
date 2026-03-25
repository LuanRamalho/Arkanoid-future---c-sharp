using System;
using System.Drawing;

namespace ArkanoidFuture
{
    public enum BonusType { ExtraBall, ExpandPaddle, Laser, PowerBall }

    public class Bonus
    {
        public RectangleF Rect;
        public BonusType Type;
        public float Speed = 4f;
        public bool IsActive = true;
        public Color ItemColor;
        public DateTime ActivatedAt; // [NOVO] Rastreia o início do efeito

        public Bonus(float x, float y, BonusType type)
        {
            Type = type;
            Rect = new RectangleF(x, y, 25, 25);
            ItemColor = type switch
            {
                BonusType.ExtraBall => Color.White,
                BonusType.ExpandPaddle => Color.DeepSkyBlue,
                BonusType.Laser => Color.Red,
                _ => Color.Yellow
            };
        }

        public void Update() { Rect.Y += Speed; }
    }
}