using ArkanoidFuture; // Garante que ele enxergue a classe do jogo

namespace Arkanoid_Future;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Alterado de Form1 para FrmArkanoid
        Application.Run(new FrmArkanoid()); 
    }    
}