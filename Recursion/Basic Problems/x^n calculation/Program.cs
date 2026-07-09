class Progarm{
 
 //stack height=n
    public static int Power(int x,int n){
        if(x==0){ //base case-1
            return 0;
        }
        if(n==0){ //base case-2
            return 1;
        }
        int xpowerxm1=Power(x,n-1);
        int xpower=x*xpowerxm1;
        return xpower;

    }

//stack height = logn 
    public static int PowerLog(int x,int n){
        if(x==0){ //base case-1
            return 0;
        }
        if(n==0){ //base case-2
            return 1;
        }
        //if n is even
        if(n%2==0){
            return PowerLog(x,n/2)*PowerLog(x,n/2);
        }
        else{
            return PowerLog(x,n/2)*PowerLog(x,n/2)*x;
        }
    }
    public static void Main(String[] args){
        int x=2;
        int n=5;
        Console.WriteLine(Power(x,n));
        Console.WriteLine(PowerLog(x,n));
        
    }
}