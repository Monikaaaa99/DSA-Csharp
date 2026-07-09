public class Progarm{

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

    public static Boolean search(string key){ //o(L);L=Length
        Node current=root;
        //looping through key
        for(int i=0;i<key.Length;i++){
            //getting index of the that particular letter
            int index=key[i]-'a';
            //assigning the node variable to the children present at that index
            Node node=current.children[index];
            //if the index is stored value is null then the word is not there return false
            if(node==null){
                return false;
            }
            //if the word has reached the end but the end word doesn't have eow as true then return false
            if(i==key.Length-1 && node.eow==false){
                return false;
            }
            //if the letter is present and has not reached eow then the root changes to the next children at the index
            current=current.children[index];
        }
        return true;
    }
//                                                  WORD BREAK PROBLEM
//Given a input of string and a dictionary of words,find out if the input string can be broken into space-separated sequence of dictionary words
//Approach: The given input string key is broken into small peices and checked if the is present in the trie
    public static Boolean WordBreak(string key){
        //after the first part is executed , key will be the 2nd part of the word, a that value decreases and becomes null then the loop stops
        if(key.Length==0){
            return true;
        }
        //the key string is traversed and divided as firstpart and 2ndpart 
        for(int i=1;i<=key.Length;i++){
            string FirstPart=key.Substring(0,i);
            string SecondPart=key.Substring(i);
            //the first part is searched in the trie and for the 2nd part it calls the wordbreak recursively
            if(search(FirstPart) && WordBreak(SecondPart)){ // if the the first part is present in the trie and the wordbreak of the second part string returns true then it returns true
                return true;
            }
        }
        return false;
    }

    //                                       STARTS WITH PROBLEM
    //Given a string prefix we need to check if the prefix is present in the trie
    //It is similar to search operation but eow condition is not checked here
    public static Boolean StartsWith(string prefix){
        Node current=root;
        for(int i=0; i<prefix.Length;i++){
            int index=prefix[i]-'a';
            if(current.children[index]==null){
                return false;
            }
            current= current.children[index];
        }
        return true;
    }
    
    //                               COUNT OF UNIQUE SUBSTRINGS
    //Given a sunstring of length n of lowercase alphabet charaters,we need to count total number of distinct substring of the string
    public static int countNode(Node root){
        if (root==null){
            return 0;
        }
        int count=0;
        for(int i=0;i<26;i++){
            if(root.children[i]!=null){
                count+=countNode(root.children[i]);
            }
        }
        return count+1;
    }
    public static void Main(String[] args){
        // string []words={"the","a","there","their","any"};
        // //looping through the string of arrays and passing each word to the method
        // for(int i=0;i<words.Length;i++){
        //     insert(words[i]);
        // }
        // This is for search operation
        // Console.WriteLine(search(key:"their")); //true
        // Console.WriteLine(search(key:"thor")); //false
        // Console.WriteLine(search(key:"an")); //false

        //This is for WordBreakProblem
        // string []words={"i","like","sam","samsung","mobile"};
        
        // for(int i=0;i<words.Length;i++){
        //     insert(words[i]);
        //     Console.WriteLine("Inserted"+ words[i]);
        // }

        //This if for StartsWithProblem
        // string key="ilikesamsung";
        // string prefix="sam";
        // Console.WriteLine(search(key:"mobile")); //true
        // Console.WriteLine(WordBreak(key));
        // Console.WriteLine(StartsWith(prefix));

        //This is for count of substring
        string str="apple";
        for (int i=0;i<str.Length;i++){
            string suffix=str.Substring(i);
            Console.WriteLine(suffix);
            insert(suffix);
        }
        Console.WriteLine(countNode(root));
    }
}