namespace Graph{
    public class Graph{
        public int VerticeCount {get; private set;}
        public bool IsDirected {get; private set;}
        public List<Node> Vertices {get; private set;}

        public Graph(int verticeCount, bool isDirected = false)
        {
            VerticeCount = verticeCount;
            IsDirected = isDirected;
            Vertices = new List<Node>();
            for(int i  = 0; i < verticeCount; i++)
            {
                Vertices.Add(new Node(i));
            }
        }

        public void AddEdge(int vertexId1, int vertexId2, int weight = 1)
        {
            if(vertexId1 >= VerticeCount || 
                vertexId2 >= VerticeCount || 
                vertexId1 < 0 || vertexId2 < 0)
                return;

            if(weight > 1 || weight < 0)
            {
                Console.WriteLine("Adjacency set cannot represent weighted graphs.");
                return;
            }

            Vertices[vertexId1].AddEdge(vertexId2);
            if(!IsDirected)
                Vertices[vertexId2].AddEdge(vertexId1);
        }

        public List<int> GetAdjacentVertices(int vertexId)
        {
            if(vertexId >= VerticeCount || vertexId < 0)
                return new List<int>();

            return Vertices[vertexId].GetAdjacentVertices();
        }

        public List<int> GetIndegreesVertices(int vertexId)
        {
            if(vertexId >= VerticeCount || vertexId < 0)
                return new List<int>();

            var indegreesVertices = new List<int>();
            for(int i = 0; i < VerticeCount; i++)
            {
                if(Vertices[i].AdjacentSet.Contains(vertexId))
                    indegreesVertices.Add(i);
            }
            indegreesVertices.Sort();
            return indegreesVertices;
        }

        public int GetIndegreeCount(int vertexId)
        {
            if(vertexId >= VerticeCount || vertexId < 0)
                return -1;

            var indegreeCount = 0;
            for(int i = 0; i < VerticeCount; i++)
            {
                if(Vertices[i].AdjacentSet.Contains(vertexId))
                    indegreeCount++;
            }
            return indegreeCount;
        }

        public List<int> GetOutdegreesVertices(int vertexId)
        {
            if(vertexId >= VerticeCount || vertexId < 0)
                return new List<int>();

            var outdegreesVertices = Vertices[vertexId].GetAdjacentVertices();
            outdegreesVertices.Sort();
            return outdegreesVertices;
        }
        public int GetOutDegreeCount(int vertexId)
        {
            if(vertexId >= VerticeCount || vertexId < 0)
                return -1;

            return Vertices[vertexId].AdjacentSet.Count;
        }
    }

    public class Node{
        public int VertexId {get; private set;}
        public HashSet<int> AdjacentSet {get; private set;}


        public Node(int vertexId)
        {
            VertexId = vertexId;
            AdjacentSet = new HashSet<int>();
        }

        public void AddEdge(int vertexid)
        {
            if(vertexid == null)
                return;
            AdjacentSet.Add(vertexid);
        }

        public List<int> GetAdjacentVertices()
        {
            var adjacentVertices = AdjacentSet.ToList();
            adjacentVertices.Sort();
            return adjacentVertices;
        }
    }
}