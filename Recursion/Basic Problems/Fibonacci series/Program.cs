using System.ComponentModel;

class Progarm{

    public static void Fibonacci(int a ,int b,int n){
        if(n==0){
            return;

        }
      int c= a+b;            //a b c
      Console.WriteLine(c);  //0 1 1   for next iteration - a b c (0 1 1 2)
      Fibonacci(b,c,n-1);    //now a will be b and b will be c     

    }
    public static void Main(String[] args){
      int a=0; int b=1;
      int n=7;
      Console.WriteLine(a);
      Console.WriteLine(b);
      Fibonacci(a,b,n-2);   //why n-2 bcz a and b ie first two terms are already printed

     }
}