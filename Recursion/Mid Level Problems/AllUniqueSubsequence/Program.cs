class Progarm{
    public static void Subsequences(string str,int index,string newString,HashSet<string> set){
        if(index==str.Length){
            if(set.Contains(newString)){
                return;
            }else{
              Console.WriteLine(newString);
              set.Add(newString);
              return;
            }
            
        }
        char currChar=str[index];
        //chose to add
        Subsequences(str,index+1,newString+currChar,set);
        //not to chose
        Subsequences(str,index+1,newString,set);
    }
    public static void Main(String[] args){
        string str="aaa";
        HashSet<string> set = new HashSet<string>();
        Subsequences(str,0,"",set);

    }
}