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
        int []heights={2,1,5,6,2,3,1};
        Console.WriteLine("Max Height is :"+largestRectangleArea(heights));
    }
}
