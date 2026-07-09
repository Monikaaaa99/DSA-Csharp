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
    graph[0].Add(new Edge(0,2));
    //that starts from 1
    graph[1].Add(new Edge(1,0));
    graph[1].Add(new Edge(1,3));
    //that starts from 2
    graph[2].Add(new Edge(2,0));
    graph[2].Add(new Edge(2,4));
    //that starts from 3
    graph[3].Add(new Edge(3,1));
    graph[3].Add(new Edge(3,4));
    graph[3].Add(new Edge(3,5));

    graph[4].Add(new Edge(4,2));
    graph[4].Add(new Edge(4,3));
    graph[4].Add(new Edge(4,5));

    graph[5].Add(new Edge(5,3));
    graph[5].Add(new Edge(5,4));
    graph[5].Add(new Edge(5,6));

    graph[6].Add(new Edge(6,5));

 }
 public static void BFS(List<Edge> []graph,int vertices,Boolean []visted,int start){
    //queue is created to store the neighbours
    Queue<int> queue = new Queue<int>();
    //for broken graph one starting point is not enough, so when ever visted is false then a new start point is created
    queue.Enqueue(start);
    //running until the queue is empty
    while(queue.Count!=0){
        //setting current as the dequeued element , initially it is zero
       int current=queue.Dequeue();
       //performs the operation only if the node is not visited, if visted it won't visit again
       if(visted[current]==false){
        //printing the current 
        Console.WriteLine(current);
        //marking the index of current as true ie visited
        visted[current]=true;
        //adding the neighbours of current to queue by looping through the lists of the index
        for(int i=0; i<graph[current].Count;i++){ //looping till the lenght of list at that index
            Edge e=graph[current][i];             //getting the edge value of the current index and ith value of list
            queue.Enqueue(e.dst);                //enqueue the dst which is the neighbour 
        }
       }
    }

 }

 public static void DFS(List<Edge> []graph,int current,Boolean []visted){

        Console.WriteLine (current);
        visted[current]=true;

        for(int i=0; i<graph[current].Count;i++){
            Edge e=graph[current][i];
            //we will vist the e.dst of the current node only if it is not visited
            if(visted[e.dst]==false){
              DFS(graph,e.dst,visted);
            }
            
        }
       
 }

 public static void PrintAllPath(List<Edge> []graph,int current,Boolean []visted,string path,int target){

    if(current==target){
        Console.WriteLine(path);
        return;
    }
    for(int i=0; i<graph[current].Count;i++){
        Edge e=graph[current][i];
        if(visted[e.dst]==false){
            //marking it as true to avoid looping within nodes before reaching destination
            visted[current]=true;
            //adding e.dst to path 
            PrintAllPath(graph,e.dst,visted,path+e.dst,target);
            //setting it to false when returing back after reaching destination bcz, single node can be visted  multiple times as path can be over same nodes
            visted[current]=false;
        }
    }
 }
 public static void Main(String[] args) {
    int vertices=7;
    List<Edge> []graph= new List<Edge>[vertices];
    int source=0;
    int target=5;
    CreateGraph(graph);
     //array of type boolean is used to track if the node is visted before, initially all the indeces will have false
    Boolean []visted=new Boolean[vertices];
    PrintAllPath(graph,source,visted,"0",target); //current at beggining is source
    Console.WriteLine("");
 }
}