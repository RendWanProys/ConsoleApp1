
class sort
{
    static void Sort(int[] R)
    {
        int l = R.Length;

        for (int i = 1; i < l; i++)
        {
            int key = R[i]; 
            int j = i - 1;

            while (j >= 0 && R[j] < key)
            {
                R[j + 1] = R[j];
                j = j - 1;
            }
            R[j + 1] = key;
        }
    }

    static void Main()
    {
        int[] array = { 5, 2, 4, 6, 1, 3 };

        Console.WriteLine("Исходный массив: " + string.Join(", ", array));

        Sort(array);

        Console.WriteLine("Отсортированный массив (по невозрастанию): " + string.Join(", ", array));
    }
}