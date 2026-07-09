using System.Runtime.CompilerServices;

class Program{
    public static string []keypad={".", "abc", "def", "ghi","jkl","mno","pqrs","tu","vwx","yz"};

//string str here is the input ie numbers
    public static void printCombination(string str,int index,string combination){
        if(index==str.Length){
            Console.WriteLine(combination);
            return;
        }
        Char currChar=str[index];
        string mapping= keypad[currChar-'0'];

        for(int i=0;i<mapping.Length;i++){
            printCombination(str,index+1,combination+mapping[i]); //initially it adds the charecters of level 1
        }
    }    
    public static void Main(string[] args){
      string str="2";
      printCombination(str,0,"");
    }
}