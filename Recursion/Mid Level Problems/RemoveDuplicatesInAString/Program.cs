class Progarm{

    public static Boolean []IsDuplicate=new bool[26];

    public static void RemoveDuplicates(int index,string str,string newString){
        if(index==str.Length){
            Console.WriteLine(newString);
            return;
        }
        
        char currChar=str[index];
        int duplicateIndex=currChar-'a';
        if(IsDuplicate[duplicateIndex]){
            RemoveDuplicates(index+1,str,newString);
        }
        else{
            newString+=currChar;
            IsDuplicate[duplicateIndex]=true;
            RemoveDuplicates(index+1,str,newString);
        }
    }
    public static void Main(String[] args){
        String str="abbccd";
        RemoveDuplicates(0,str,"");
    }
}