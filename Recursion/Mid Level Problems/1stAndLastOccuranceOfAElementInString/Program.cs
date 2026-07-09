class Progarm{

    public static int first=-1;
    public static int last=-1;

    public static void findOccurance(string str,int index,char element){
        if(index==str.Length){
            Console.WriteLine("First Occurance :"+first);
            Console.WriteLine("Last Occurance :"+last);
            return;
        }
        char currChar=str[index];
        if(currChar==element){
            if(first==-1){
                first=index;
            }
            else{
                last=index;
            }
        }
        findOccurance(str,index+1,element);
    }
    public static void Main(String[] args){
        string str="abaacdaefaah";
        findOccurance(str,0,'a');
    }
}