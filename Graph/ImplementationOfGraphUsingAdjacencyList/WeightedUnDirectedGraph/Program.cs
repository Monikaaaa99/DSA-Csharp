using System.Collections;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;

class Progarm{

 public class Edge{
    public int src;
    public int dst;
    public int weight;
    public Edge(int src, int dst,int weight){
        this.src = src; 
        this.dst = dst;
        this.weight = weight;
    }
 }

 public static void CreateGraph(List<Edge> []graph){
    for(int i=0;i<graph.Length;i++){
        graph[i]=new List<Edge>();  //creating empty list at each index or else it throws null exception bcz before initialising each index will have null stored in it
    }
    //that starts from 0
    graph[0].Add(new Edge(0,2,2));
    //that starts from 1
    graph[1].Add(new Edge(1,2,10));
    graph[1].Add(new Edge(1,3,0));
    //that starts from 2
    graph[2].Add(new Edge(2,0,2));
    graph[2].Add(new Edge(2,1,10));
    graph[2].Add(new Edge(2,3,-1));
    //that starts from 3
    graph[3].Add(new Edge(3,1,0));
    graph[3].Add(new Edge(3,2,-1));

 }
 public static void Main(String[] args) {
    int vertices=4;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    //print 2's neighbours
    for(int i=0;i<graph[2].Count;i++){
        //storing the src and dest value for that particular index in e 
        Edge e=graph[2][i];
        Console.WriteLine(e.dst+","+e.weight);
    }
 }
}

