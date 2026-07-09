class Progarm{
    public static void Subsequences(string str,int index,string newString){
        if(index==str.Length){
            Console.WriteLine(newString);
            return;
        }
        char currChar=str[index];
        //chose to add
        Subsequences(str,index+1,newString+currChar);
        //not to chose
        Subsequences(str,index+1,newString);
    }
    public static void Main(String[] args){
        string str="aaa";
        Subsequences(str,0,"");

    }
}