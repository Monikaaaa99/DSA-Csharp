class Program{
    public static void Main(string[] args){
        int m=2;
        int n=2;
        int [,]arr=new int[,]{{1, 0}, {0, 1}};
        int [,]dp=new int[m,n];
        //initialising with 0
        for(int i=0;i<n;i++){
            for(int j=0;j<m;j++){
                dp[i,j]=0;
            }
        }
        //copying first row as it is bcz it won't change
        for(int r=0;r<m;r++){
            dp[0,r]=arr[0,r];
        }
        //copying first column as it is bcz it won't change
        for(int c=0;c<n;c++){
            dp[c,0]=arr[c,0];
        }
        for(int row=1;row<n-1;row++){
            for(int col=1;col<m-1;col++){
                if(arr[row,col]==0){
                    dp[row,col]=0;
                }else{
                    //1+min of all the previous cells
                    dp[row,col]=1+ Math.Min(Math.Min(dp[row-1,col],dp[row,col-1]),dp[row-1,col-1]);
                }

            }
        }
        //taking the sum of all the value in all the cells 
        int sum=0;
        for(int rs=0;rs<n-1;rs++){
            for(int cs=0;cs<m-1;cs++){
                sum+=dp[rs,cs];
            }
        }
        Console.WriteLine("Number of submatrices with all 1's:"+" "+sum);

    }
}