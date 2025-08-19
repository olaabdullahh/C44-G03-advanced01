using Demo.exmple02;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.expmle01
{
    class Helper<T> where T : IEquatable<T>, IComparable<T>
    {
        public static void BubbleSort(T[] arr) 
        {
            if (arr is null) return;
            for (int i = 0; i < arr.Length; i++) {
                for (int j = 0; j < arr.Length - 1 - i; j++) {
                    //if (arr[j] > arr[j + 1])
                    if (arr[j].CompareTo(arr[j+1]) > 0)
                    {
                        Swap(ref arr[j],ref arr[j+1]);
                    }
                }

            }
            
        }


        public static int LinearSearch(T[]? arr, T value)
        {
            if (arr?.Length > 0 && value is not null)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    //if (arr[i] == value) // invaled
                        if (value.Equals(arr[i]))
                        return i;
                }

            }
            return -1;
        }
        public static void Swap(ref T x , ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }

   

        public bool Equals(T? other)
        {
            throw new NotImplementedException();
        }

        
    }
}
