using Models;

public class MapGenerator
{
    public CosmicGrid Grid { get; private set; }

    public int Rows { get; private set; }

    public int Cols { get; private set; }
    public int Asteroids { get; private set; }

    public int Astronauts { get; private set; }

    public int Debris { get; private set; }

    private List<(int row, int col)> emptyPositions;

    private Random Random { get; set; }
    public MapGenerator(int m, int n, int x)
    {
        Rows = m;
        Cols = n;
        Asteroids = x;
        Grid = new CosmicGrid(m, n);
        emptyPositions = new List<(int row, int col)>();
        Random = new Random();

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Grid.Map[i, j] = "O";
                emptyPositions.Add((i, j));
            }
        }

    }

    public CosmicGrid Generate()
    {
        Astronauts = Random.Next(1, 3);
        Debris = Random.Next(0, emptyPositions.Count / 2);

        for (int i = 0; i <= Astronauts; i++)
        {
            var position = GetRandomEmptyPosition();
            Grid.Map[position.row, position.col] = $"S{i + 1}";
        }

        var F = GetRandomEmptyPosition();
        Grid.Map[F.row, F.col] = "F";

        for (int i = 1; i <= Asteroids; i++)
        {
            if (emptyPositions.Count == 0) break;
            var position = GetRandomEmptyPosition();
            Grid.Map[position.row, position.col] = "X";
        }

        for (int i = 0; i < Debris; i++)
        {
            {
                if (emptyPositions.Count == 0) break;
                var position = GetRandomEmptyPosition();
                Grid.Map[position.row, position.col] = "D";
            }
        }

        return Grid;

    }

    private (int row, int col) GetRandomEmptyPosition()
    {
        int idx = Random.Next(0, emptyPositions.Count);
        var pos = emptyPositions[idx];
        emptyPositions.RemoveAt(idx);
        return pos;
    }
}