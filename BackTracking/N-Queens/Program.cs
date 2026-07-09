using System.Net;

class Progarm{

    public static Boolean isSafe(int row,int col,char [,] board) {
        int n=board.GetLength(0);
        //horizontal check
        for(int j=0;j<n;j++){ //checking for each column of the row
            if(board[row,j]=='Q'){
                return false;
            }
        }
        //vertical check --right left
        for(int i=0;i<n;i++){
            if(board[i,col]=='Q'){
                return false;
            }
        }
        //upperleft check --up and down
         int r=row;
         for(int c=col;c>=0 && r>=0;c--,r--) {
            if(board[r,c]=='Q'){
                return false;
            }
        }
         //upper right
         r=row;
         for(int c=col;c<n && r>=0;c++,r--){
            if(board[r,c]=='Q'){
                return false;
            }
        }
        //lower left
        r=row;
        for(int c=col;c>=0 && r<n;c--,r++){
            if(board[r,c]=='Q'){
                return false;
            }
        }
        //lower right
        r=row;
        for(int c=col;c<n && r<n;c++,r++){
            if(board[r,c]=='Q'){
                return false;
            }
        }
        return true;

    }
    public static void saveBoard(char[,] board,List<List<string>> allBoards){
        //getting all the rows of the board ---op is represented in form rows
        string row="";
        List<string> newBoard =new List<string>();
        for(int i=0;i<board.Length;i++){
            row="";
            for(int j=0;j<board.Length;j++){
               if(board[i,j]=='Q'){
                row+='Q';
               }else{
                row+='.';
               }
            }
            //adding each row to the new board
            newBoard.Add(row);
        }
        //adding all the rows to allBoards
        allBoards.Add(newBoard);
        Console.WriteLine(allBoards);
        
    }

    public static void helper(char[,] board,List<List<string>> allBoards,int col){
        int n = board.GetLength(0);
        if (col == board.Length)
        {
            saveBoard(board,allBoards);
            return;
        }
        for(int row=0;row<n;row++){//going to each row in the input col
        if(isSafe(row,col,board)){
            board[row,col] = 'Q';
            helper(board,allBoards,col+1);
            //if the found soln is wrong then we need to clear it while backtraking
            board[row,col] = '.';
        }

        }

    }
    
    public static List<List<string>> NQueen(int n){
        List<List<string>> allBoards = new List<List<string>>();
        char [,] board= new char[n,n];
        helper(board,allBoards,0);
        return allBoards;
    }

    public static void Main(string[] args){
      int n=4;
      List<List<string>> allBoards = NQueen(n);

        // Print all the boards
        foreach (var board in allBoards)
        {
            foreach (var row in board)
            {
                Console.WriteLine(row);
            }
            Console.WriteLine(); // Print a blank line between boards
        }
   
    }
}