class Program{

    public class Node{
        public int value;
        public Node right, left;

        public Node(int value) { this.value = value;left=right=0;}
    }

    public class Binarytree{
        public  Node insert(Node root,int data){
        if(root==null){
            root=new Node(data);
            return root;
        }
        Queue<Node> queue=new Queue<Node>();
        queue.Enqueue(root);
        while(queue.Count!=0){
            Node temp=queue.Dequeue(); //current node
            if(temp.left==null){
                temp.left=new Node(data);
                break;
            }else{
                queue.Enqueue(temp.left);
            }
            if(temp.right==null){
                temp.right=new Node(data);
                break;
            }else{
                queue.Enqueue(temp.right);
            }
        }
        return root;

    }
    }
    public static void Main(string[] args){
        Node root=null;
        int []tree={1,2,4,-1,-1,5,-1,-1,3,-1,6,-1,-1}; //-1 represents null node
        Binarytree Btree=new Binarytree();
        for(int i=0;i<tree.Length;i++){
            Btree.insert(root,tree[i]);
            Console.WriteLine(tree[i]);
        }
    }
}