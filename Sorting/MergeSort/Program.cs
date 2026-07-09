using System.Globalization;

class Progarm{

    public static void Conquer( int []arr,int si,int mid,int ei){
        int []merger=new int [ei-si+1]; //it is zero based indexing so adding 1
        int idx1= si; //starting index for sorted arr1
        int idx2= mid+1; //starting index for sorted arr2
        int x=0; //index for new merge array
        //O(n)
        while(idx1<=mid && idx2<=ei){
            if(arr[idx1]<=arr[idx2]){ //comparing each in sorted arr1 and sorted arr2
                merger[x]=arr[idx1]; //if element in arr1 is less adding it to merge arr
                x++; idx1++ ; //increasing idx 
            }else{
                merger[x]=arr[idx2]; //if element in arr2 is less adding it to merge arr
                x++; idx2++;
            }
        }
        //adding remaining elements when the index of any 1 array has been reached the end
        while(idx1<=mid){
            merger[x]=arr[idx1];
            x++; idx1++;
        }
        while(idx2<=ei){
            merger[x]=arr[idx2];
            x++; idx2++;
        }
        //copying all from merge array to original array
        for (int i=0, j=si;i<merger.Length;i++,j++){
            arr[j]=merger[i];
        }
    }
    public static void Divide( int []arr,int si,int ei){
        if(si>=ei){
            return;
        }
        //O(logn)
         int mid=si+(ei-si)/2;//(si+ei)/2 --in this , when int value increase when added them and increases space
         Divide(arr,si,mid);
         Divide(arr,mid+1,ei);
         Conquer(arr,si,mid,ei);
    }
    public static void Main(String[] args){
        int []arr={6,3,9,5,2,8};
        int n=arr.Length;
        Divide(arr,0,n-1);
        for(int i=0;i<n;i++){
            Console.Write(arr[i]+" ");
        }
        Console.WriteLine();
    }
}
