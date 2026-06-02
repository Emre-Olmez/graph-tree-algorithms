namespace AlgoritmaOdevleriWinForms;

// Agac ve graf cizimlerinde flicker azaltmak icin kullanilan panel.
public sealed class CanvasPanel : Panel
{
    public CanvasPanel()
    {
        // Cizimi once tampon bellekte yapip sonra ekrana verir.
        DoubleBuffered = true;

        // Boyut degisince yeniden cizim ister.
        ResizeRedraw = true;

        // Tum cizim formlarinda ortak beyaz arka plan kullanilir.
        BackColor = Color.White;
    }
}
