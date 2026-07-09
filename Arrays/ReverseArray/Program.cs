class Program{

    public static void ReverseArray(int []arr){
       //using stack --O(n)
        Stack<int> reverse=new Stack<int>();

        for(int i=0;i<arr.Length;i++){
            reverse.Push(arr[i]);
        }
        Console.WriteLine("Using Stack:");
        while(reverse.Count>0){
          
            Console.Write( reverse.Pop());
        }
        Console.WriteLine();

        //bruteforce approach --O(n^2)
        int []reversearr=new int[arr.Length];
        for(int i=0;i<arr.Length;i++){
            reversearr[i]=arr[arr.Length-i-1];
        }
        Console.WriteLine("Using Array:");
        for(int i=0; i<reversearr.Length;i++){
            Console.Write(reversearr[i]);
        }
       

    }
    public static void Main(string[] args){
        int []arr={4,3,9,7,8};
        ReverseArray(arr);
    }
}
