class Program{
    public class MyQueue{
        public static int front, rear,capacity;
        public static int []queue;
        public MyQueue (int key){
            front=rear=0;
            capacity=key;
            queue=new int[capacity];

        }
    public  void Enqueue(int data){
        if(capacity==rear){
            Console.WriteLine("Queue is full");
        }else{
            queue[rear]=data;
            rear++;
        }
        return;  
    }
    public  void Dequeue(){
        if(capacity==front){
            Console.WriteLine("Queue is empty");

        }else{
            for(int i=0;i<capacity;i++){
                queue[i]=queue[i+1];
            }
            if(rear<capacity){
                queue[rear]=0;
                rear--;
            }
        }
        return;
    }
    public void Display(){
        for(int i=front;i<rear;i++){
            Console.WriteLine("Queue is",queue[i]);
        }
    }

    public static void Main (string[] args) {
        MyQueue queue=new MyQueue(4);
        queue.Display();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        queue.Display();
        queue.Dequeue();
        queue.Dequeue();
        queue.Display();
        
        
    }
    }
}
