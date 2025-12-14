using System;

class QuickSortDemo
{
    static void QuickSort(int[] array, int low, int high)
    {
        if (low < high)
        {
            int pivot = Partition(array, low, high);
            QuickSort(array, low, pivot - 1);
            QuickSort(array, pivot + 1, high);
        }
    }

    static int Partition(int[] array, int low, int high)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j] < pivot)
            {
                i++;
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        int temp2 = array[i + 1];
        array[i + 1] = array[high];
        array[high] = temp2;

        return i + 1;
    }

    static void Main()
    {
        int[] numbers = { 10, 7, 8, 9, 1, 5 };
        QuickSort(numbers, 0, numbers.Length - 1);

        Console.WriteLine("Quick Sort:");
        foreach (int n in numbers)
            Console.Write(n + " ");
    }
}
