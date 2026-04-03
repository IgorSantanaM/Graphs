var graph =  new Graph(10, true);
graph.AddEdge(0, 1);
graph.AddEdge(0, 2); // bi directional edge
graph.AddEdge(1, 2); // unidirectional edge 
graph.AddEdge(2, 0); // bi directional edge
graph.AddEdge(2, 3);
