namespace _6._1_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 0, 1, 0, 3, 12 };
            int[] nums2 = { 0 };

            ShiftZeros(nums);
            foreach (int i in nums)
            {
                Console.Write(i + " ");
            }
        }

        //O(n^2) inefficient
        public static void ShiftZeros(int[] array)
        {
            if (array.Length <= 1) return;
            for (int i = 0 ; i < array.Length - 1 ; i++)
            {
                for (int j = i+1; j <= array.Length - 1; j++)
                {
                    if (array[i] == 0 && array[j] != 0)
                    {
                        int temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                        break;
                    }
                }
            }
        }
    }
}
