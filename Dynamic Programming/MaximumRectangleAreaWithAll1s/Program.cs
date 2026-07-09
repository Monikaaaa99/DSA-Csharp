class Program{

    public static int largestRectangleArea(int []heights){
        Stack<int> stack = new Stack<int> ();
        int maxArea=0;
        int n=heights.Length;
        for(int i=0; i<n;i++){
            //if it is the last index then everything in stack has to be computed so i==n condition
            while(stack.Count > 0 &&(i==n ||heights[stack.Peek()]>=heights[i]) ){
                //the greater element is removed if the height[i] is less than the stack peek
                int height=heights[stack.Peek()]; 
                stack.Pop();
                int width;
                if(stack.Count==0){
                    width=i;
                }else{
                    width=i-stack.Peek()-1;
                }
                maxArea=Math.Max(maxArea,width*height);
            }
            //if heights[i] is not greater than the stack peek value then we are simply pushing it
            stack.Push(i);
        }
        return maxArea;
    }
    public static void Main(string[] args){
      int m=2;
      int n=2;
      int [,]matrix=new int[m,n];
      int max=0;
      int []height = new int [m];
      for(int i=0;i<n;i++){
        for(int j=0;j<m;j++){
            if(matrix[i,j]==1){
                height[j]++;
            }else{
                 height[j]=0;
            }
            int area=largestRectangleArea(height);
            max=Math.Max(area,max);
            Console.WriteLine(max);
        }
      }
    }
}
