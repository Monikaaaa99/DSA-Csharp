using System.Runtime.CompilerServices;

public class Program{
    public static void printRev(string str,int index){
        if(index==0){
            Console.Write(str[index]);
            return;
        }
         Console.Write(str[index]);
         printRev(str,index-1);
    }
    public static void Main(string[] args){
        String str="monika";
        printRev(str,str.Length-1);

    }
}