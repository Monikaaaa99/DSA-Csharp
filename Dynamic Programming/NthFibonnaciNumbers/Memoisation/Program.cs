using System.Net;

class Program{

    public const double N= 1e5+2, MOD=1e9+7;

    //This is the loopup table
    public static readonly double []dp=new double[(int)N];
     //This much code will not work for larger inputs, it will give timeout issue so adding memoisation 
    public static int Fib(int n){
        if(n==0){
            return 0;
        }
        if(n==1){
            return 0;
        }
        if(n==2){
            return 1;
        }
        //this to check if the value is already calculated or not
        if(dp[n]!=-1){
            return (int)dp[n];
        }
        //if not calculated, it will calculated and store
        dp[n]=Fib(n-1)+Fib(n-2);
        return (int)dp[n];
    }
    public static void Main(string[] args){
        int n=100;
        for(int i=0;i<N;i++){
            dp[i]=-1;
        }
        Console.WriteLine(Fib(n));
    }
}