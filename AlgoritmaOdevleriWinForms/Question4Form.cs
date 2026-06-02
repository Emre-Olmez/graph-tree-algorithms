using System.Drawing.Drawing2D;

namespace AlgoritmaOdevleriWinForms;

// Ag uzerindeki siparis noktalarina 4 aracin rota dagitimini gosteren form.
public sealed class Question4Form : Form
{
    // Yol agirliklariyla birlikte teslimat agi.
    private readonly WeightedGraph _graph = new();

    // Gunluk kac siparis noktasi olusacagini secen sayisal girdi.
    private readonly NumericUpDown _orderCountSelector = new();

    // Hesaplanan rota ozetlerini gosterir.
    private readonly TextBox _outputTextBox = new();

    // Grafin ve arac rotalarinin cizildigi alan.
    private readonly CanvasPanel _canvas = new();

    // Rastgele siparis noktasi secimi icin.
    private readonly Random _random = new();

    // O gun servis verilecek dugumlerin id kumesi.
    private readonly HashSet<int> _todayOrders = new();

    // Her arac icin hesaplanan rota bilgisi.
    private readonly List<VehicleRoute> _routes = new();

    // Cizimde araclari ayirt etmek icin kullanilan renkler.
    private readonly Color[] _routeColors = { Color.Red, Color.Blue, Color.Green, Color.Purple };

    // Merkez depo her zaman 1 numarali dugumdur.
    private const int DepotId = 1;

    public Question4Form()
    {
        Text = "Soru 4 - GÃ¼l Kremi Teslimat RotasÄ±";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1200, 760);

        // Uygulamada kullanilacak sabit graf yapisi kurulur.
        BuildGraph();

