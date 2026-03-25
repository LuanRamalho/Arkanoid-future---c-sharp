using System.Drawing;

namespace ArkanoidFuture {
    public class Laser {
        public RectangleF Rect;
        public float Speed = 15f; // Laser é rápido
        public bool IsActive = true;

        public Laser(float x, float y) {
            // Um retângulo fino e alto, saindo da posição da paleta
            Rect = new RectangleF(x - 2, y - 20, 4, 20);
        }

        public void Update() {
            Rect.Y -= Speed; // Sobe
            // Desativa se sair da tela
            if (Rect.Bottom < 0) {
                IsActive = false;
            }
        }
    }
}