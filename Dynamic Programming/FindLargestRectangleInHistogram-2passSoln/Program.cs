using System.Net;

class Program{

    public static int largestRectangleInHistogram(int []heights){
        int n=heights.Length;
        Stack<int> stack=new Stack<int>();
        int []leftSmall=new int[n];
        int []rightSmall=new int[n];
        //finding left smallest
        for(int i=0;i<n;i++){
            //if there are elements in the stack which are greater than the current histogram height, then we need to remove it (bcz stack should be in increasing fashion)
            while(stack.Count > 0 && heights[stack.Peek()] >=heights[i]){
                stack.Pop();
           }
           //if stack is empty then the left border will be 0 only
           if(stack.Count == 0){
            leftSmall[i]=0;
           }else{ //then the leftsmallest will be the peekelement+1
            leftSmall[i]=stack.Peek()+1;
            stack.Push(i); //then pushing the current element ie current  height index
           }
        }
        //clear the stack to be reused
        while(stack.Count > 0){stack.Pop();}
        //calculation right smallest
        for(int j=n-1;j>=0;j--){
            //if there are elements in the stack which are greater than the current histogram height, then we need to remove it (bcz stack should be in increasing fashion)
            while(stack.Count > 0 && heights[stack.Peek()] >=heights[j]){
                stack.Pop();
            }
            //if stack is empty then the right border will be the last i.e, n-1
            if(stack.Count == 0){
                rightSmall[j]=n-1;
            }else{ //then the rightsmallest will be the peekelement-1
                rightSmall[j]=stack.Peek()-1;
                stack.Push(j); //then pushing the current element ie current  height index
            }
        }
        int maxArea=0;
        for(int k=0;k<n;k++){
            maxArea=Math.Max(maxArea,heights[k]*(rightSmall[k]-leftSmall[k]+1));
        }
        return maxArea;
    }
    public static void Main(string[] args){
        int []heights={2,1,5,6,2,3,1};
        Console.WriteLine(largestRectangleInHistogram(heights));

    }
}