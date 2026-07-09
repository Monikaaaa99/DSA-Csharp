class Progarm{

    public static void PrintPermutation(string str,string permutation){
        if(str.Length==0){
            Console.WriteLine(permutation);
            return;
        }
        for(int i=0;i<str.Length;i++){
          char currChar=str[i];
          //for "abc" if curr is "a" then the new string will be "bc"
          string newStr=str.Substring(0,i)+ str.Substring(i+1);
          PrintPermutation(newStr, permutation+currChar);  //for level 2 we are calling for the string excluding the current string
        }
        

    }
    public static void Main(String[] args) {
        string str="abc";
        PrintPermutation(str," ");

    }
}