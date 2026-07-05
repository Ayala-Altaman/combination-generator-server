using System;
using System.Collections.Generic;
using System.Linq;

namespace CombinationGenerator.Services
{
    public class PermutationEngine
    {
        
        public long CalculateTotalPermutations(int n)
        {
            if (n < 1 || n > 20)
                throw new ArgumentOutOfRangeException(nameof(n), "הערך חייב להיות בין 1 ל-20.");

            long result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public bool GetNextPermutation(int[] array)
        {
            if (array == null || array.Length <= 1) return false;

            int i = array.Length - 2;
            while (i >= 0 && array[i] >= array[i + 1])
            {
                i--;
            }
            if (i < 0) return false;

            int j = array.Length - 1;
            while (array[j] <= array[i])
            {
                j--;
            }
            Swap(array, i, j);

            Reverse(array, i + 1, array.Length - 1);

            return true;
        }

        public int[] GetPermutationAtIndex(int n, long index)
        {
            var numbers = Enumerable.Range(1, n).ToList();
            var permutation = new int[n];

            for (int i = 0; i < n; i++)
            {
                long factorial = GetFactorial(n - 1 - i);
                int digitIndex = (int)(index / factorial);
                index %= factorial;

                permutation[i] = numbers[digitIndex];
                numbers.RemoveAt(digitIndex); 
            }

            return permutation;
        }

        private void Swap(int[] array, int i, int j)
        {
            int temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }

        private void Reverse(int[] array, int start, int end)
        {
            while (start < end)
            {
                Swap(array, start, end);
                start++;
                end--;
            }
        }

        private long GetFactorial(int num)
        {
            long result = 1;
            for (int i = 1; i <= num; i++) result *= i;
            return result;
        }
    }
}