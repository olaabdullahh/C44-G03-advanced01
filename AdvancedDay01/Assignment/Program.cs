using System.Collections;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1

            //Rang<int> rang = new Rang<int>(5, 10);

            //bool isrange = rang.IsInRange(6);
            //Console.WriteLine(isrange); // true


            //Console.WriteLine(rang.Length());


            ////isrange = rang.IsInRange(15);
            ////Console.WriteLine(isrange); // false




            //Rang<char> charactar = new Rang<char>('a', 'c');


            ////isrange = charactar.IsInRange('b');
            //Console.WriteLine(isrange); // true

            ////isrange = charactar.IsInRange('k');
            ////Console.WriteLine(isrange); // false
            #endregion



            #region Q2
            /* You are given an ArrayList containing a sequence of elements. try to reverse the order of
             * elements in the ArrayList in-place(in the same arrayList) without using the built-in Reverse.
             * Implement a function that takes the ArrayList as input and modifies it to have the reversed order of elements.
             */
            //ArrayList arrayList = new ArrayList() { 1, 2, 5, 6, 20, 30 };

            //Helper.ReverseList(arrayList);
            //for (int i = 0; i < arrayList.Count; i++)
            //{
            //    Console.WriteLine(arrayList[i]);
            //}


            #endregion



            #region Q3
            /* You are given a list of integers. Your task is to find and return a new list containing only the even numbers from the given list
             */
            // List<int> list = new List<int>() { 10,11,12,13,14,15,16,17,18,19,20};
            //List<int> evenListNumber = EvenNumber.EvenNumbers(list);

            // for (int i = 0; i < evenListNumber.Count; i++) {
            //     Console.WriteLine(evenListNumber[i]);
            // }

            #endregion



            #region Q4
            /* implement a custom list called FixedSizeList<T> with a predetermined capacity.
             * This list should not allow more elements than its capacity and should provide clear messages if one tries to exceed it or access invalid indices
             */

            //FixedSizeList<int> list = new FixedSizeList<int>(5);
            //list.Add (1);
            //list.Add (2);
            //list.Add (3);
            //list.Add (4);
            //list.Add (5);




            //for (int i = 0; i < list.FixedList.Count; i++) {
            //    Console.WriteLine(list.FixedList[i]);
            //}

            //list.Add (6); // Exption "Cannot Add Item To This List"
            #endregion


            #region Q5
            /* Given a string, find the first non-repeated character in it and return its index. If there is no such character, retur
             
             */


          //int  index=   Helper.FirstNonRepeatedChar("ookkl");
          //  Console.WriteLine(index);



            #endregion
        }
    }
}
