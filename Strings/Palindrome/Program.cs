using System.Text;

class Program{

    public static Boolean Palindrome(string name){
        Stack<char> Pchecker=new Stack<char>();
        StringBuilder  reverse= new StringBuilder();;
        for(int i=0;i<name.Length;i++){
            Pchecker.Push(name[i]);
        }
        while(Pchecker.Count>0){
            reverse.Append(Pchecker.Pop());
        }
        string reversed=reverse.ToString();
        if(reversed==name){
            return true;
        }
        return false;
        
    }
    public static void Main(string[] args){
        string name="malayalam";
        if(Palindrome(name)){
            Console.WriteLine($"The Given word {name} is a palindrome");
        }else{
            Console.WriteLine($"The Given Word {name} is not a palindrome");
        }
       
    }
}