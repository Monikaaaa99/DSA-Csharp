class Program{
    public static void moveAllX(string str,int index,int count,char element,string newString){
        if(index==str.Length){
            for(int i=0;i<count;i++){
            newString+=element;
        }
            Console.WriteLine(newString.ToString());
            return;
        }
        
        char currChar=str[index];
        if(currChar==element){
            count++;
            moveAllX(str,index+1,count,element,newString);
        }else{
            newString+=currChar;
            moveAllX(str,index+1,count,element,newString);
        }
        
    }
    public static void Main(string[] args){
        string str = "axbcxxd";
        moveAllX(str, 0, 0, 'x',"");

    }
}