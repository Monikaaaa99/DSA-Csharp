class Program{

    public static void Rotate(int []arr){
        int lastElement=arr[arr.Length-1];
        int n=arr.Length;
        for(int i=n-1;i>0;i--){
            arr[i]=arr[i-1];
        }
        arr[0]=lastElement;
        Console.WriteLine("Rotated array:");
        for(int j=0;j<n;j++){
            Console.Write(arr[j]);
        }
    }
    public static void Main(string[] args){
        int []arr={8,7,3,6,4};
        Rotate(arr);
    }
}
