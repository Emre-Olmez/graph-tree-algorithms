namespace AlgoritmaOdevleriWinForms;

// Grafin gorunur dugumunu tanimlar.
public sealed record GraphNode(int Id, string Name, PointF Position);

// Iki dugum arasindaki baglanti ve baglanti agirligi.
public sealed record GraphEdge(int From, int To, double Weight);

// En kisa yol aramasinin sonucu:
// toplam mesafe ve izlenen dugumler listesi birlikte doner.
public sealed record PathResult(double Distance, List<int> Nodes);

// Agirlikli, yon bilgisini komsuluk listesiyle tutan yardimci graf sinifi.
public sealed class WeightedGraph
{
    // Dugum id -> dugum bilgisi.
    private readonly Dictionary<int, GraphNode> _nodes = new();

    // Dugum id -> komsular listesi.
    private readonly Dictionary<int, List<(int To, double Weight)>> _adjacency = new();

    // Cizim amacli kenar listesi.
    private readonly List<GraphEdge> _edges = new();

    public IReadOnlyDictionary<int, GraphNode> Nodes => _nodes;
    public IReadOnlyList<GraphEdge> Edges => _edges;

    // Yeni dugum ekler ve komsuluk listesi icin bos yer ayirir.
    public void AddNode(GraphNode node)
    {
        _nodes[node.Id] = node;
        _adjacency.TryAdd(node.Id, new List<(int To, double Weight)>());
    }

    // Cift yonlu baglanti kurar; yani A-B eklenirse B-A da eklenir.
    public void AddUndirectedEdge(int from, int to, double weight)
    {
        _adjacency[from].Add((to, weight));
        _adjacency[to].Add((from, weight));
        _edges.Add(new GraphEdge(from, to, weight));
    }

    // Dijkstra benzeri en kisa yol aramasi yapar.
    public PathResult GetShortestPath(int start, int end)
    {
        // Baslangicta tum mesafeler sonsuz kabul edilir.
        var distances = _nodes.Keys.ToDictionary(id => id, _ => double.PositiveInfinity);

        // Her dugume hangi onceki dugumden gelindigini tutar.
        var previous = new Dictionary<int, int?>();

        // Siradaki en umut verici dugumu almak icin oncelik kuyrugu kullanilir.
        var queue = new PriorityQueue<int, double>();

        foreach (var nodeId in _nodes.Keys)
        {
            previous[nodeId] = null;
        }

        // Baslangic dugumunun kendine olan mesafesi sifirdir.
        distances[start] = 0;
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            // Hedefe ulasildiysa daha fazla ilerlemeye gerek kalmaz.
            if (current == end)
            {
                break;
            }

            foreach (var (next, weight) in _adjacency[current])
            {
                // Mevcut dugum uzerinden gidilen alternatif rota hesaplanir.
                var candidate = distances[current] + weight;

                // Daha iyi rota bulunduysa mesafe ve onceki dugum guncellenir.
                if (candidate < distances[next])
                {
                    distances[next] = candidate;
                    previous[next] = current;
                    queue.Enqueue(next, candidate);
                }
            }
        }

        // Hedef hala sonsuzsa oraya giden yol bulunamamistir.
        if (double.IsPositiveInfinity(distances[end]))
        {
            return new PathResult(double.PositiveInfinity, new List<int>());
        }

        // Hedeften basa dogru giderek yol listesi kurulur.
        var path = new List<int>();
        int? step = end;

        while (step is not null)
        {
            path.Add(step.Value);
            step = previous[step.Value];
        }

        // Yol ters kuruldugu icin baslangic -> hedef sirasina cevrilir.
        path.Reverse();
        return new PathResult(distances[end], path);
    }

    // Tarjan mantigiyla articulation point yani kritik dugumleri bulur.
    public HashSet<int> FindArticulationPoints()
    {
        // Ziyaret edilen dugumleri takip eder.
        var visited = new HashSet<int>();

        // DFS'e ilk hangi anda girildigini saklar.
        var discovery = new Dictionary<int, int>();

        // Bir dugumden geri kenarlarla ulasilabilen en erken zamani saklar.
        var low = new Dictionary<int, int>();

        // DFS agacindaki ebeveyn bilgisini tutar.
        var parent = new Dictionary<int, int?>();

        // Sonucta bulunan kritik dugumler burada toplanir.
        var articulationPoints = new HashSet<int>();
        var time = 0;

        foreach (var nodeId in _nodes.Keys)
        {
            if (!visited.Contains(nodeId))
            {
                Dfs(nodeId);
            }
        }

        return articulationPoints;

        void Dfs(int u)
        {
            visited.Add(u);
            discovery[u] = low[u] = ++time;
            var children = 0;

            foreach (var (v, _) in _adjacency[u])
            {
                if (!visited.Contains(v))
                {
                    children++;
                    parent[v] = u;
                    Dfs(v);

                    // Alt agacin en erken ulasabildigi zaman yukariya tasinir.
                    low[u] = Math.Min(low[u], low[v]);

                    // Kok dugumun kritik olmasi icin birden fazla cocugu olmali.
                    if (!parent.ContainsKey(u) && children > 1)
                    {
                        articulationPoints.Add(u);
                    }

                    // Kok olmayan dugumde alt agac yukariya donemiyorsa bu dugum kritiktir.
                    if (parent.ContainsKey(u) && low[v] >= discovery[u])
                    {
                        articulationPoints.Add(u);
                    }
                }
                else if (!parent.TryGetValue(u, out var p) || v != p)
                {
                    // Ebeveyne gitmeyen geri kenarlar low degerini kucultebilir.
                    low[u] = Math.Min(low[u], discovery[v]);
                }
            }
        }
    }
}
