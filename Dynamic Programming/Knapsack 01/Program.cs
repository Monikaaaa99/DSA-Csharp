using System.Globalization;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;

class Progarm{

    public static int snapsack(int index,int W,int []wt,int []value,int [,]dp){
        if(index==0){
            if(wt[0]<W){
                return value[0];
            }
            else {
                return 0;
            }
        }
        if(dp[index,W]!=-1){  //memoisation
            return dp[index,W];
        }
        int notTake=0+snapsack(index-1,W,wt,value,dp);
        int take=int.MinValue;
        if(wt[index]<=W){
            take=value[index]+snapsack(index-1,W-wt[index],wt,value,dp);
        }
        return dp[index,W]=int.Max(take,notTake);

    }
    public static void Main(String[] args){
       
       int []wt={3,2,5};
       int []value={30,40,60};
       int W=6;
       int n=wt.Length;
       int [,]dp=new int[n,W+1]; 
       //Memoisation top-down approach
       for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < W+1; j++)
            {
                dp[i, j] = -1;
            }
        }

        //Tabulation bottom-up approach
        for(int i=wt[0];i<=W;i++){
            dp[0,i]=value[0];
        }
        for(int index=1;index<n;index++){
            for(int k=0;k<=W;k++){
                int notTake=0+dp[index-1,W];
                int take=int.MinValue;
                if(wt[index]<=W){
                    take=value[index]+dp[index-1,W-wt[index]];
                }
                dp[index,W]=int.Max(take,notTake);

            }

        }

      // Console.WriteLine(snapsack(n-1,W,wt,value,dp)); //memoisation
      Console.WriteLine(dp[n-1,W]);
    }
}