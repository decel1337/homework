using System;

namespace IntegerArrayLibrary
{
    public class IntegerArray
    {
        private int[] arr;
        private int length;

        public IntegerArray(int size)
        {
            arr = new int[size];
            length = size;
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= length)
                {
                    Console.WriteLine($"Помилка: індекс {index} виходить за межі масиву (0-{length - 1}).");
                    return 0;
                }
                return arr[index];
            }
            set
            {
                if (index < 0 || index >= length)
                {
                    Console.WriteLine($"Помилка: індекс {index} виходить за межі масиву (0-{length - 1}).");
                }
                else
                {
                    arr[index] = value;
                }
            }
        }

        public int Length
        {
            get { return length; }
        }
    }
}