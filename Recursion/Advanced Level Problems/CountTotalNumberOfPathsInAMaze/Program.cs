class Progarm{
    public static int countPaths(int i,int j,int n, int m){

        if(i==n || j==m){
            return 0;
        }
        if(i==n-1 && j==m-1){
            return 1;
        }
        //move downwards //row value will increase by 1
        int downpaths=countPaths(i+1,j,n,m);
        //move right // column value will increase by 1
        int rightpaths=countPaths(i,j+1,n,m);

        return downpaths+rightpaths;
    }
    public static void Main(String[] args){
        int n=3, m=3;
        Console.WriteLine(countPaths(0,0,n,m));
    }
}