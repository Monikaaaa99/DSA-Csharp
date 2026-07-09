class Progarm{

    public static void printSubset(List<int> subset){
        for(int i=0;i<subset.Count;i++){
            Console.Write(subset[i]+" ");
        }
        Console.WriteLine();
    }
    public static void FindSubsetOfNNaturalNumbers(int n,List<int> subset){
        if(n==0){
            printSubset(subset);
            return;
        }

        //adding the number
        subset.Add(n);
        FindSubsetOfNNaturalNumbers(n-1,subset);

        //not adding
        subset.RemoveAt(subset.Count-1);
        FindSubsetOfNNaturalNumbers(n-1, subset);


    }
    public static void Main(String[] args){
       int n=3;
       List<int> subset=new List<int>();
       FindSubsetOfNNaturalNumbers(n,subset);
    }
}