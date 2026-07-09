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
    graph[1].Add(new Edge(1,0));
    graph[0].Add(new Edge(0,2));
    graph[2].Add(new Edge(2,3));
    graph[3].Add(new Edge(3,0));
 }

 public static Boolean IsCycleDirected(List<Edge> []graph,Boolean []visited,int current,Boolean []recursionStack){
    visited[current]= true;
    recursionStack[current]= true;
    for(int i=0;i<graph[current].Count;i++){
        Edge e=graph[current][i];
        if(recursionStack[e.dst]==true){
            return true;
        }
        else if(visited[e.dst]==false){
            if(IsCycleDirected(graph,visited,e.dst,recursionStack)){
                return true;
            }
        }
    }
    recursionStack[current]=false;
    return false;
 }
 public static void Main(String[] args) {
    int vertices=6;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    Boolean []visted=new Boolean[vertices];
    Boolean []recursion=new Boolean[vertices];
    for(int i=0;i<vertices;i++){
        if(visted[i]==false){
            Boolean isCycle=IsCycleDirected(graph,visted,i,recursion);
            if(isCycle){
                Console.WriteLine(isCycle);
                break;
            }
        }
    }
    
 }
}