        var topPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 80,
            Padding = new Padding(10)
        };

        // Siparis sayisi sinirlanir ki ekrandaki noktalardan fazla secim olmasin.
        _orderCountSelector.Minimum = 4;
        _orderCountSelector.Maximum = 12;
        _orderCountSelector.Value = 8;

        topPanel.Controls.Add(new Label { Text = "SipariÅŸ NoktasÄ± SayÄ±sÄ±:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) });
        topPanel.Controls.Add(_orderCountSelector);
        topPanel.Controls.Add(CreateButton("Rastgele SipariÅŸ Ãœret", GenerateOrders));
        topPanel.Controls.Add(CreateButton("RotayÄ± Hesapla", CalculateRoutes));
        topPanel.Controls.Add(CreateButton("Temizle", ResetScenario));

        _outputTextBox.Dock = DockStyle.Bottom;
        _outputTextBox.Multiline = true;
        _outputTextBox.Height = 180;
        _outputTextBox.ReadOnly = true;
        _outputTextBox.ScrollBars = ScrollBars.Vertical;

        _canvas.Dock = DockStyle.Fill;
        _canvas.Paint += CanvasOnPaint;

        Controls.Add(_canvas);
        Controls.Add(_outputTextBox);
        Controls.Add(topPanel);
    }

    // Tekrarlayan buton olusturma kodunu tek metoda toplar.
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

    // Teslimat senaryosunda kullanilan sabit grafin dugum ve kenarlarini kurar.
    private void BuildGraph()
    {
        var points = new[]
        {
            new GraphNode(1, "Merkez", new PointF(420, 60)),
            new GraphNode(2, "N2", new PointF(280, 100)),
            new GraphNode(3, "N3", new PointF(560, 100)),
            new GraphNode(4, "N4", new PointF(180, 170)),
            new GraphNode(5, "N5", new PointF(320, 180)),
            new GraphNode(6, "N6", new PointF(500, 180)),
            new GraphNode(7, "N7", new PointF(660, 170)),
            new GraphNode(8, "N8", new PointF(120, 260)),
            new GraphNode(9, "N9", new PointF(260, 260)),
            new GraphNode(10, "N10", new PointF(390, 260)),
            new GraphNode(11, "N11", new PointF(540, 260)),
            new GraphNode(12, "N12", new PointF(700, 260)),
            new GraphNode(13, "N13", new PointF(170, 360)),
            new GraphNode(14, "N14", new PointF(320, 360)),
            new GraphNode(15, "N15", new PointF(470, 360)),
            new GraphNode(16, "N16", new PointF(620, 360)),
            new GraphNode(17, "N17", new PointF(240, 470)),
            new GraphNode(18, "N18", new PointF(390, 470)),
            new GraphNode(19, "N19", new PointF(540, 470)),
            new GraphNode(20, "N20", new PointF(700, 470))
        };

        foreach (var node in points)
        {
            _graph.AddNode(node);
        }

        // Kenarlar iki yonlu olarak eklenir; agirliklar mesafeden hesaplanacaktir.
        AddEdge(1, 2); AddEdge(1, 3);
        AddEdge(2, 4); AddEdge(2, 5); AddEdge(3, 6); AddEdge(3, 7);
        AddEdge(4, 8); AddEdge(4, 9); AddEdge(5, 9); AddEdge(5, 10);
        AddEdge(6, 10); AddEdge(6, 11); AddEdge(7, 11); AddEdge(7, 12);
        AddEdge(8, 9); AddEdge(9, 10); AddEdge(10, 11); AddEdge(11, 12);
        AddEdge(8, 13); AddEdge(9, 13); AddEdge(9, 14); AddEdge(10, 14);
        AddEdge(10, 15); AddEdge(11, 15); AddEdge(11, 16); AddEdge(12, 16);
        AddEdge(13, 17); AddEdge(14, 17); AddEdge(14, 18); AddEdge(15, 18);
        AddEdge(15, 19); AddEdge(16, 19); AddEdge(16, 20);
        AddEdge(14, 15); AddEdge(15, 16); AddEdge(17, 18); AddEdge(18, 19); AddEdge(19, 20);
    }

    // Iki nokta arasindaki dogrusal mesafeyi agirlik kabul ederek cift yonlu kenar ekler.
    private void AddEdge(int from, int to)
    {
        var fromPoint = _graph.Nodes[from].Position;
        var toPoint = _graph.Nodes[to].Position;
        var distance = Math.Round(Math.Sqrt(Math.Pow(fromPoint.X - toPoint.X, 2) + Math.Pow(fromPoint.Y - toPoint.Y, 2)), 1);
        _graph.AddUndirectedEdge(from, to, distance);
    }

    // O gun teslim edilecek siparis dugumlerini rastgele secer.
    private void GenerateOrders()
    {
        _todayOrders.Clear();
        _routes.Clear();

        // 1 numarali merkez secilmez; bu yuzden 2..20 araligindan secim yapilir.
        while (_todayOrders.Count < (int)_orderCountSelector.Value)
        {
            _todayOrders.Add(_random.Next(2, 21));
        }

        _outputTextBox.Text = "BugÃ¼nkÃ¼ sipariÅŸ noktalarÄ±: " +
                              string.Join(", ", _todayOrders.OrderBy(x => x).Select(id => _graph.Nodes[id].Name));
        _canvas.Invalidate();
    }

    // Basit acgozlu yaklasimla siparis noktalarini 4 araca dagitir.
    private void CalculateRoutes()
    {
        _routes.Clear();

        // Her hesaplamada 4 yeni arac rota nesnesi uretilir.
        for (var i = 0; i < 4; i++)
        {
            _routes.Add(new VehicleRoute($"AraÃ§ {i + 1}", _routeColors[i]));
        }

        // Atanmamis tum siparisler burada takip edilir.
        var unassigned = new HashSet<int>(_todayOrders);

        while (unassigned.Count > 0)
        {
            foreach (var route in _routes)
            {
                if (unassigned.Count == 0)
                {
                    break;
                }

                var bestTarget = -1;
                PathResult? bestPath = null;

                // Her arac icin en yakin henuz atanmamis siparis secilir.
                foreach (var candidate in unassigned)
                {
                    var path = _graph.GetShortestPath(route.CurrentNodeId, candidate);
                    if (bestPath is null || path.Distance < bestPath.Distance)
                    {
                        bestPath = path;
                        bestTarget = candidate;
                    }
                }

                if (bestTarget == -1 || bestPath is null)
                {
                    continue;
                }

                route.AddSegment(bestPath, bestTarget);
                unassigned.Remove(bestTarget);
            }
        }

        // Son olarak her arac depoya geri doner.
        foreach (var route in _routes)
        {
            if (route.CurrentNodeId != DepotId)
            {
                var returnPath = _graph.GetShortestPath(route.CurrentNodeId, DepotId);
                route.AddSegment(returnPath, DepotId, addStopName: false);
            }
        }

        _outputTextBox.Text = BuildRouteSummary();
        _canvas.Invalidate();
    }

    // Hesaplanan rotalari kullaniciya metin olarak ozetler.
    private string BuildRouteSummary()
    {
        var lines = new List<string>
        {
            "BugÃ¼nkÃ¼ sipariÅŸ noktalarÄ±: " + string.Join(", ", _todayOrders.OrderBy(x => x).Select(id => _graph.Nodes[id].Name)),
            ""
        };

        foreach (var route in _routes)
        {
            lines.Add($"{route.VehicleName}: {string.Join(" -> ", route.StopNames)}");
            lines.Add($"Toplam Mesafe: {route.TotalDistance:F1}");
            lines.Add("");
        }

        lines.Add($"Genel Toplam Mesafe: {_routes.Sum(x => x.TotalDistance):F1}");
        return string.Join(Environment.NewLine, lines);
    }

    // Siparisleri, rotalari ve cikti ekranini sifirlar.
    private void ResetScenario()
    {
        _todayOrders.Clear();
        _routes.Clear();
        _outputTextBox.Clear();
        _canvas.Invalidate();
    }

    // Grafi, siparis dugumlerini ve arac rotalarini ayni anda cizer.
    private void CanvasOnPaint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Color.White);

        // Once tum sabit yol altyapisi acik gri ile cizilir.
        foreach (var edge in _graph.Edges)
        {
            var from = _graph.Nodes[edge.From].Position;
            var to = _graph.Nodes[edge.To].Position;
            e.Graphics.DrawLine(Pens.LightGray, from, to);
        }

        // Sonra araclara ait secilen rotalar belirgin renklerle cizilir.
        foreach (var route in _routes)
        {
            using var pen = new Pen(route.RouteColor, 3);
            foreach (var path in route.DrawPaths)
            {
                for (var i = 0; i < path.Count - 1; i++)
                {
                    var p1 = _graph.Nodes[path[i]].Position;
                    var p2 = _graph.Nodes[path[i + 1]].Position;
                    e.Graphics.DrawLine(pen, p1, p2);
                }
            }
        }

        // En ustte dugumler cizilir ki rotalarin ustunde okunakli kalsin.
        foreach (var node in _graph.Nodes.Values)
        {
            var rect = new RectangleF(node.Position.X - 18, node.Position.Y - 18, 36, 36);
            Brush fillBrush = Brushes.White;

            if (node.Id == DepotId)
            {
                fillBrush = Brushes.Gold;
            }
            else if (_todayOrders.Contains(node.Id))
            {
                fillBrush = Brushes.LightSkyBlue;
            }

            e.Graphics.FillEllipse(fillBrush, rect);
            e.Graphics.DrawEllipse(Pens.Black, rect);

            // Merkez icin uzun isim yerine kisa etiket kullanilir.
            var label = node.Name == "Merkez" ? "M" : node.Id.ToString();
            var size = e.Graphics.MeasureString(label, Font);
            e.Graphics.DrawString(label, Font, Brushes.Black, node.Position.X - size.Width / 2, node.Position.Y - size.Height / 2);
        }
    }

    // Tek bir aracin izledigi rota parcalarini ve toplam bilgisini tutar.
    private sealed class VehicleRoute
    {
        public string VehicleName { get; }
        public Color RouteColor { get; }

        // Aracin su an bulundugu dugum.
        public int CurrentNodeId { get; private set; } = DepotId;

        // Gidilen tum yol parcaciklarinin mesafe toplami.
        public double TotalDistance { get; private set; }

        // Ozet metninde gosterilecek durak isimleri.
        public List<string> StopNames { get; } = new() { "Merkez" };

        // Cizim icin yol dugum listeleri.
        public List<List<int>> DrawPaths { get; } = new();

        public VehicleRoute(string vehicleName, Color routeColor)
        {
            VehicleName = vehicleName;
            RouteColor = routeColor;
        }

        // Bir arac belirli bir hedefe giderken hesaplanan yol parcasi bu metotla eklenir.
        public void AddSegment(PathResult path, int destinationNodeId, bool addStopName = true)
        {
            if (path.Nodes.Count > 1)
            {
                DrawPaths.Add(path.Nodes);
            }

            TotalDistance += path.Distance;
            CurrentNodeId = destinationNodeId;

            if (addStopName)
            {
                StopNames.Add($"N{destinationNodeId}");
            }
            else
            {
                StopNames.Add("Merkez");
            }
        }
    }
}
