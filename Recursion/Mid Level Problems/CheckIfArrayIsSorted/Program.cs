//for strictly increasing
class Progarm{
    public static Boolean IsSorted(int []List,int index){
        if(index==List.Length-1){
            return true;
        }
        if(List[index]<List[index+1]){
            return IsSorted(List,index+1);
        }else{
            return false;
        }
        
    }
    public static void Main(String[] args){
        int []List={1,3,5};
        Console.WriteLine(IsSorted(List,0));

    }
}