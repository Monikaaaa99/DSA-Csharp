class Program{

    public static void PrintArray(int []arr){
        for(int i=0;i<arr.Length;i++){
        Console.Write(arr[i]);
       }
       Console.WriteLine();
    }
 //time complexity =o(n^2)
    public static void BubbleSort(int []arr){ //n-1 times
        for(int i=0;i<arr.Length-1;i++){ //n-1,n-2,n-3......times
            for(int j=0;j<arr.Length-i-1;j++){ //at each iteration one element is sorted so length-i-1
              if(arr[j]>arr[j+1]){
                //swap
                int temp=arr[j];
                arr[j]=arr[j+1];
                arr[j+1]=temp;
            }
            }
        }
        PrintArray(arr);
        
    }
    public static void Main(string[] args){
       int []arr={7,8,3,1,2};
       BubbleSort(arr);
       
    }
}