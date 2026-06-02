namespace AlgoritmaOdevleriWinForms;

// Uygulamadaki tum soru ekranlarini acan ana menu formu.
public sealed class MainForm : Form
{
    public MainForm()
    {
        // Pencerenin temel gorunum ayarlari.
        Text = "Algoritma Ã–devleri";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(420, 340);
        MinimumSize = new Size(420, 340);

        // Kullaniciya ekranin ne oldugunu anlatan ust baslik.
        var titleLabel = new Label
        {
            Text = "Algoritma Ã–devleri Ana MenÃ¼",
            Dock = DockStyle.Top,
            Height = 50,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font.FontFamily, 13, FontStyle.Bold)
        };

        // Butonlari tek sutunda ve esit araliklarla dizen kapsayici panel.
        var buttonPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(20)
        };

        // Bes soru secenegi icin bes esit satir olusturulur.
        for (var i = 0; i < 5; i++)
        {
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        }

        // Her buton ilgili soru formunu modal olarak acar.
        buttonPanel.Controls.Add(CreateButton("Soru 1 - Ä°kili AÄŸaÃ§", () => new Question1Form().ShowDialog(this)), 0, 0);
        buttonPanel.Controls.Add(CreateButton("Soru 2 - KÄ±rmÄ±zÄ± Siyah AÄŸaÃ§", () => new Question2Form().ShowDialog(this)), 0, 1);
        buttonPanel.Controls.Add(CreateButton("Soru 3 - HÄ±zlÄ± Tren Otomasyonu", () => new Question3Form().ShowDialog(this)), 0, 2);
        buttonPanel.Controls.Add(CreateButton("Soru 4 - GÃ¼l Kremi Rota Planlama", () => new Question4Form().ShowDialog(this)), 0, 3);
        buttonPanel.Controls.Add(CreateButton("Soru 11 - AÄŸ GÃ¼venliÄŸi Graf Analizi", () => new Question11Form().ShowDialog(this)), 0, 4);

        // Son olarak olusturulan kontroller forma eklenir.
        Controls.Add(buttonPanel);
        Controls.Add(titleLabel);
    }

    // Tekrar eden buton kurulumunu tek bir yardimci metoda toplar.
    private Button CreateButton(string text, Action onClick)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Height = 42
        };

        // Olay baglandiginda ilgili formu acma davranisi tetiklenir.
        button.Click += (_, _) => onClick();
        return button;
    }
}
