using System;
using System.Collections.Generic;
using System.Text;

namespace RealInterface
{
    internal interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }
    internal interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }
    internal interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }
    internal class Array : ICalc, IOutput2, ICalc2
    {
        private int[] _arr;
        private int _elements;
        private int _capacity;
        public Array(int capacity)
        {
            _capacity = capacity;
            _arr = new int[capacity];
            _elements = 0;
        }
        public Array(int[] arr)
        {
            _arr = arr;
            _elements = arr.Length;
        }
        public void Add(int value)
        {
            if(!(_elements < _capacity))
            {
                throw new Exception("Array is full");
            }
            _arr[_elements] = value;
            _elements++;
        }
        public void Delete(int index)
        {
            for(int i = index; i < _elements - 1; i++)
            {
                _arr[i] = _arr[i + 1];
            }
            _elements--;
        }
        public void Print()
        {
            for(int i = 0; i < _elements; i++)
            {
                Console.Write($"{_arr[i]} ");
            }
        }
        public int Less(int valueToCompare)
        {
            int ans = 0;
            for(int i = 0; i < _elements; i++)
            {
                if (_arr[i] < valueToCompare)
                {
                    ans++;
                }
            }
            return ans;
        }
        public int Greater(int valueToCompare)
        {
            int ans = 0;
            for(int i = 0; i < _elements; i++)
            {
                if (_arr[i] > valueToCompare)
                {
                    ans++;
                }
            }
            return ans;
        }
        public void ShowEven()
        {
            for(int i = 0; i < _elements; i++)
            {
                if( _arr[i] % 2 == 0)
                {
                    Console.Write($"{_arr[i]} ");
                }
            }
            Console.WriteLine();
        }
        public void ShowOdd()
        {
            for(int i = 0; i < _elements; i++)
            {
                if( _arr[i] % 2 != 0)
                {
                    Console.Write($"{_arr[i]} ");
                }
            }
            Console.WriteLine();
        }

        public int CountDistinct()
        {
            int ans = 0;
            for(int i = 0; i< _elements; i++)
            {
                bool IsUnique = true;
                for (int j = 0; j < _elements; j++)
                {
                    if( _arr[i] == _arr[j] && i != j)
                    {
                        IsUnique = false;
                    }
                }
                if( IsUnique)
                {
                    ans++;
                }
            }
            return ans;
        }
        public int EqualToValue(int valueToCompare)
        {
            int ans = 0;
            for (int i = 0; i < _elements; i++)
            {
                if (_arr[i] == valueToCompare)
                {
                    ans++;
                }
            }
            return ans;
        }

    }
}
