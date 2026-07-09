class Program{
    public class Edge{
        public int src;
        public int dst;
        public Edge(int src, int dst) { this.src = src; this.dst = dst;}
    }
    public static void CreateGraph(List<Edge> []graph){
        for(int i=0;i<graph.Length;i++){
            graph[i]=new List<Edge>();  //creating empty list at each index or else it throws null exception bcz before initialising each index will have null stored in it
        }
        graph[0].Add(new Edge(0,2));
        graph[0].Add(new Edge(0,3));

        graph[1].Add(new Edge(1,0));
        
        graph[2].Add(new Edge(2,1));

        graph[3].Add(new Edge(3,4));
    }

    public static void topSort(List<Edge> []graph,int current,Boolean []visted,Stack<int> s){
        visted[current]=true;
        for(int i=0;i<graph[current].Count;i++){
            Edge e=graph[current][i];
            if(visted[e.dst]==false){
              topSort(graph,e.dst,visted,s);
            }
        }
        //BackTracking
        s.Push(current);
    }
    public static void dfs(List<Edge> []graph,int current,Boolean []visted){
        visted[current]=true;
        Console.Write(" "+current);   //this will print the strongly connected component
        for(int j=0;j<graph[current].Count;j++){
            Edge e=graph[current][j];
            if(visted[e.dst]==false){
                dfs(graph,e.dst,visted);
            }
        }
    }
    public static void KosarajuAlgo(List<Edge> []graph,int vertices){
        //Step-1: To create stack and store topologically sorted nodes --O(V+E)
        Stack<int> stack = new Stack<int>();
        Boolean []visted= new Boolean[vertices];
        for(int i=0;i<vertices;i++){
            if(visted[i]==false){
                topSort(graph,i,visted,stack);
            }
        }
        //Step-2: Form transpose graph  --O(V+E)
        List<Edge> []transposeGraph=new List<Edge>[vertices];
        for(int i=0; i<vertices;i++){
            visted[i]=false;   //since this array is used before we need to clean it up as the same array will be used in step3
            transposeGraph[i]=new List<Edge>();  //initialising the graph with null values
        }
           //looping through the old graph and taking edges of them
        for(int i=0; i<vertices;i++){ //loop to vertices
            for(int j=0; j<graph[i].Count;i++){ //edges for each vertices
                Edge e=graph[i][j]; //currently e.src->e.dst  this should be reversed(here src is also i)
                transposeGraph[e.dst].Add(new Edge(e.dst,e.src));   //e.dst-->e.src  //e.dst will be src thus transposeGraph[e.dst]
            }
        }
       //Step-3: Perform DFS for the nodes poped from stack for transpose graph  --O(V+E)
       while(stack.Count>0){
        int current=stack.Pop();
        if(visted[current]==false){
            dfs(transposeGraph,current,visted); //after 1 dfs call, 1 scc component will be completed
        }
        Console.WriteLine(); //after printing scc giving a line space
       }

    }

    public static void Main(string[] args){
        int vertices=5;
        List<Edge> []graph=new List<Edge>[vertices];
        CreateGraph(graph);
        KosarajuAlgo(graph,vertices);
    }
}

