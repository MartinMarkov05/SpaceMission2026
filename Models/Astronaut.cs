public class Astronaut
{
    public string Name { get; private set; }

    public (int row,int col) StartPosition { get; private set; }

    public List<(int row,int col)> Path { get; set; }

    public int PathLength { get; set; }

    public bool HasPath => Path != null && Path.Count > 0;

    public Astronaut(string name, (int row,int col) startPosition)
    {
        Name = name;
        StartPosition = startPosition;
        Path = new List<(int row, int col)>();
    }


}