using System.Drawing.Drawing2D;

namespace AlgoritmaOdevleriWinForms;

// Red-Black Tree islemlerini arayuz uzerinden gosteren form.
public sealed class Question2Form : Form
{
    // Ekleme, silme ve arama islemlerinin uygulandigi dengeli agac.
    private readonly RedBlackTree _tree = new();

    // Kullanici girdi degeri.
    private readonly TextBox _valueTextBox = new();

    // Dolasim sonucunu gosterir.
    private readonly TextBox _outputTextBox = new();

    // Son yapilan islem hakkinda bilgi verir.
    private readonly Label _statusLabel = new();

    // Agacin cizildigi panel.
    private readonly CanvasPanel _canvas = new();

    // Aranan dugum bulunduysa cevresi vurgulanir.
    private int? _highlightValue;

    public Question2Form()
    {
        Text = "Soru 2 - KÄ±rmÄ±zÄ± Siyah AÄŸaÃ§";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1100, 700);

        // Ust kisimda komutlar ve girdiler tutulur.
        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 95,
            Padding = new Padding(10)
        };

        _valueTextBox.Width = 80;

        // Dolasim ve bilgi ciktilari alt kisimda tutulur.
        _outputTextBox.Dock = DockStyle.Bottom;
        _outputTextBox.Multiline = true;
        _outputTextBox.Height = 120;
        _outputTextBox.ReadOnly = true;
        _outputTextBox.ScrollBars = ScrollBars.Vertical;

        _statusLabel.AutoSize = true;
        _statusLabel.Padding = new Padding(8, 10, 0, 0);

        // Cizim olayi forma ozel agac cizim metoduna baglanir.
        _canvas.Dock = DockStyle.Fill;
        _canvas.Paint += CanvasOnPaint;

        topPanel.Controls.Add(new Label { Text = "DeÄŸer:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_valueTextBox);
        topPanel.Controls.Add(CreateButton("Ekle", AddValue));
        topPanel.Controls.Add(CreateButton("Sil", DeleteValue));
        topPanel.Controls.Add(CreateButton("Ara", SearchValue));
        topPanel.Controls.Add(CreateButton("Preorder", () => ShowTraversal("Preorder", _tree.Preorder())));
        topPanel.Controls.Add(CreateButton("Inorder", () => ShowTraversal("Inorder", _tree.Inorder())));
        topPanel.Controls.Add(CreateButton("Postorder", () => ShowTraversal("Postorder", _tree.Postorder())));
        topPanel.Controls.Add(CreateButton("Temizle", ClearAll));
        topPanel.Controls.Add(_statusLabel);

        Controls.Add(_canvas);
        Controls.Add(_outputTextBox);
        Controls.Add(topPanel);
    }

    // Buton olusturma mantigi tek yerde tutulur.
    private Button CreateButton(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            Margin = new Padding(6)
        };

        button.Click += (_, _) => action();
        return button;
    }

    // Girilen degeri Red-Black Tree'ye ekler.
    private void AddValue()
    {
        if (!TryReadValue(out var value))
        {
            return;
        }

        _tree.Insert(value);
        _highlightValue = null;
        _statusLabel.Text = $"{value} eklendi.";
        ShowTraversal("Inorder", _tree.Inorder());
        _canvas.Invalidate();
    }

    // Girilen degeri agactan siler.
    private void DeleteValue()
    {
        if (!TryReadValue(out var value))
        {
            return;
        }

        _tree.Delete(value);
        _highlightValue = null;
        _statusLabel.Text = $"{value} silme iÅŸlemi uygulandÄ±.";
        ShowTraversal("Inorder", _tree.Inorder());
        _canvas.Invalidate();
    }

    // Girilen degeri arar ve varsa cizimde isaretler.
    private void SearchValue()
    {
        if (!TryReadValue(out var value))
        {
            return;
        }

        var found = _tree.Contains(value);
        _highlightValue = found ? value : null;
        _statusLabel.Text = found ? $"{value} bulundu." : $"{value} bulunamadÄ±.";
        _canvas.Invalidate();
    }

    // Agaci ve ciktlari temizler.
    private void ClearAll()
    {
        _tree.Clear();
        _highlightValue = null;
        _outputTextBox.Clear();
        _statusLabel.Text = "AÄŸaÃ§ temizlendi.";
        _canvas.Invalidate();
    }

    // Metin kutusundaki degeri tam sayiya cevirir.
    private bool TryReadValue(out int value)
    {
        if (!int.TryParse(_valueTextBox.Text, out value))
        {
            MessageBox.Show("LÃ¼tfen tam sayÄ± giriniz.");
            return false;
        }

        return true;
    }

    // Dolasim sonucunu okunur formatta yazar.
    private void ShowTraversal(string title, IEnumerable<int> values)
    {
        _outputTextBox.Text = $"{title}: {string.Join(" -> ", values)}";
    }

    // Form yeniden boyandiginda tum agac cizilir.
    private void CanvasOnPaint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Color.White);

        // Sentinel kok ise agac gercekten bostur.
        if (_tree.Root == _tree.Nil)
        {
            e.Graphics.DrawString("AÄŸaÃ§ boÅŸ.", Font, Brushes.Gray, 20, 20);
            return;
        }

        DrawNode(e.Graphics, _tree.Root, 30, _canvas.Width - 30, 40);
    }

    // RB Tree dugumlerini renkleriyle birlikte cizer.
    private void DrawNode(Graphics graphics, RedBlackNode node, int leftBound, int rightBound, int y)
    {
        if (node == _tree.Nil)
        {
            return;
        }

        var x = (leftBound + rightBound) / 2;
        var radius = 20;
        var childY = y + 80;

        // Sol alt agac ve baglantisi.
        if (node.Left != _tree.Nil)
        {
            var leftChildX = (leftBound + x) / 2;
            graphics.DrawLine(Pens.Black, x, y, leftChildX, childY);
            DrawNode(graphics, node.Left, leftBound, x, childY);
        }

        // Sag alt agac ve baglantisi.
        if (node.Right != _tree.Nil)
        {
            var rightChildX = (x + rightBound) / 2;
            graphics.DrawLine(Pens.Black, x, y, rightChildX, childY);
            DrawNode(graphics, node.Right, x, rightBound, childY);
        }

        var rect = new Rectangle(x - radius, y - radius, radius * 2, radius * 2);

        // Dugumun dolgu rengi RB agactaki gercek rengini temsil eder.
        var fillColor = node.Color == NodeColor.Red ? Color.IndianRed : Color.Black;
        using var fillBrush = new SolidBrush(fillColor);
        graphics.FillEllipse(fillBrush, rect);

        // Arama sonucu bulunan dugumun kenari altin sari cizilir.
        using var outlinePen = new Pen(node.Value == _highlightValue ? Color.Gold : Color.DimGray, node.Value == _highlightValue ? 3 : 1);
        graphics.DrawEllipse(outlinePen, rect);

        // Dugum degeri koyu zeminlerde okunabilsin diye beyaz yazilir.
        var text = node.Value.ToString();
        var textSize = graphics.MeasureString(text, Font);
        graphics.DrawString(text, Font, Brushes.White, x - textSize.Width / 2, y - textSize.Height / 2);
    }
}
