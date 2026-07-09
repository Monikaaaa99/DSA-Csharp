using System.Data;

class Program{

    public static void computeLPSArray(string pattern,string text,int []lps){
        int m=pattern.Length;
        int len=0; //lenght is increamented when there is a match
        int i=1;
        lps[0]=0;
        while(i<m){
            if(pattern[i]==pattern[len]){
                lps[i]=len+1;
                len++;
                i++;

            }else{ //if there is mismatch
                if(len!=0){ //to check the overlap
                    len=lps[len-1];
                }else{ //if len is still at 0
                  lps[i]=0;
                  i++;
                }
                
            }
        }

    }

    public static void KMPSearch(string pattern,string text){
        int n=text.Length;
        int m=pattern.Length;
        int []lps=new int[m];
        int i=0, j=0;
        //looping through the entire text 
        while(i<n){
            //if the charecter matches then increment both
            if(text[i]==pattern[j]){
                i++;
                j++;
            }else{ //when miss matches accours then we need to check for the lps table for j-1,i remains same
                if(j!=0){
                    j=lps[j-1];
                }else{ //if missmatch occur at 0th index only then we need to increment bcz we cant check for -1
                    i++ ;
                }
            }
            if(j==m){ //when j reaches the end of the word then we need to print the occurance, the ending index is i but starting will be i-j
                Console.WriteLine(i-j);
                //to find other occurances reseting j to lps[j-1]
                j=lps[j-1];

            }

        }

    }
    public static void Main(string[] args){
        string pattern="abcaby";
        string text="abxabcabcaby";
        KMPSearch(pattern,text);


    }
}