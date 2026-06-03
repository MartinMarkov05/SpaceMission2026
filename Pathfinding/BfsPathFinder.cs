using Models;

public class BfsPathFinder : IPathFinder
{

    public CosmicGrid Grid { get; set; }

    public BfsPathFinder(CosmicGrid grid)
    {
        Grid = grid;
    }

    public void FindPath(Astronaut astronaut)
    {
        var queue = new Queue<(int row,int col)>();
        var seen = new HashSet<(int row,int col)>();
        var parent = new Dictionary<(int row, int col),(int row,int col)>();

        queue.Enqueue(astronaut.StartPosition);
        seen.Add(astronaut.StartPosition);
        var F = (-1,-1);
        bool found = false;

        while (queue.Count() > 0 && !found)
        {
            var current = queue.Dequeue();
            var neighbours = Grid.GetNeighbours(current);
            foreach(var neighbour in neighbours)
            {
                if (IsPositionValid(neighbour, seen))
                {
                    seen.Add(neighbour);
                    parent[neighbour] = current;

                    if(Grid.Map[neighbour.row, neighbour.col] == "F")
                    {
                        F = neighbour;
                        found = true;
                        break;
                    }
                    queue.Enqueue(neighbour);
                }
                
            }
        }

        if(F == (-1,-1))
        {
            astronaut.PathLength = 0;
            return;
        }

       var path = ReconstructPath(parent,astronaut.StartPosition,F);
       astronaut.Path = path;
       astronaut.PathLength = path.Count;
        
    }


    private bool IsPositionValid((int row,int col) position, HashSet<(int row,int col)> seen)
    {
        return Grid.Map[position.row, position.col] != "X" && !seen.Contains(position);
    }

    private List<(int row,int col)> ReconstructPath(Dictionary<(int row, int col), (int row, int col)> parent,
     (int row, int col) start, 
    (int row, int col) end)
    {
         var path = new List<(int row,int col)>();
        var current = end;
        while(current != start)
        {
            path.Add(current);
            current = parent[current];
        }

        path.Reverse();

        return path;
    }


}