using Models;

public class DijkstraPathFinder : IPathFinder
{
    public CosmicGrid Grid { get; set; }

    public DijkstraPathFinder(CosmicGrid grid)
    {
        Grid = grid;
    }
    public void FindPath(Astronaut astronaut)
    {
        var queue = new PriorityQueue<(int row, int col), int>();
        var cost = new Dictionary<(int row, int col), int>();
        var parent = new Dictionary<(int row, int col), (int row, int col)>();

        queue.Enqueue(astronaut.StartPosition, 0);
        cost[astronaut.StartPosition] = 0;
        var F = (-1, -1);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (Grid.Map[current.row, current.col] == "F")
            {
                F = current;
                break;
            }

            var neighbours = Grid.GetNeighbours(current);
            foreach (var neighbour in neighbours)
            {
                if (Grid.Map[neighbour.row, neighbour.col] != "X")
                {
                    int moveCost = Grid.Map[neighbour.row, neighbour.col] == "D" ? 2 : 1;
                    int newCost = cost[current] + moveCost;

                    if (cost.ContainsKey(neighbour) && cost[neighbour] <= newCost)
                        continue;
                    
                        cost[neighbour] = newCost;
                        parent[neighbour] = current;
                        queue.Enqueue(neighbour, newCost);
                }
            }
        }
        if (F == (-1, -1)) { astronaut.PathLength = 0; return; }
        var path = ReconstructPath(parent, astronaut.StartPosition, F);
        astronaut.Path = path;
        astronaut.PathLength = cost[F];  
    }

    private List<(int row, int col)> ReconstructPath(Dictionary<(int row, int col), (int row, int col)> parent,
    (int row, int col) startPosition,
    (int row, int col) f)
    {
        var path = new List<(int row, int col)>();
        var current = f;
        while (current != startPosition)
        {
            path.Add(current);
            current = parent[current];
        }

        path.Reverse();

        return path;
    }
}