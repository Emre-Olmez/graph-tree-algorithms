namespace AlgoritmaOdevleriWinForms;

public sealed class MainForm : Form
{
    public MainForm()
    {
        Text = "Algoritma Ödevleri";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(420, 340);
        MinimumSize = new Size(420, 340);

        var titleLabel = new Label
        {
            Text = "Algoritma Ödevleri Ana Menü",
            Dock = DockStyle.Top,
            Height = 50,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font.FontFamily, 13, FontStyle.Bold)
        };

        var buttonPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(20)
        };

        for (var i = 0; i < 5; i++)
        {
            buttonPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        }

        buttonPanel.Controls.Add(CreateButton("Soru 1 - İkili Ağaç", () => new Question1Form().ShowDialog(this)), 0, 0);
        buttonPanel.Controls.Add(CreateButton("Soru 2 - Kırmızı Siyah Ağaç", () => new Question2Form().ShowDialog(this)), 0, 1);
        buttonPanel.Controls.Add(CreateButton("Soru 3 - Hızlı Tren Otomasyonu", () => new Question3Form().ShowDialog(this)), 0, 2);
        buttonPanel.Controls.Add(CreateButton("Soru 4 - Gül Kremi Rota Planlama", () => new Question4Form().ShowDialog(this)), 0, 3);
        buttonPanel.Controls.Add(CreateButton("Soru 11 - Ağ Güvenliği Graf Analizi", () => new Question11Form().ShowDialog(this)), 0, 4);

        Controls.Add(buttonPanel);
        Controls.Add(titleLabel);
    }

    private Button CreateButton(string text, Action onClick)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Height = 42
        };

        button.Click += (_, _) => onClick();
        return button;
    }
}
