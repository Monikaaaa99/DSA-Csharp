class Progarm{
    //returns total number of ways of placing the tiles 
    public static int placeTiles(int n,int m){

        if(n==m){ //when m=n there is only 2 ways of placing
            return 2;
        }
        if(n<m){ //when n<m there is only one way of placment ie vertically
            return 1;
        }

        //verically placing
        int verticalPlacements=placeTiles(n-m,m);
        //horizontal placing
        int horizontalPlacements=placeTiles(n-1,m);
        //returning total placements
        return verticalPlacements+horizontalPlacements;
    }
    public static void Main(String[] args){
        int n=4,m=2;
        Console.WriteLine(placeTiles(n,m));
      
    }
}