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

    public List<int> GetNeighbors(int vertex)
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

    public int GetVertexCount()
    {
        return Vertices;
    }

    public bool HasEdge(int from, int to)
    {
        if (from < 0 || from >= Vertices || to < 0 || to >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }
        return AdjacencyMatrix[from, to] == 1;
    }

    public void BreadthFirstSearch(int startVertex)
    {
        if (startVertex < 0 || startVertex >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }

        bool[] visited = new bool[Vertices];
        Queue<int> queue = new Queue<int>();

        visited[startVertex] = true;
        queue.Enqueue(startVertex);

        while (queue.Count > 0)
        {
            int currentVertex = queue.Dequeue();
            Console.Write(currentVertex + " ");

            foreach (int neighbor in GetNeighbors(currentVertex))
            {
                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    public void DepthFirstSearch(int startVertex)
    {
        if (startVertex < 0 || startVertex >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }

        bool[] visited = new bool[Vertices];
        Stack<int> stack = new Stack<int>();

        stack.Push(startVertex);

        while (stack.Count > 0)
        {
            int currentVertex = stack.Pop();

            if (!visited[currentVertex])
            {
                visited[currentVertex] = true;
                Console.Write(currentVertex + " ");

                foreach (int neighbor in GetNeighbors(currentVertex))
                {
                    if (!visited[neighbor])
                    {
                        stack.Push(neighbor);
                    }
                }
            }
        }
    }

    public List<int> Dijkstra(int startVertex)
    {
        if (startVertex < 0 || startVertex >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }

        int[] distances = new int[Vertices];
        bool[] visited = new bool[Vertices];
        for (int i = 0; i < Vertices; i++)
        {
            distances[i] = int.MaxValue;
        }
        distances[startVertex] = 0;

        for (int i = 0; i < Vertices - 1; i++)
        {
            int currentVertex = GetMinDistanceVertex(distances, visited);
            visited[currentVertex] = true;

            foreach (int neighbor in GetNeighbors(currentVertex))
            {
                if (!visited[neighbor] && AdjacencyMatrix[currentVertex, neighbor] == 1)
                {
                    int newDistance = distances[currentVertex] + 1;
                    if (newDistance < distances[neighbor])
                    {
                        distances[neighbor] = newDistance;
                    }
                }
            }
        }
        return distances.ToList();
    }

    public List<int> AStar(int startVertex, int goalVertex)
    {
        if (startVertex < 0 || startVertex >= Vertices || goalVertex < 0 || goalVertex >= Vertices)
        {
            throw new ArgumentOutOfRangeException("Vertex index is out of range.");
        }

        int[] gScores = new int[Vertices];
        int[] fScores = new int[Vertices];
        bool[] visited = new bool[Vertices];
        for (int i = 0; i < Vertices; i++)
        {
            gScores[i] = int.MaxValue;
            fScores[i] = int.MaxValue;
        }
        gScores[startVertex] = 0;
        fScores[startVertex] = Heuristic(startVertex, goalVertex);

        while (true)
        {
            int currentVertex = GetMinDistanceVertex(fScores, visited);
            if (currentVertex == -1)
            {
                break;
            }
            if (currentVertex == goalVertex)
            {
                return ReconstructPath(startVertex, goalVertex, gScores);
            }

            visited[currentVertex] = true;

            foreach (int neighbor in GetNeighbors(currentVertex))
            {
                if (visited[neighbor])
                {
                    continue;
                }

                int tentativeGScore = gScores[currentVertex] + 1;
                if (tentativeGScore < gScores[neighbor])
                {
                    gScores[neighbor] = tentativeGScore;
                    fScores[neighbor] = tentativeGScore + Heuristic(neighbor, goalVertex);
                }
            }
        }

        return new List<int>();
    }

    private int Heuristic(int vertex, int goalVertex)
    {
        return Math.Abs(vertex - goalVertex);
    }

    private List<int> ReconstructPath(int startVertex, int goalVertex, int[] gScores)
    {
        List<int> path = new List<int>();
        int currentVertex = goalVertex;

        while (currentVertex != startVertex)
        {
            path.Add(currentVertex);
            int minGScore = int.MaxValue;
            int nextVertex = -1;

            foreach (int neighbor in GetNeighbors(currentVertex))
            {
                if (gScores[neighbor] < minGScore)
                {
                    minGScore = gScores[neighbor];
                    nextVertex = neighbor;
                }
            }

            if (nextVertex == -1)
            {
                break;
            }

            currentVertex = nextVertex;
        }

        path.Add(startVertex);
        path.Reverse();
        return path;
    }

    private int GetMinDistanceVertex(int[] distances, bool[] visited)
    {
        int minDistance = int.MaxValue;
        int minVertex = -1;

        for (int i = 0; i < Vertices; i++)
        {
            if (!visited[i] && distances[i] < minDistance)
            {
                minDistance = distances[i];
                minVertex = i;
            }
        }

        return minVertex;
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