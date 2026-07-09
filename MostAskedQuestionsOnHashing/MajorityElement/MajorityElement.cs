// using System.Numerics;
// using System.Runtime.InteropServices.Marshalling;

// public class Hashing{
//     public static void majorityElement(int []nums){
//         Dictionary<int,int> map =new Dictionary<int,int>();
//         int n=nums.Length;
//         //travesing through the array
//         for(int i=0;i<n;i++){ 
//             //checking if exists and update
//             if(map.ContainsKey(nums[i])){
//                 map[nums[i]]=map[nums[i]]+1;
//             }
//             else{
//                 map.Add(nums[i],1);
//             }
//             if(map[nums[i]]>n/3){
//                var ans=nums[i];
//                Console.Write(ans);
//             }

//         }
//     }
// }