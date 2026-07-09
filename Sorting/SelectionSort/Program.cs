using System.Net;

class Program{

    public static void PrintArray(int []arr){
        for(int i=0;i<arr.Length;i++){
        Console.Write(arr[i]);
       }
       Console.WriteLine();
    }
 //Time complexity : O(n^2)
    public static void selectionSort(int []arr){
        for(int i=0;i<arr.Length-1;i++){ //runs n times
            int smallest=i;
            for(int j=i+1;j<arr.Length;j++){//run nu times
                if(arr[smallest]>arr[j]){
                    smallest=j;
                }
            }
            int temp=arr[smallest];
            arr[smallest]=arr[i];
            arr[i]=temp;

        }
       PrintArray(arr);
    }
    public static void Main(string[] args){
        int []arr={7,8,3,1,2};
        selectionSort(arr);

    }
}