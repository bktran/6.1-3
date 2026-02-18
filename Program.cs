namespace _6._1_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 0, 1, 0, 3, 12 };
            int[] nums2 = { 3, 0, 0, 2, 0, 23 };
            int[] nums3 = { 0 };

            ShiftZeros(nums);
            DisplayArray(nums);

            ShiftZerosEfficient(nums2);
            DisplayArray(nums2);
        }

        //O(n^2) inefficient
        public static void ShiftZeros(int[] array)
        {
            if (array.Length <= 1) return;
            for (int i = 0 ; i < array.Length; i++)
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

        //O(n)
        public static void ShiftZerosEfficient(int[] array)
        {
            if (array.Length <= 1) return;
            int i = 0;
            int j = 0;

            while (j < array.Length)
            {
                if (array[j] != 0 )
                {
                    int temp = array[i];
                    array[i] = array[j];
                    array[j] = temp;
                    i++;
                }
                j++;
                
            }
        }

        public static void DisplayArray(int[] array)
        {
            foreach (int i in array)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }
}
