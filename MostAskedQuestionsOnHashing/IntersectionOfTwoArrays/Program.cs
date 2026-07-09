using System.Globalization;

class Progarm{

    public static int intersection(int[] a, int[] b) {
        HashSet<int> set = new HashSet<int>();
        int count=0; //initialising count to 0 which increase when common element is found
        for (int i=0; i<a.Length;i++){ //adding all the unique element of arr1 to hashset
            set.Add(a[i]);
        }
        for (int j=0; j<b.Length;j++){//looping through the arr2
            if(set.Contains(b[j])){//checking if the element in set is present in arr2
                count++;           //if present count is increased and the element is removed from the set 
                Console.Write(b[j]);
                set.Remove(b[j]);
            }
        }
        return count;
    }
    public static void Main(String[] args){
        int[] a = {1,2,3,3,8,4,6};
        int[] b = {1,2,3,4,5,6};
        int count =intersection(a,b);
        Console.WriteLine("");
        Console.Write($"The intersection of the given array is :{count}");

    }
}
