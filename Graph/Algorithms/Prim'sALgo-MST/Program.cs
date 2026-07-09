//this is prefered BFS as if the graph is broken also it works

using System.Net;
using System.Runtime.Serialization;

class Progarm{

 public class Edge{
    public int src;
    public int dst;
    public int wt;
    public Edge(int src, int dst, int wt){
        this.src = src; 
        this.dst = dst;
        this.wt = wt;
    }
 }

 public static void CreateGraph(List<Edge> []graph){
    for(int i=0;i<graph.Length;i++){
        graph[i]=new List<Edge>();  //creating empty list at each index or else it throws null exception bcz before initialising each index will have null stored in it
    }
    graph[0].Add(new Edge(0,1,10));
    graph[0].Add(new Edge(0,2,15));
    graph[0].Add(new Edge(0,3,30));

    graph[1].Add(new Edge(1,0,10));
    graph[1].Add(new Edge(1,3,40));
    
    graph[2].Add(new Edge(2,0,15));
    graph[2].Add(new Edge(2,3,50));

    graph[3].Add(new Edge(3,1,40));
    graph[3].Add(new Edge(3,2,50));

 }

 public class Pair:IComparable<Pair>{ //it makes its object comparable and helps to sort it
    public int node;
    public int cost;

    public Pair(int node, int cost){
        this.node = node;
        this.cost = cost;
    }
     //compares based on dist
        public int CompareTo(Pair p)
        {
            return this.cost-p.cost; //compares based on distance in ascending order
            //for ascending order p.cost-this.cost
        }
    }

    public static void PrimsAlgo(List<Edge> []graph,int vertices){
         PriorityQueue<Pair,Pair> queue = new PriorityQueue<Pair,Pair>(); //non mst set
         List<Edge> ans=new List<Edge>();
         int[] key = new int[vertices];
         int[] parent = new int[vertices];
         Boolean []visted=new Boolean[vertices]; //mst set

         int finalcost=0; 
         queue.Enqueue(new Pair(0,0),new Pair(0,0)); //adding src to non mst set
         while(queue.Count > 0){
            Pair current=queue.Dequeue(); //returns node with min cost 
            if(visted[current.node]==false){
                visted[current.node]=true;
                //Console.WriteLine($"Edges are : {current.node}");
                //the node which is dequeued will have min cost, thus it is being added 
                finalcost+=current.cost;

                //looping through all the neighbours of current and adding them to PQ if it is not visted
                for(int i=0;i<graph[current.node].Count;i++){
                    Edge e=graph[current.node][i];
                    if(visted[e.dst]==false){
                        queue.Enqueue(new Pair(e.dst,e.wt),new Pair(e.dst,e.wt));
                        parent[e.dst]=current.node;
                    }
                    
                }
            }
            
       }
       Console.WriteLine("min cost of mst:"+finalcost);
       for(int i=1;i<vertices;i++){
        Console.WriteLine($"{parent[i]}->{i}");
       }
    }
 
 public static void Main(String[] args) {
    int vertices=4;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    PrimsAlgo(graph,vertices);
 }
}