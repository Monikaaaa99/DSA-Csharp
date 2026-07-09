class Program{

    public class Node{
        public int value;
        public Node link;
    }
    Node top;
    public Program() { 
        this.top=null;
    }
    public void Push(int x){
        Node temp=new Node();
        if(temp==null){
            Console.WriteLine("Stack overflow");
        }
        temp.value=x;
        temp.link=top;
        top=temp;
    }
    public void Pop(){
        top=top.link;
    }
    public void Display(){
        Node temp=top;
        while (temp!=null){
            Console.Write(+temp.value+"->");
            temp=temp.link;
        }
    }
    public static void Main(string[] args){
        Program p=new Program();
        p.Push(2);
        p.Push(10);
        p.Push(20);
        p.Push(21);
        p.Display();
        p.Pop();
        Console.WriteLine(" ");
        p.Display();
        

    }
}