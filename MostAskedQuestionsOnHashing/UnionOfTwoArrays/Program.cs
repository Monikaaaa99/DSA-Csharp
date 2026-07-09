using System.Globalization;
class Program{

    public static void union(int []arr1,int []arr2){
        HashSet<int> set = new HashSet<int> ();
        //Hashset adds only unique elements
        //looping through the first arr and adding them to hashset
        for (int i = 0;i < arr1.Length; i++) {
            set.Add (arr1[i]);
        }
        //looping through the second arr and adding them to hashset
        for(int j=0;j < arr2.Length;j++){
            set.Add (arr2[j]);
        }
        Console.WriteLine(set.Count);
        //Console.WriteLine (set);
    }
    public static void Main(string[] args){
        int []arr1 = { 1,2,2,2,2,2,2,2,3,3,3,3,3,4,4,4};
        int []arr2 = { 6,3,9,2,9,4,5};
        union(arr1, arr2);

    }
}
