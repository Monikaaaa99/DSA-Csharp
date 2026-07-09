using System.ComponentModel;
using System.Numerics;
using System.Transactions;

class Program{

    public static int robber(int index,int []houses,int []dp){

        if(index==0){
            return houses[0];
        }
        if(index==houses.Length-1){
            return houses[houses.Length-1];
        }
        if(dp[index]!=-1){
            return dp[index];
        }
        int rob=houses[index]+robber(index-2,houses,dp);
        int dontRob=0+robber(index-1,houses,dp);
        return dp[index]=int.Max(dontRob,rob);
    }
    public static void Main(string[] args){
        int []houses = {1,2,3,1};
        int n=houses.Length;
        if(n==1){return;}   //ideally return houses[0];
        // Memoisation
        int []dp=new int[n];
        for(int i=0;i<n-1;i++){
            dp[i]=-1;
        }
        int []temp1=new int[n-1];
        int []temp2=new int[n-1];
        Array.Copy(houses,1,temp1,0,n-1);
        Array.Copy(houses,0,temp2,0,n-1);
        //tabulation
        int prev=dp[0];
        int prev1=0;
        for(int k=1;k<n;k++){
            int take=houses[k];
            if(k>1){
               take+=dp[k-2];
            }
            int notTake=0+dp[k-1];
            int curr=int.Max(take,notTake);
            prev=curr;
            prev1=prev;
        }
        Console.WriteLine("For Tabulation:"+prev);
        Console.WriteLine("For Memoisation:"+int.Max(robber(temp2.Length-1,temp2,dp),robber(temp1.Length-1,temp1,dp)));

    }
}
