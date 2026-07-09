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
    
    graph[2].Add(new Edge(2,3));
    graph[3].Add(new Edge(3,1));
    graph[4].Add(new Edge(4,0));
    graph[4].Add(new Edge(4,1));
    graph[5].Add(new Edge(5,0));
    graph[5].Add(new Edge(5,2));
 }
 public static void TopologicalSorting(List<Edge> []graph,Boolean []visited,int current,Stack<int> stack){
    visited[current]= true;
    for(int i=0;i<graph[current].Count;i++){
        Edge e= graph[current][i];
        if(visited[e.dst]==false){
            TopologicalSorting(graph,visited,e.dst,stack);
        }
    }
    stack.Push(current);
 }

 public static void TopSort(List<Edge> []graph,int vertices){
    Boolean []visited = new Boolean[vertices];
    Stack<int> stack = new Stack<int>();
    for(int i=0;i<vertices;i++){
        if(visited[i]==false){
            TopologicalSorting(graph,visited,i,stack);
        }
    }
    while(stack.Count > 0){
        Console.Write(stack.Pop()+"");
    }
 }
 public static void Main(String[] args) {
    int vertices=6;
    List<Edge> []graph= new List<Edge>[vertices];
    CreateGraph(graph);
    TopSort(graph,vertices);
 }
}