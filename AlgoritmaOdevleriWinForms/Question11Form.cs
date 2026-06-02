using System.Drawing.Drawing2D;

namespace AlgoritmaOdevleriWinForms;

// Bir ag grafi uzerindeki kritik dugumleri bulan analiz formu.
public sealed class Question11Form : Form
{
    // Ornek ag topolojisi burada tutulur.
    private readonly WeightedGraph _graph = new();

    // Grafin cizildigi panel.
    private readonly CanvasPanel _canvas = new();

    // Analiz sonucunun metin olarak gosterildigi alan.
    private readonly TextBox _outputTextBox = new();

    // Articulation point olarak bulunan dugumler.
    private HashSet<int> _criticalNodes = new();

    public Question11Form()
    {
        Text = "Soru 11 - AÄŸ GÃ¼venliÄŸi SaldÄ±rÄ± Analizi";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 700);

        // Form acildiginda ornek kurumsal ag kurulumu hazirlanir.
        BuildSampleNetwork();

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 70,
            Padding = new Padding(10)
        };

        topPanel.Controls.Add(CreateButton("Kritik DÃ¼ÄŸÃ¼mleri Bul", AnalyzeGraph));

        _outputTextBox.Dock = DockStyle.Bottom;
        _outputTextBox.Multiline = true;
        _outputTextBox.Height = 130;
        _outputTextBox.ReadOnly = true;

        _canvas.Dock = DockStyle.Fill;
        _canvas.Paint += CanvasOnPaint;

        Controls.Add(_canvas);
        Controls.Add(_outputTextBox);
        Controls.Add(topPanel);
    }

    // Articulation point analizini calistirir.
    private void AnalyzeGraph()
    {
        _criticalNodes = _graph.FindArticulationPoints();
        var nodeNames = _criticalNodes.Select(id => _graph.Nodes[id].Name).OrderBy(x => x).ToList();

        _outputTextBox.Text =
            "Kritik dÃ¼ÄŸÃ¼mler aÄŸdan Ã§Ä±karÄ±lÄ±rsa bazÄ± alt aÄŸlar eriÅŸilemez hale gelir." +
            Environment.NewLine + Environment.NewLine +
            "Bulunan kritik dÃ¼ÄŸÃ¼mler: " + (nodeNames.Count == 0 ? "Yok" : string.Join(", ", nodeNames));

        _canvas.Invalidate();
    }

    // Buton kurulumunu tekrar etmemek icin yardimci metot.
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

    // Analiz edilecek ornek ag topolojisini kurar.
    private void BuildSampleNetwork()
    {
        var nodes = new[]
        {
            new GraphNode(1, "FW", new PointF(150, 180)),
            new GraphNode(2, "RTR", new PointF(280, 120)),
            new GraphNode(3, "SW1", new PointF(430, 110)),
            new GraphNode(4, "DB", new PointF(560, 70)),
            new GraphNode(5, "SW2", new PointF(430, 250)),
            new GraphNode(6, "WEB", new PointF(580, 220)),
            new GraphNode(7, "APP", new PointF(680, 320)),
            new GraphNode(8, "IDS", new PointF(300, 360)),
            new GraphNode(9, "LOG", new PointF(200, 500)),
            new GraphNode(10, "SOC", new PointF(420, 500))
        };

        foreach (var node in nodes)
        {
            _graph.AddNode(node);
        }

        // Bazi bolgelerde dongu, bazi bolgelerde tek baglanti bulunur.
        // Boylece kritik dugumler daha net gorulur.
        AddEdge(1, 2); AddEdge(2, 3); AddEdge(3, 1);
        AddEdge(3, 4);
        AddEdge(3, 5);
        AddEdge(5, 6); AddEdge(6, 7); AddEdge(7, 5);
        AddEdge(5, 8);
        AddEdge(8, 9);
        AddEdge(8, 10);
    }

    // Bu senaryoda agirlik onemsiz oldugu icin tum kenarlar 1 kabul edilir.
    private void AddEdge(int from, int to)
    {
        _graph.AddUndirectedEdge(from, to, 1);
    }

    // Ag ve kritik dugumler renklerle gorsellestirilir.
    private void CanvasOnPaint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Color.White);

        // Once baglanti cizgileri cizilir.
        foreach (var edge in _graph.Edges)
        {
            var from = _graph.Nodes[edge.From].Position;
            var to = _graph.Nodes[edge.To].Position;
            e.Graphics.DrawLine(Pens.Gray, from, to);
        }

        // Sonra dugumler cizilir; kritik olanlar kirmiziya yakin renkle boyanir.
        foreach (var node in _graph.Nodes.Values)
        {
            var rect = new RectangleF(node.Position.X - 22, node.Position.Y - 22, 44, 44);
            Brush fillBrush = _criticalNodes.Contains(node.Id) ? Brushes.IndianRed : Brushes.LightSteelBlue;
            e.Graphics.FillEllipse(fillBrush, rect);
            e.Graphics.DrawEllipse(Pens.Black, rect);

            var nameSize = e.Graphics.MeasureString(node.Name, Font);
            e.Graphics.DrawString(node.Name, Font, Brushes.Black, node.Position.X - nameSize.Width / 2, node.Position.Y - nameSize.Height / 2);
        }
    }
}
