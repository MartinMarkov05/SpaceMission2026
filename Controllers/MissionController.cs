using System.Text;
using Models;

public class MissionController
{
    public CosmicGrid Grid { get; set; }

    public IPathFinder pathFinder { get; set; }
    public MissionController(CosmicGrid grid, IPathFinder finder)
    {
        Grid = grid;
        pathFinder = finder;
    }

    public string Run()
    {
        var sb = new StringBuilder();
        var astronauts =  Grid.FindAstronauts();
        foreach(var astronaut in astronauts)
        {
            pathFinder.FindPath(astronaut);
         
        }

        astronauts = astronauts.OrderBy(a=>a.HasPath)
        .ThenBy(a=>a.PathLength)
        .ToList();

        foreach(var astronaut in astronauts)
        {
            if (!astronaut.HasPath)
            {
                string failMessage = $"Mission failed — Astronaut {astronaut.Name} lost in space!";
                System.Console.WriteLine(failMessage);
                sb.AppendLine(failMessage);
                continue;
            }
            string result = Grid.DisplayPath(astronaut);
            System.Console.Write(result);
            sb.Append(result);
        }
        return sb.ToString();
    }
}