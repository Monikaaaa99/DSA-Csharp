using System.Collections.Concurrent;
using System.Net;

class Program{

    public static int Partition(int []arr,int low,int high){
        int  pivot= arr[high];
        int i=low-1;
        for(int j=low;j<high;j++){
            if(arr[j]<pivot){
                i++;
                //swap --swaping it when a lower element than pivot is found--adding all the smaller at front
                int temp1=arr[i];
                arr[i]=arr[j];
                arr[j]=temp1; 

            }
        }
        //swapping the pivot element to i+1 position ie, after placing all the smaller elements are placed
        i++;
        int temp=arr[i];
        arr[i]=pivot;
        arr[high]=temp;
        return i;  //pivot index after partitioning
    }

    public static void QuickSort(int []arr,int low,int high){
        if(low<high){
            int pivotIndex=Partition(arr,low,high);
            //for values lower than pivot
            QuickSort(arr,low,pivotIndex-1);
            //for values higher than pivot
            QuickSort(arr,pivotIndex+1,high);
        }
    }
    public static void Main(string[] args){
        int []arr={6,3,9,5,2,8};
        int n=arr.Length;
        QuickSort(arr,0,n-1);
        //print
        for(int i=0;i<n;i++){
            Console.Write(arr[i]+" ");
        }
        Console.WriteLine();
    }
}