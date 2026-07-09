partial class Program{
    public class Edge{
        public int src;
        public int dst;
        public Edge(int src, int dst) { this.src = src; this.dst = dst;}
    }
    public static void CreateGraph(List<Edge> []graph){
        for(int i=0;i<graph.Length;i++){
            graph[i]=new List<Edge>();  //creating empty list at each index or else it throws null exception bcz before initialising each index will have null stored in it
        }
        graph[0].Add(new Edge(0,1));
        graph[0].Add(new Edge(0,2));
        graph[0].Add(new Edge(0,3));

        graph[1].Add(new Edge(1,0));
        graph[1].Add(new Edge(1,2));
        
        graph[2].Add(new Edge(2,0));
        graph[2].Add(new Edge(2,1));
        
        graph[3].Add(new Edge(3,0));
        graph[3].Add(new Edge(3,4));
        //graph[3].Add(new Edge(3,5));

        graph[4].Add(new Edge(4,3));
        //graph[4].Add(new Edge(4,5));

        // graph[5].Add(new Edge(5,3));
        // graph[5].Add(new Edge(5,4));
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
    public static void dfs(List<Edge> []graph,int current,Boolean []visted,int []dt,int []low, int time,int parent,Boolean []ap){
        visted[current]=true;
        dt[current]=low[current]=++time;
        int children=0;
        for(int i=0;i<graph[current].Count;i++){
            Edge e= graph[current][i];
            if(e.dst==parent){
                continue;
            }
            else if(visted[e.dst]==false){
                dfs(graph,e.dst,visted,dt,low,time,current,ap);
                low[current]=Math.Min(low[current],low[e.dst]);
                if(dt[current]<=low[e.dst] && parent!=-1){
                    ap[current]=true;
                }
                children++;
            }
            else{
                low[current]=Math.Min(low[current],dt[e.dst]);
            }

        }
        if(parent==-1 && children>0){
            ap[current]=true;
        }
    }
    
    public static void GetAp(List<Edge> []graph,int vertices){
        int []discoverytime=new int[vertices];
        int []low=new int[vertices];
        Boolean []visted=new Boolean[vertices];
        int time=0;
        Boolean []ap=new Boolean[vertices];
        for(int i=0;i<vertices;i++){
           if(visted[i]==false){
            dfs(graph,i,visted,discoverytime,low,time,-1,ap);
           }
        }

        for(int i=0;i<vertices;i++){
            if(ap[i]==true){
                Console.WriteLine("Articulation Point is :"+i);

            }
        }

    }

    public static void Main(string[] args){
        int vertices=6;
        List<Edge> []graph=new List<Edge>[vertices];
        CreateGraph(graph);
        GetAp(graph,vertices);
    }
}

 