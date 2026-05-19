namespace AlgoritmaOdevleriWinForms;

public sealed record GraphNode(int Id, string Name, PointF Position);
public sealed record GraphEdge(int From, int To, double Weight);
public sealed record PathResult(double Distance, List<int> Nodes);

public sealed class WeightedGraph
{
    private readonly Dictionary<int, GraphNode> _nodes = new();
    private readonly Dictionary<int, List<(int To, double Weight)>> _adjacency = new();
    private readonly List<GraphEdge> _edges = new();

    public IReadOnlyDictionary<int, GraphNode> Nodes => _nodes;
    public IReadOnlyList<GraphEdge> Edges => _edges;

    public void AddNode(GraphNode node)
    {
        _nodes[node.Id] = node;
        _adjacency.TryAdd(node.Id, new List<(int To, double Weight)>());
    }

    public void AddUndirectedEdge(int from, int to, double weight)
    {
        _adjacency[from].Add((to, weight));
        _adjacency[to].Add((from, weight));
        _edges.Add(new GraphEdge(from, to, weight));
    }

    public PathResult GetShortestPath(int start, int end)
    {
        var distances = _nodes.Keys.ToDictionary(id => id, _ => double.PositiveInfinity);
        var previous = new Dictionary<int, int?>();
        var queue = new PriorityQueue<int, double>();

        foreach (var nodeId in _nodes.Keys)
        {
            previous[nodeId] = null;
        }

        distances[start] = 0;
        queue.Enqueue(start, 0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current == end)
            {
                break;
            }

            foreach (var (next, weight) in _adjacency[current])
            {
                var candidate = distances[current] + weight;
                if (candidate < distances[next])
                {
                    distances[next] = candidate;
                    previous[next] = current;
                    queue.Enqueue(next, candidate);
                }
            }
        }

        if (double.IsPositiveInfinity(distances[end]))
        {
            return new PathResult(double.PositiveInfinity, new List<int>());
        }

        var path = new List<int>();
        int? step = end;

        while (step is not null)
        {
            path.Add(step.Value);
            step = previous[step.Value];
        }

        path.Reverse();
        return new PathResult(distances[end], path);
    }

    public HashSet<int> FindArticulationPoints()
    {
        var visited = new HashSet<int>();
        var discovery = new Dictionary<int, int>();
        var low = new Dictionary<int, int>();
        var parent = new Dictionary<int, int?>();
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
                    low[u] = Math.Min(low[u], low[v]);

                    if (!parent.ContainsKey(u) && children > 1)
                    {
                        articulationPoints.Add(u);
                    }

                    if (parent.ContainsKey(u) && low[v] >= discovery[u])
                    {
                        articulationPoints.Add(u);
                    }
                }
                else if (!parent.TryGetValue(u, out var p) || v != p)
                {
                    low[u] = Math.Min(low[u], discovery[v]);
                }
            }
        }
    }
}
