using System.Diagnostics;

class Program{
    class Stack{
        public  int []elements;
        public  int top;

        public static int max;
        public Stack(int size){
            elements=new int[size];
            max=size;
            top = -1;
        }

        public void Push(int element){
            if(top==max-1){
                Console.WriteLine("stackOverflow");
            }
            elements[++top]=element;
        }
        public int Pop(){
            if(top==-1){
                Console.WriteLine("Stack Underflow");
            }
            return elements[top--];
        }

        public int Peek(){
            if(top==-1){
                Console.WriteLine("Stack is empty");
            }
            return elements[top];
        }

        public void Display(){
            for(int i=0;i<elements.Length;i++){
                Console.Write(elements[i]);
            }
            Console.WriteLine();
        }


    }

    public static void Main(string[] args){
        Stack stack = new Stack(5);
        stack.Push(1);
        stack.Push(2);
        stack.Push(5);
        stack.Push(6);
        stack.Push(7);
        Console.Write("The stack is :");
        stack.Display();
        Console.WriteLine("Popped ELement :"+" "+stack.Pop());
        Console.WriteLine("Top element is:"+" "+stack.Peek());
    }

}
