using System.Runtime;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ITDCA_Project_Werner_Q2
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Graph graph = new Graph();

            string grapthLocation = ("graphInfo.txt");
            int linenumber = 0;
            int nodeAmount = 0;
            int edgeAmount = 0;

            foreach (string line in File.ReadAllLines(grapthLocation))
            {
                linenumber++;

                if (linenumber == 1) //gets the information from the first line
                {
                    nodeAmount = Convert.ToInt32(line);
                    for (int i = 0; i < nodeAmount; i++) //Auto generates the nodes based on The Number of Nodes
                    {
                        graph.CreateNode(i + 1);
                    }
                }

                else if (linenumber == 2) //gets the infromation from the secound line
                {
                    edgeAmount = Convert.ToInt32(line);
                }

                else //adds the rest of the lines as edges
                {
                    List<string> list = new List<string>(line.Split(" "));
                    int to = Convert.ToInt32(list[0]);
                    int from = Convert.ToInt32(list[1]);
                    int weight = Convert.ToInt32(list[2]);
                    graph.CreateEdge(to, from, weight);
                }

            }

            graph.Display();

            


            var timerStart = DateTime.Now;
            KruskalMST(graph, nodeAmount);
            var timerEnd = DateTime.Now;
            var recordedTime = timerEnd - timerStart;       
            Console.WriteLine();
            Console.WriteLine("Time");   
            Console.WriteLine($"{recordedTime.Milliseconds}ms"); //I recorded the results in the Q3 folder in the Kruscal Results txt file
            

            List<Edge> results = KruskalMST(graph, nodeAmount);
            Console.WriteLine();
            Console.WriteLine("Kruskal's MST Results:");
            foreach (var edge in results )
            {
                Console.WriteLine($"FromNode: {edge.fromNode}, ToNode: {edge.toNode}, EdgeWeight: {edge.edgeWeight}");
            }

        }

        public static List<Edge> KruskalMST(Graph graph, int nodeAmount)
        {
            List<Edge> result = new List<Edge>(); 
            DisjointSet ds = new DisjointSet(nodeAmount+1); // +1 to fix the array size

            
            graph.edges.Sort((e1, e2) => e1.edgeWeight.CompareTo(e2.edgeWeight));

            
            foreach (Edge edge in graph.edges)
            {
                int set1 = ds.Find(edge.fromNode); 
                int set2 = ds.Find(edge.toNode); 

                
                if (set1 != set2)
                {
                    result.Add(edge); 
                    ds.Union(set1, set2); 
                }
            }


            

            return result; 
        }


    }

    public class Node
    {
        public int id { get; }
        public Node(int id)
        {
            this.id = id;
        }


    }

    public class Edge
    {

        public int fromNode { get; }
        public int toNode { get; }
        public int edgeWeight { get; }

        public Edge(int fromNode, int toNode, int edgeWeight)
        {
            this.fromNode = fromNode;
            this.toNode = toNode;
            this.edgeWeight = edgeWeight;
        }
    }

    public class Graph
    {
        private List<Node> nodes;
        public List<Edge> edges { get; }

        public Graph()
        {
            nodes = new List<Node>();
            edges = new List<Edge>();
            
        }

        public void CreateNode(int id)
        {
            var newNode = new Node(id);
            nodes.Add(newNode);
        }

        public void CreateEdge(int fromId, int toId, int weight)
        {
            var edge = new Edge(fromId, toId, weight);
            edges.Add(edge);

        }

        public void Display()
        {
            Console.WriteLine("Graph Connections:");
            foreach (var edge in edges)
            {
                Console.WriteLine($"FromNode: {edge.fromNode}, ToNode: {edge.toNode}, EdgeWeight: {edge.edgeWeight}");

            }

        }


    }

    public class DisjointSet
    {
        private int[] parent; 

        
        public DisjointSet(int size)
        {
            parent = new int[size];
            for (int i = 0; i < size; i++)
                parent[i] = i; 
        }

        
        public int Find(int item)
        {
            if (parent[item] != item) 
                parent[item] = Find(parent[item]); 
            return parent[item]; 
        }

        public void Union(int set1, int set2)
        {
            int root1 = Find(set1); 
            int root2 = Find(set2); 
            if (root1 != root2) 
                parent[root2] = root1; 
        }
    }

    
   
}
