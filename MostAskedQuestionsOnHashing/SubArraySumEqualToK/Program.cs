using System.Globalization;

class Progarm{
    public static void Main(String[] args){
        int []arr = {10,2,-2,-20,10};
        int k=-10;
        Dictionary<int, int> map = new Dictionary<int, int>(); ///stores sum and freq
        map.Add(0, 1); //empty subarray
        int ans=0;
        int sum=0;
        for(int j=0;j<arr.Length;j++){ // finding the sum upto that point in array//prefix of array 
            sum=sum+arr[j];
            //if sum-k exists in the sum what we have got,that means the subarray with sum k exists within that j point
            if(map.ContainsKey(sum-k)){ //if sum-k exists in the map then answer is added by  the frequency of that key
               ans+=map[sum-k];
            }
            if(map.ContainsKey(sum)){ //if sum exists in key then freq is incremented
                map[sum]++;
            }
            else{                    //else add the key with v freq 1
                map.Add(sum,value:1);
            }
        }
        Console.Write("Number of subarrays:"+ans);

    }
}
