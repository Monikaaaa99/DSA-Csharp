//this is prefered BFS as if the graph is broken also it works

using System.Net;

class Progarm{

 public class Edge{
    public int src;
    public int dst;
    public Edge(int src, int dst){
        this.src = src; 
        this.dst = dst;
    }
 }

 public static void CreateGraph(List<Edge> []graph){
    for(int i=0;i<graph.Length;i++){
        graph[i]=new List<Edge>();  //creating empty list at each index or else it throws null exception bcz before initialising each index will have null stored in it
    }
    //that starts from 0
    graph[0].Add(new Edge(0,1));
    graph[0].Add(new Edge(0,4));
    //that starts from 1
    graph[1].Add(new Edge(1,0));
    graph[1].Add(new Edge(1,2));
    graph[1].Add(new Edge(1,4));
    //that starts from 2
    graph[2].Add(new Edge(2,1));
    graph[2].Add(new Edge(2,3));
    //that starts from 3
    graph[3].Add(new Edge(3,2));

    graph[4].Add(new Edge(4,0));
    graph[4].Add(new Edge(4,1));
    graph[4].Add(new Edge(4,5));

    graph[5].Add(new Edge(5,4));


 }
 
 public static Boolean IsCycleUndirected(List<Edge> []graph,Boolean []visited,int current,int parent){
      visited[current]= true;
      for(int i=0; i<graph[current].Count;i++){
        Edge e= graph[current][i];
        if(visited[e.dst]==true && e.dst!=parent){
            return true;
        }
        if(visited[e.dst]==false){ //if the neighbour is not visted then visting it, parent will be current
            if(IsCycleUndirected(graph,visited,e.dst,current)){
                return true;
            }
        }
    }
    return false;
 }
 public static void Main(String[] args) {
    int vertices=6;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    Console.WriteLine(IsCycleUndirected(graph,new bool[vertices],0,-1));
 }
}