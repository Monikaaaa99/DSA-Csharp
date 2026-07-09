using System.Numerics;
using System.Runtime.Intrinsics.Arm;

class Progarm{

    public static int cutRod(int index,int []prices,int N,int [,]dp){
        if(index==0){
            return N*prices[0];
        }
        if(dp[index,N]!=-1){
            return dp[index,N];
        }
        int rodLength=index+1;
        int cut=int.MinValue;
        if(rodLength<=N){
            cut=prices[index]+cutRod(index,prices,N-rodLength,dp);
        }
        int notCut=0+cutRod(index-1,prices,N,dp);
        return dp[index,N]=int.Max(cut,notCut);

    }


    public static void Main(String[] args){
        int []prices={2,5,7,8,10};
        int N=prices.Length;
        //Memoisation
        int [,]dp=new int[N,N+1];
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N + 1; j++)
            {
                dp[i,j] = -1;
            }
        }
   
        Console.WriteLine("Memoisation: "+cutRod(N-1,prices,N,dp));
        //Tabulation
        //1st Initialise with 0
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N + 1; j++)
            {
                dp[i,j] = 0;
            }
        }
        //Write base condition
        for(int k=0;k<N;k++){
           dp[0,N]=N*prices[0];  //base condition
        }
        //Copying recursion //looping through the dp
        for(int m=0;m<N;m++){
            for(int n=0;n<N;N++){
                int rodLength=m+1;
                int cut=int.MinValue;
                if(rodLength<=N){
                cut=prices[m]+dp[m,N-rodLength];
                }
                int notCut=0+dp[m-1,N];
                dp[m,n]=int.Max(cut,notCut);
            }
        }
        Console.WriteLine("Tabulation:"+dp[N-1,N]);

    }
}