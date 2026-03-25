using System;
using System.Drawing;

namespace ArkanoidFuture {
    public class Ball {
        public RectangleF Rect;
        public float VelocityX;
        public float VelocityY;
        //Aumente esse valor para aumentar a velocidade da bola
        public float Speed = 25f; 
        public bool IsPowerBall = false; // [NOVO] Se true, não rebate ao colidir com blocos

        public Ball(float x, float y) {
            // Aumente esse valor para a bola ficar maior
            float size = 30f; 
            Rect = new RectangleF(x - size / 2, y - size / 2, size, size);
            
            VelocityX = 4f;
            VelocityY = -Speed;
        }

        public void Update() {
            Rect.X += VelocityX;
            Rect.Y += VelocityY;
        }

        public void BounceX() { VelocityX *= -1; }
        public void BounceY() { VelocityY *= -1; }
    }
}