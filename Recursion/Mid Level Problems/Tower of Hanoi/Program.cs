using System.Threading.Tasks.Dataflow;

class Progarm{ 
    public static void TowerOfHanoi(int n,string src,string helper,string dest){
        if(n==1){
            Console.WriteLine("transfer disk"+" "+n+" "+"from"+" "+src+" "+"to"+" "+dest);
            return;
        }
        TowerOfHanoi(n-1,src,dest,helper);//tranfering n-1 blocks from src to helper and thus here helper is the destination
        Console.WriteLine("transfer disk"+" "+n+" "+"from"+" "+src+" "+"to"+" "+dest);
        TowerOfHanoi(n-1,helper,src,dest);//transfering n-1 blocks from helper to src so helper is src and src is helper
    }
    public static void Main(String[] args){
        int n=3;
        TowerOfHanoi(n,"S","H","D");
    }
}