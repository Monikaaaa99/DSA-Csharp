class Program{

    public static void PrintArray(int []arr){
        for(int i=0;i<arr.Length;i++){
        Console.Write(arr[i]);
       }
       Console.WriteLine();
    }
 //time complexity =o(n^2)
    public static void InsertionSort(int []arr){ //n-1 times
        for(int i=1;i<arr.Length;i++){ //loop through unsorted array
            int current=arr[i]; //taking up current element
            int j=i-1; //j is the index of last element of the sorted array
            while(j>=0 && current<arr[j]){
                arr[j+1]=arr[j];
                j--;
            }
            //placement
            arr[j+1]=current;
        }
        PrintArray(arr);
    }
    public static void Main(string[] args){
       int []arr={7,8,3,1,2};
       InsertionSort(arr);
       
    }
}