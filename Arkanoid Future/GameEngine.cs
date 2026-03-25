using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ArkanoidFuture
{
    public static class GameEngine
    {
        private static Random rnd = new Random();

        // Processa a colisão da bola com os blocos e decide se dropa bônus
        public static bool CheckBlockCollision(Ball ball, List<Block> blocks, List<Bonus> activeBonuses, ref int score)
        {
            foreach (var block in blocks.Where(b => !b.IsDestroyed))
            {
                if (ball.Rect.IntersectsWith(block.Rect))
                {
                    block.IsDestroyed = true;
                    score += block.Points;
                    ball.BounceY();

                    // Chance de 15% de dropar um bônus
                    if (rnd.Next(0, 100) < 15)
                    {
                        Array values = Enum.GetValues(typeof(BonusType));
                        BonusType randomType = (BonusType)values.GetValue(rnd.Next(values.Length));
                        activeBonuses.Add(new Bonus(block.Rect.X + 10, block.Rect.Y, randomType));
                    }
                    return true;
                }
            }
            return false;
        }

        // Processa se a paleta pegou um bônus
        public static void CheckBonusCollection(Rectangle paddle, List<Bonus> bonuses, Action<BonusType> applyEffect)
        {
            for (int i = bonuses.Count - 1; i >= 0; i--)
            {
                if (bonuses[i].Rect.IntersectsWith(paddle))
                {
                    applyEffect(bonuses[i].Type);
                    bonuses.RemoveAt(i);
                }
                else if (bonuses[i].Rect.Top > 2000) // Remove se sair da tela (ajuste conforme resolução)
                {
                    bonuses.RemoveAt(i);
                }
            }
        }
    }
}