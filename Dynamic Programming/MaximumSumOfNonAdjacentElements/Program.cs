using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;

class Program{

    public static int MaxSum(int index,int []arr, int []dp){

        if(index==0){
            return arr[0];
        }
        if(index<0){
            return 0;
        }
        if(dp[index]!=-1){
            return dp[index];
        }
        int addNum=arr[index]+MaxSum(index-2,arr,dp);
        int notAddNum=0+MaxSum(index-1,arr,dp);
        return dp[index]=int.Max(addNum,notAddNum);
    }
    public static void Main(string[] args){
       int []arr={1,2,3,4,5,6,7,8};
       int []dp=new int[arr.Length];
       for(int i=0;i<dp.Length;i++){
        dp[i]=-1;
       }
     Console.WriteLine("For Memoisation: "+MaxSum(arr.Length-1,arr,dp)); //memoisation
       //Tabulation
       //For space optimisation: here we are using dp[i-2],dp[i-1] so assigning them as prev1=dp[i-2],prev=dp[i-1] and curr =0
       int prev=arr[0];
       int prev1=0;  //ie negative
       for(int k=1;k<arr.Length;k++){
        int take=arr[k];
        if(k>1){
            take+=prev1;
        }
        int notTake=0+prev;
        int curr=int.Max(take,notTake);
        prev=curr;
        prev1=prev;

       }
      Console.WriteLine("For Tabulation:"+prev);
    }
}