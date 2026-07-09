using System.Runtime.Intrinsics.Arm;

class Program{
    public static int UnboundedSnapsack(int index,int W,int []wt,int []val,int [,]dp){
      if(index==0){
        return ((int)(W/wt[0]))*val[0];
      }
      if(dp[index,W]!=-1){
        return dp[index,W];
      }
      int notToRob=0+UnboundedSnapsack(index-1,W,wt,val,dp);
      int toRob=int.MinValue;
      if(wt[index]<=W){
        toRob=val[index]+UnboundedSnapsack(index,W-wt[index],wt,val,dp);
      }
      return dp[index,W]=int.Max(toRob,notToRob);
    }
    public static void Main(string[] args){
        int []wt={2,4,6};
        int []val={5,11,13};
        int W=10;
        int n=wt.Length;
        int [,]dp=new int[n,W+1];
        //memoisation
        for(int i=0;i<n;i++){
            for(int j=0;j<=W;j++){
                dp[i,j]=-1;
            }
        }
        Console.WriteLine("Memoisation: "+UnboundedSnapsack(n-1,W,wt,val,dp));
        //Tabulation
        int []prev=new int[W+1]; //for index-1
        int []curr=new int[W+1]; //for index
        for(int k=0;k<W;k++){
           dp[0,W]=((int)(W/wt[0]))*val[0];
        }
        for(int m=1;m<n;m++){
            for(int c=0;c<W;c++){
                int notToRob=0+dp[m-1,W];
                int toRob=0;
                if(wt[m]<=W){
                    toRob=val[m]+dp[m,W-wt[m]];
                }
                dp[m,W]=int.Max(toRob,notToRob);
            }
        }
        Console.WriteLine("Tabulation:"+dp[n-1,W]);
    }
}