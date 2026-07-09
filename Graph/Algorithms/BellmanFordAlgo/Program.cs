//this is prefered BFS as if the graph is broken also it works

using System.Net;
using System.Numerics;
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

    graph[1].Add(new Edge(1,2,-4));
    
    graph[2].Add(new Edge(2,3,2));

    graph[3].Add(new Edge(3,4,4));

    graph[4].Add(new Edge(4,1,-1));

 } 
 public static void BellMan(List<Edge> []graph,int src,int vertices){
    int []dist=new int[vertices];
    //initialising all the values except src to infinity
    for(int i=0;i<vertices;i++){
        if(i!=src){
            dist[i]=int.MaxValue;
        }
    }
    for(int k=0;k<vertices-1;k++){ //O(V)
    //O(E)
        for (int i=0;i<vertices;i++){ //looping through vertices
            for(int j=0;j<graph[i].Count;j++){ //looping through edges
                Edge e =graph[i][j];
                //relaxation
                int u=e.src;
                int v=e.dst;
                int w=e.wt;
                if(dist[u]!=int.MaxValue && dist[v]>dist[u]+w){  // bcz in this language, if infinity+ any value will become smaller value(negative)
                    dist[v]=dist[u]+w; //upating v  
                }
            }
        }
    }
    //detect -ve wt cycle
     for (int i=0;i<vertices;i++){ //looping through vertices
            for(int j=0;j<graph[i].Count;j++){ //looping through edges
                Edge e =graph[i][j];
                //relaxation
                int u=e.src;
                int v=e.dst;
                int w=e.wt;
                if(dist[u]!=int.MaxValue && dist[v]>dist[u]+w){  //if the values are still getting changed
                    Console.WriteLine("-ve wt cycle");
                }
            }
        }
    for(int i=0; i<dist.Length;i++){
        Console.Write(dist[i]+" ");
    }
 }
 public static void Main(String[] args) {
    int vertices=5;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    Boolean []visted=new Boolean[vertices];
    Boolean []recursion=new Boolean[vertices];
    BellMan(graph,0,vertices);
 }
}