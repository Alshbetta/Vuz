using System;

namespace ConsoleApp127
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[20];
            int[] sortarray = new int[20];
            Arrayforming(array);
            SortArray(array,ref sortarray);
        }

        private static void SortArray(int[] nums, ref int[] sortnums)
        {
            
            foreach(int num in nums) {

                if (nums[num] % 2 != 0)
                {
                    sortnums[num];
                }
                       
                
            }
            throw new NotImplementedException();
        }

        private static int[] Arrayforming(int[] randNums)
    {

        Random rand = new Random();
        for (int x = 0; x < randNums.Length; x++)
        {
            randNums[x] = rand.Next(20);
        }
        return randNums;
        throw new NotImplementedException();
    }
}
}