class Program{

    public const double N= 1e5+2;
    public static readonly double []dp=new double[(int)N];

    public static int TabulationMethod(int n){
        int prev2=0;
        int prev1=1;
      for(int i=2; i<n;i++){
         int curr=prev2+prev1;
         prev2=prev1;
         prev1=curr;
      }
      return prev1;
    }


    public static void Main(string[] args){
        int n=10000;
        Console.WriteLine(TabulationMethod(n));

    }
}