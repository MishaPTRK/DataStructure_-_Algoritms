namespace MyApp;

public class Graph
{
    public int Vertices;
    public int[,] AdjacencyMatrix;

    public Graph(int vertices, double edgeProbability = 0.5)
    {
        Vertices = vertices;
        AdjacencyMatrix = new int[vertices, vertices];
        Random rand = new Random();

        for (int i = 0; i < vertices; i++)
        {
            for (int j = i + 1; j < vertices; j++)
            {
                if (rand.NextDouble() < edgeProbability)
                {
                    AdjacencyMatrix[i, j] = 1;
                    AdjacencyMatrix[j, i] = 1;
                }
            }
        }
    }

    public void PrintGraph()
    {
        for (int i = 0; i < Vertices; i++)
        {
            for (int j = 0; j < Vertices; j++)
            {
                Console.Write(AdjacencyMatrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    public void AddEgle(int from, int to)
    {
        if (from < 0 || from >= Vertices || to < 0 || to >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }
        AdjacencyMatrix[from, to] = 1;
        AdjacencyMatrix[to, from] = 1;
    }

    public void RemoveEdge(int from, int to)
    {
        if (from < 0 || from >= Vertices || to < 0 || to >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }
        AdjacencyMatrix[from, to] = 0;
        AdjacencyMatrix[to, from] = 0;
    }

    public GetNeighbots(int vertex)
    {
        if (vertex < 0 || vertex >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }

        List<int> neighbors = new List<int>();
        for (int i = 0; i < Vertices; i++)
        {
            if (AdjacencyMatrix[vertex, i] == 1)
            {
                neighbors.Add(i);
            }
        }
        return neighbors;
    }

}



public class Program
{
    public static void Main()
    {
        Graph graph = new Graph(5, 0.5);
        graph.PrintGraph();
    }
}