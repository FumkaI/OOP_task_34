using System;

// Узагальнений клас для роботи з одновимірним масивом
public class ArrayWorker<T>
{
    private T[] array;
    // Конструктор, що приймає масив елементів типу T
    public ArrayWorker(T[] inputArray)
    {
        if (inputArray == null)
            throw new ArgumentNullException(nameof(inputArray), "Масив не може бути null");

        // Створюємо копію масиву для безпеки
        array = new T[inputArray.Length];
        Array.Copy(inputArray, array, inputArray.Length);
    }

    // Знаходить індекс першого входження елемента в масиві
    public int FindIndex(T item)
    {
        for (int i = 0; i < array.Length; i++)
        {
            // Використовуємо Equals для порівняння, щоб правильно працювати з різними типами
            if (array[i] != null && array[i].Equals(item) ||
                array[i] == null && item == null)
            {
                return i;
            }
        }
        return -1; // Елемент не знайдено
    }

    // Обертає порядок елементів у масиві
    public void Reverse()
    {
        int left = 0;
        int right = array.Length - 1;

        while (left < right)
        {
            // Міняємо місцями елементи
            T temp = array[left];
            array[left] = array[right];
            array[right] = temp;

            left++;
            right--;
        }
    }

    // Властивість для отримання копії масиву (для безпеки інкапсуляції)
    public T[] GetArray()
    {
        T[] result = new T[array.Length];
        Array.Copy(array, result, array.Length);
        return result;
    }

    // Повертає рядкове представлення масиву
    public override string ToString()
    {
        return $"[{string.Join(", ", array)}]";
    }

    // Властивість для отримання довжини масиву
    public int Length => array.Length;
}

// Демо-програма для демонстрації використання класу ArrayWorker
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Демонстрація роботи узагальненого класу ArrayWorker<T> ===\n");

        // Демонстрація роботи з масивом цілих чисел
        Console.WriteLine("1. Робота з масивом типу int:");
        int[] intArray = { 10, 25, 5, 30, 15, 25, 40 };
        ArrayWorker<int> intWorker = new ArrayWorker<int>(intArray);

        Console.WriteLine($"Початковий масив: {intWorker}");

        // Пошук елементів
        int searchValue = 25;
        int foundIndex = intWorker.FindIndex(searchValue);
        Console.WriteLine($"Індекс першого входження числа {searchValue}: {foundIndex}");

        int notFoundValue = 99;
        int notFoundIndex = intWorker.FindIndex(notFoundValue);
        Console.WriteLine($"Індекс числа {notFoundValue}: {notFoundIndex} (не знайдено)");

        // Обертання масиву
        intWorker.Reverse();
        Console.WriteLine($"Масив після обертання: {intWorker}");
        Console.WriteLine();

        // Демонстрація роботи з масивом рядків
        Console.WriteLine("2. Робота з масивом типу string:");
        string[] stringArray = { "Apple", "Banana", "Cherry", "Date", "Apple" };
        ArrayWorker<string> stringWorker = new ArrayWorker<string>(stringArray);

        Console.WriteLine($"Початковий масив: {stringWorker}");

        // Пошук рядків
        string searchString = "Apple";
        int stringIndex = stringWorker.FindIndex(searchString);
        Console.WriteLine($"Індекс першого входження '{searchString}': {stringIndex}");

        string notFoundString = "Orange";
        int notFoundStringIndex = stringWorker.FindIndex(notFoundString);
        Console.WriteLine($"Індекс '{notFoundString}': {notFoundStringIndex} (не знайдено)");

        // Обертання масиву рядків
        stringWorker.Reverse();
        Console.WriteLine($"Масив після обертання: {stringWorker}");
        Console.WriteLine();

        // Демонстрація роботи з масивом double
        Console.WriteLine("3. Робота з масивом типу double:");
        double[] doubleArray = { 1.5, 2.7, 3.14, 0.5, 2.7 };
        ArrayWorker<double> doubleWorker = new ArrayWorker<double>(doubleArray);

        Console.WriteLine($"Початковий масив: {doubleWorker}");

        double searchDouble = 2.7;
        int doubleIndex = doubleWorker.FindIndex(searchDouble);
        Console.WriteLine($"Індекс першого входження {searchDouble}: {doubleIndex}");

        doubleWorker.Reverse();
        Console.WriteLine($"Масив після обертання: {doubleWorker}");
        Console.WriteLine();

        // Демонстрація додаткових можливостей
        Console.WriteLine("4. Додаткова інформація:");
        Console.WriteLine($"Довжина масиву int: {intWorker.Length}");
        Console.WriteLine($"Довжина масиву string: {stringWorker.Length}");
        Console.WriteLine($"Довжина масиву double: {doubleWorker.Length}");

        Console.ReadKey();
    }
}