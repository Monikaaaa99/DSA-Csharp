using System.Runtime.InteropServices.Marshalling;

namespace Hashing;
class Program{

    public static int majorityElement(int []nums){
        int ans=-1;
        Dictionary<int,int> map =new Dictionary<int,int>();
        int n=nums.Length;
        //travesing through the array
        for(int i=0;i<n;i++){ 
            //checking if exists and update the value by 1
            if(map.ContainsKey(nums[i])){
                map[nums[i]]=map[nums[i]]+1;
            }
            else{
                map.Add(nums[i],1);
            }
            if(map[nums[i]]>n/3){
                ans=nums[i];

            }
        }
        return ans;
    }
    public static void Main(string[] args){
        int []a={1,2,2,2,2,3,3,3,3,2,2,4,4,4,4,4,4,4,2,5};
        Console.WriteLine(majorityElement(a) + "");
    }
}
