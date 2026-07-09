// if the distance from end point is n
// then the distance from head node will be size-n+1
// after deleting the node , the previous node shd be connected to nextnode //prv node =size-n
using System.Transactions;

class Progarm{
    public class Node{
        public int val;
        public Node next;
        public Node(int val, Node next) {
            this.val = val;
            this.next = next;
        }
    }
    public Node removeNthFromEnd(Node head,int n){
        if(head.next==null){
            return null;
        }
        //calculating the size of the array
        int size=0;
        Node curr=head;
        while(curr!=null){
            curr=curr.next;
            size++;
        }
        //if the nth node == last element then we need to return head.next
        if(n==size){
            return head.next;
        }
        //to find the previous node
        int indexToSearch=size-n;
        Node prev=head;
        int i=0;
        while(i<indexToSearch){
            prev=prev.next;
            i++;
        }
        prev.next=prev.next.next; //we are deleting the size-n+1 the node and assigning the next of prev to next of the size-n+1
        return head;
    }
}
