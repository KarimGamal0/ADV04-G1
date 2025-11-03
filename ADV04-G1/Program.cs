using Microsoft.VisualBasic;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace ADV04_G1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Given an array of integers, count the frequency of each element using a hash table.

            //int[] arr = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 5 };

            //Hashtable ht = new Hashtable();


            //foreach(int i in arr)
            //{
            //    if(ht.ContainsKey(i))
            //        ht[i] = (int)ht[i] + 1;
            //    else
            //        ht.Add(i, 1);
            //}

            //foreach(DictionaryEntry i in ht)
            //{
            //    Console.WriteLine($"key = {i.Key}, value = {i.Value}");
            //}
            #endregion

            #region Q2
            //You have a hashtable where its values are integers, find the key associated with the highest value.

            //Hashtable ht = new Hashtable()
            //{
            //    [1] = 1,
            //    [2] = 2,
            //    [3] = 3,
            //    [4] = 4,
            //    [5] = 5,
            //    [6] = 1,
            //    [9] = 10,
            //    [7] = 8
            //};

            //DictionaryEntry i = ht.Cast<DictionaryEntry>().FirstOrDefault();

            //foreach (DictionaryEntry entry in ht)
            //{
            //    if ((int)i.Value < (int)entry.Value)
            //        i = entry;
            //}

            //Console.WriteLine($"key = {i.Key},value = {i.Value}");



            #endregion

            #region Q3
            //Hashtable ht = new Hashtable()
            //{
            //    ["key1"] = "apple",
            //    ["key2"] = "banana",
            //    ["key3"] = "apple"
            //};

            //Console.Write("Enter your value : ");
            //string? x = Console.ReadLine();
            //string value = null;

            //foreach (DictionaryEntry entry in ht)
            //{
            //    if ((string)entry.Value == x)
            //    {
            //        value = (string)entry.Value;
            //        Console.WriteLine(entry.Key);
            //    }
            //}

            //if (string.IsNullOrEmpty(value))
            //    Console.WriteLine("Key is not found");


            #endregion

            //TODO
            #region Q4
            //Given an array of strings, group anagrams together.
            

            #endregion

            #region Q5
            //Given an array of integers, check if the array contains any duplicates.
            //int[] arr = { 1, 2, 2, 2, 3, 3, 4, 5, 6, 6 };

            //Dictionary<int, int> d = new Dictionary<int, int>();

            //foreach (int i in arr)
            //{
            //    if (d.ContainsKey(i))
            //        d[i] = d[i] + 1;
            //    else
            //        d[i] = 1;
            //}

            //foreach(KeyValuePair<int,int> i in d)
            //{
            //    if(i.Value > 1)
            //        Console.WriteLine($"key = {i.Key}, value = {i.Value}");
            //}
            #endregion

            #region Q6
            //Implement a SortedDictionary that stores student IDs(int) and their names(string).
            //Perform operations like adding, removing, and retrieving student names.

            //SortedDictionary<int,string> students = new SortedDictionary<int,string>();
            //students.Add(1, "Karim");
            //students.Add(2, "Gamal");
            //students.Add(3, "Ali");

            //students.Remove(2);

            //foreach (KeyValuePair<int, string> i in students)
            //    Console.WriteLine($"key = {i.Key}, value = {i.Value}");
            #endregion

            #region Q7
            //Create an employee directory where employee IDs (int) are keys and employee names (string) are values.
            //Use a SortedList to manage and retrieve employees in order of their IDs.

            //SortedList<int, string> emps = new SortedList<int, string>();

            //emps.Add(3, "Ali");
            //emps.Add(1, "karim");
            //emps.Add(2, "Gamal");


            //foreach (KeyValuePair<int, string> emp in emps)
            //{
            //    Console.WriteLine($"id = {emp.Key}, name = {emp.Value}");
            //}
            #endregion

            #region Q8
            //Given an array of integers from 1 to N with some numbers missing, find the missing numbers.

            //int[] arr = { 2,4,7,10 };
            //int num = 1;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] == num)
            //        continue;
            //    else
            //    {
            //        for(int j = num; j< arr[i];j++)
            //            Console.WriteLine(j);

            //        num = arr[i]+1;

            //    }

            //}
            #endregion

            #region Q9
            //You  have a list of integers with possible duplicates, create a HashSet that contains only unique values.

            //List<int> num = new List<int>()
            //{
            //    1,2,2,3,4,5,7,8,10,10,1,5,6,7,15
            //};

            //HashSet<int> ht = new HashSet<int>(num);

            //foreach (var i in ht) {
            //    Console.WriteLine(i);
            //}


            #endregion

            #region Q10
            //You have a hashtable with unique values, create a new hashtable where the keys and values are swapped.

            //Hashtable ht = new Hashtable();
            //ht.Add("Key1", "Value1");
            //ht.Add("Key2", "Value2");

            //Hashtable htSwapped = new Hashtable();

            //foreach (DictionaryEntry entry in ht)
            //{
            //    htSwapped.Add(entry.Value, entry.Key);
            //}

            //foreach(DictionaryEntry entry in htSwapped)
            //{
            //    Console.WriteLine($"key = {entry.Key} , value = {entry.Value}");
            //}

            #endregion

            #region Q11
            //Find the union of two sets, returning the unique elements from both sets.
            //SortedSet<int> set1 = new SortedSet<int>() { 1, 2, 3, 4, 5, 6, 7 };
            //SortedSet<int> set2 = new SortedSet<int>() {4,5,6,7,8,9,10,11};

            //set1.UnionWith(set2);

            //foreach (int i in set1) {
            //    Console.WriteLine(i);
            //}

            #endregion

            #region Q12
            //You have a dictionary with string keys, the user will enter targetChar, count how many keys start with this targetChar.

            //Dictionary<string, int> d = new Dictionary<string, int>()
            //{
            //    { "apple",1 },
            //    {"animal",2 },
            //    {"airport",3 }
            //};

            //char.TryParse(Console.ReadLine(), out char x);

            //int counter = 0;



            //foreach (KeyValuePair<string, int> entry in d)
            //{
            //    string a = entry.Key.ToString();
            //    if (x == a[0])
            //        counter++;
            //}

            //Console.WriteLine(counter);

            #endregion

            #region Q13
            //You have a sorted set , the user will enter an integer target, find all elements that are greater than target and add them in the list.

            //SortedSet<int> nums = new SortedSet<int>() { 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 12, 13, 14 };

            //List<int> list = new List<int>();

            //int.TryParse(Console.ReadLine(), out int x);

            //foreach (int i in nums)
            //{
            //    if (i > x)
            //    {
            //        list.Add(i);
            //    }
            //}

            //foreach(int i in list)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q14
            //SortedList<int, int> sl = new SortedList<int, int>()
            //{
            //    {1,1 },
            //    {2,2}, {3,3},
            //    {4,4}, {5,5},
            //    {6,6}
            //};

            //foreach (KeyValuePair<int, int> kvp in sl)
            //{
            //    if(kvp.Value % 2 ==0)
            //        Console.WriteLine($"Key = {kvp.Key}, Value = {kvp.Value}");
            //}
            #endregion

        }
    }
}
