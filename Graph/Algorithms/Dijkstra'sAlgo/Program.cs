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
    graph[0].Add(new Edge(0,1,2));
    graph[0].Add(new Edge(0,2,4));

    graph[1].Add(new Edge(1,3,7));
    graph[1].Add(new Edge(1,2,1));
    
    graph[2].Add(new Edge(2,4,3));

    graph[3].Add(new Edge(3,5,1));

    graph[4].Add(new Edge(4,3,2));
    graph[4].Add(new Edge(4,5,5));
 }

 public class Pair:IComparable<Pair>{ //it makes its object comparable
    public int node;
    public int dist;

    public Pair(int node, int dist){
        this.node = node;
        this.dist = dist;
    }
     //compares based on dist
        public int CompareTo(Pair p)
        {
            return this.dist-p.dist; //compares based on distance in ascending order
            //for ascending order p.dist-this.dist
        }
    }
//O(E+ElogV)
 public static void Dijkstra(List<Edge> []graph,int src,int vertices){
    PriorityQueue<Pair,Pair> queue = new PriorityQueue<Pair,Pair>();
    int []dist=new int[vertices];
    Boolean []visted=new Boolean[vertices];
    //initialising all the values except src to infinity
    for(int i=0;i<vertices;i++){
        if(i!=src){
            dist[i]=int.MaxValue;
        }
    }
    //adding the src and its dist to the PQ
    queue.Enqueue(new Pair(0,0),new Pair(0,0));
    while(queue.Count>0){
        //taking current as the element which has shortest distance(which will be sorted in PQ)
        Pair current=queue.Dequeue();
        //visting the node which has not been visted
        if(visted[current.node]==false){
            visted[current.node]=true;
            //looping through the graph 
            for(int i=0;i<graph[current.node].Count;i++){
                Edge e=graph[current.node][i];
                int u=e.src;
                int v=e.dst;
                int w=e.wt;
                //relaxation ie, checking for the shortest distance and adding then
                if(dist[u]+w<dist[v]){
                   dist[v]=dist[u]+w;
                   queue.Enqueue(new Pair(v,dist[v]),new Pair(v,dist[v]));
                }
            }
        }
    }
    for(int i=0;i<vertices;i++){
        Console.Write(dist[i]+" ");
    }
 }
 public static void Main(String[] args) {
    int vertices=6;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    Boolean []visted=new Boolean[vertices];
    Dijkstra(graph,0,vertices);
 }
}