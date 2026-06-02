namespace AlgoritmaOdevleriWinForms;

// Uygulamanin giris noktasi.
static class Program
{
    [STAThread]
    static void Main()
    {
        // WinForms altyapisini varsayilan ayarlariyla baslatir.
        ApplicationConfiguration.Initialize();
        // Kullaniciya ilk olarak ana menu formunu gosterir.
        Application.Run(new MainForm());
    }
}
