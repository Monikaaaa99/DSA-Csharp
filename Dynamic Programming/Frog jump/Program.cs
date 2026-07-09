using System.Numerics;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;

class Program{

    public static int FrogJump(int index,Vector<int> heights){
        if(index==0){
            return 0;
        }
        int left=FrogJump(index-1,heights)+Math.Max(heights[index],heights[index-1]);
        int right=int.MaxValue;
        if(index>1){
            right=FrogJump(index-2,heights)+Math.Max(heights[index],heights[index-2]);
        }
            
    
        return Math.Min(left,right);
    }

    public static void Main(string[] args){
        int n=5;
        Vector<int> heights = new Vector<int>();
        Console.WriteLine(FrogJump(n-1,heights));

    }
}
