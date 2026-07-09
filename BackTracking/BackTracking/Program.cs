using System.Collections.Specialized;
using System.Data;

class Program{
    public static void printPermutation(string str,string perm,int index){

        if(str.Length==0){
            Console.WriteLine(perm);
        }
        for(int i=0;i<str.Length;i++){
            char currChar=str[i];
            string newStr=str.Substring(0,i) + str.Substring(i+1);
            printPermutation(newStr, perm+currChar,index+1);
        }
    }
    public static void Main(string[] args){
      String str="ABC";
      printPermutation(str,"",0);
   
    }
}