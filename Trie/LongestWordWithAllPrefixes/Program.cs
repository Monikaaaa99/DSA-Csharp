using System.Text;

class Program{
    public class Node{
        public Node[] children;
        public Boolean eow;
        public Node() {
            children=new Node[26];//a-z
            for(int i=0; i<26;i++) { // initializing the array with null values
                children[i]=null;
            }
            eow=false;
        }
    }
    static Node root=new Node(); // initialising root which is null 
    public static void insert(String word) { //passes word
       //current stores node
        Node current=root;
        //looping through each word 
        for(int i=0;i<word.Length;i++){
            //getting index of that particular letter in the children array
           int index =word[i]-'a';
           //if the index is null which means the letter doesnot so then we need to create new node, if exits do nothing
           if(current.children[index]==null){
            current.children[index]=new Node();
           }
           //if the word length has ended then change eow to true
           if(i==word.Length-1){
            current.children[index].eow=true;
           }
           //now root will the the newly added letter at the particular index
          current=current.children[index];
        }
    } 
    public static string ans="";
    public static void LongestWord(Node root,StringBuilder temp){
        if(root==null){
            return;
        }
        //traversing through the childrens ie 26
        for(int i=0; i<26; i++){
            //if the children[i] is not and eow is true the we can say that particular sequence is part of the bigger sequence
            if(root.children[i]!=null && root.children[i].eow==true){
                //temp is appended with the value
                temp.Append((char)(i+'a'));
            //temp is compared with ans
            if(temp.Length>ans.Length){
                ans=temp.ToString(); 
            }
            //recursively call the method for next child
            LongestWord(root.children[i],temp);
            //while backtracking the temp variable is cleared
            temp.Remove(temp.Length-1,1);
          }
        }
    }
    public static void Main(string[] args){
       string []words={"a","banana","app","appl","ap","apply"};
       for(int i=0; i<words.Length;i++){
        insert(words[i]);
        Console.WriteLine("Inserted"+":"+ words[i]);
       }
       LongestWord(root,new StringBuilder(""));
       Console.WriteLine(ans);
   }
}