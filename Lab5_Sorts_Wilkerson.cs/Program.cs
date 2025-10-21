using System;
using System.Diagnostics;

namespace Lab5_Sorts_Wilkerson
{
    internal class Program
    {
        /// <summary>
        /// Simple sort implementation using Bubble Sort algorithm.
        /// Repeatedly steps through the array, compares adjacent elements and swaps them if they are in the wrong order.
        /// The pass through the array is repeated until the array is sorted.
        /// Complexity: Best O(n) when array is already sorted, Average O(n²), Worst O(n²)
        /// Space: O(1) - sorts in place
        /// </summary>
        /// <param name="arr">The integer array to be sorted in ascending order</param>
        static void BubbleSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Swap elements
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }

                // If no swapping occurred, array is already sorted
                if (!swapped)
                    break;
            }
        }

        /// <summary>
        /// Efficient sort implementation using Quick Sort algorithm.
        /// Divides array into smaller sub-arrays using a pivot element, then recursively sorts the sub-arrays.
        /// Complexity: Best O(n log n), Average O(n log n), Worst O(n²) when poor pivot choice leads to unbalanced partitions
        /// Space: O(log n) average for recursion stack, O(n) worst case
        /// </summary>
        /// <param name="arr">The integer array to be sorted in ascending order</param>
        static void QuickSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;

            QuickSort(arr, 0, arr.Length - 1);
        }

        /// <summary>
        /// Helper method for QuickSort that recursively sorts subarrays
        /// </summary>
        /// <param name="arr">The array to sort</param>
        /// <param name="low">Starting index of subarray</param>
        /// <param name="high">Ending index of subarray</param>
        private static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                // Partition the array and get the pivot index
                int pivotIndex = Partition(arr, low, high);

                // Recursively sort elements before and after partition
                QuickSort(arr, low, pivotIndex - 1);
                QuickSort(arr, pivotIndex + 1, high);
            }
        }

        /// <summary>
        /// Partitions the array using the last element as pivot
        /// </summary>
        /// <param name="arr">Array to partition</param>
        /// <param name="low">Starting index</param>
        /// <param name="high">Ending index</param>
        /// <returns>Index of the pivot element after partitioning</returns>
        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }

            Swap(arr, i + 1, high);
            return i + 1;
        }

        /// <summary>
        /// Swaps two elements in an array
        /// </summary>
        /// <param name="arr">The array containing elements to swap</param>
        /// <param name="i">Index of first element</param>
        /// <param name="j">Index of second element</param>
        private static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        /// <summary>
        /// Creates a copy of an array
        /// </summary>
        /// <param name="arr">Array to copy</param>
        /// <returns>New array with same elements</returns>
        private static int[] CopyArray(int[] arr)
        {
            int[] copy = new int[arr.Length];
            Array.Copy(arr, copy, arr.Length);
            return copy;
        }

        /// <summary>
        /// Prints an array to console
        /// </summary>
        /// <param name="arr">Array to print</param>
        /// <param name="label">Label for the array</param>
        private static void PrintArray(int[] arr, string label)
        {
            Console.Write($"{label}: [");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i]);
                if (i < arr.Length - 1)
                    Console.Write(", ");
            }
            Console.WriteLine("]");
        }

        /// <summary>
        /// Checks if an array is sorted in ascending order
        /// </summary>
        /// <param name="arr">Array to check</param>
        /// <returns>True if array is sorted, false otherwise</returns>
        private static bool IsSorted(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Main test harness for sorting algorithms
        /// Tests both BubbleSort and QuickSort on arrays of different sizes
        /// Measures and compares performance using Stopwatch
        /// </summary>
        static void Main(string[] args)
        {
            Console.WriteLine("🧪 Sorting Algorithms Performance Test - Wilkerson");
            Console.WriteLine("==================================================\n");

            // Test array sizes
            int[] sizes = { 10, 100, 1000 };
            Random random = new Random();

            // Header for results table
            Console.WriteLine("Performance Results (in milliseconds)");
            Console.WriteLine("=====================================");
            Console.WriteLine("Size\t\tBubbleSort\tQuickSort");
            Console.WriteLine("----\t\t----------\t---------");

            foreach (int size in sizes)
            {
                // Create test array with random values
                int[] originalArray = new int[size];
                for (int i = 0; i < size; i++)
                {
                    originalArray[i] = random.Next(1, 10000);
                }

                // Test BubbleSort
                int[] bubbleArray = CopyArray(originalArray);
                Stopwatch bubbleWatch = Stopwatch.StartNew();
                BubbleSort(bubbleArray);
                bubbleWatch.Stop();

                // Test QuickSort
                int[] quickArray = CopyArray(originalArray);
                Stopwatch quickWatch = Stopwatch.StartNew();
                QuickSort(quickArray);
                quickWatch.Stop();

                // Verify sorts worked correctly
                bool bubbleCorrect = IsSorted(bubbleArray);
                bool quickCorrect = IsSorted(quickArray);

                if (!bubbleCorrect || !quickCorrect)
                {
                    Console.WriteLine($"ERROR: Sorting failed for size {size}!");
                    continue;
                }

                // Print results for this size
                Console.WriteLine($"{size}\t\t{bubbleWatch.Elapsed.TotalMilliseconds:F4}\t\t{quickWatch.Elapsed.TotalMilliseconds:F4}");

                // For small array (size 10), show before and after
                if (size == 10)
                {
                    Console.WriteLine("\n--- Small Array (Size 10) Demonstration ---");
                    PrintArray(originalArray, "Original  ");
                    PrintArray(bubbleArray, "BubbleSort");
                    PrintArray(quickArray, "QuickSort ");
                    Console.WriteLine();
                }
            }

            // Additional analysis
            Console.WriteLine("\n📊 Algorithm Complexity Analysis");
            Console.WriteLine("================================");
            Console.WriteLine("BubbleSort:");
            Console.WriteLine("  - Best Case: O(n) - when array is already sorted");
            Console.WriteLine("  - Average Case: O(n²)");
            Console.WriteLine("  - Worst Case: O(n²) - when array is reverse sorted");
            Console.WriteLine("  - Space: O(1) - in-place sorting");

            Console.WriteLine("\nQuickSort:");
            Console.WriteLine("  - Best Case: O(n log n) - balanced partitions");
            Console.WriteLine("  - Average Case: O(n log n)");
            Console.WriteLine("  - Worst Case: O(n²) - poor pivot selection");
            Console.WriteLine("  - Space: O(log n) average - recursion stack");

            Console.WriteLine("\n✅ All tests completed successfully!");
        }
    }
}