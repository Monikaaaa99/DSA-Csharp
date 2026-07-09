class Progarm{

    public static int callGuest(int n){
        if(n<=1){ // when there is only 1 left, there is only 1 way to call the guest
            return 1;
        }
        //inviting induvidually
        int way1=callGuest(n-1);
        //inviting in pairs, n-1 can be called in pair and calling n-2 after selecting pairs
        int way2=(n-1)*callGuest(n-2);

        return way1+way2;
    }
    public static void Main(String[] args){
        int n=4;
        Console.WriteLine(callGuest(n));

    }
}