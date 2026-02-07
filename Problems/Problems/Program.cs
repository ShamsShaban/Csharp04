using System;

namespace Problems 
{ 
    enum DayOfWeek
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01
            //int size = 3;
            //int[] arr1 = new int[size];
            //int[] arr2 = new int[] { 1, 2, 3 };
            //int[] arr3 = { 1, 2, 3 };

            //for (int i = 0; i < size; i++)
            //{
            //    arr1[i] = i + 1;
            //    Console.WriteLine(arr1[i]);
            //}

            //Console.WriteLine(arr1[4]);
            #endregion

            #region P02
            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 4, 5, 6 };

            ////Shallow
            //arr2 = arr1;
            //Console.WriteLine(arr2[2]); //6
            //arr1[2] = 7;
            //Console.WriteLine(arr2[2]); //7
            ////Deep 
            //arr2 = (int[])arr1.Clone();
            //Console.WriteLine(arr2[2]); //3
            //arr1[2] = 7;
            //Console.WriteLine(arr2[2]); //3
            #endregion

            #region P03
            //int Rows = 3;
            //int Cols = 3;
            //int[,] Grades = new int[Rows, Cols];

            //for (int i = 0; i < Rows; i++)
            //    for (int ii = 0; ii < Cols; ii++)
            //        Grades[i, ii] = int.Parse(Console.ReadLine());

            //for (int i = 0; i < Rows; i++) {
            //    Console.WriteLine($"Student {i + 1} : ");
            //    for (int ii = 0; ii < Cols; ii++)
            //        Console.WriteLine(Grades[i, ii]);
            //}
            #endregion

            #region P04
            //int[] arr = { 3, 1, 2, 5, 4 };

            //Console.WriteLine("Array before any operation: ");
            //foreach (int ele in arr)
            //    Console.Write($"{ele} ");
            //Console.WriteLine();

            //Array.Sort(arr);
            //Console.WriteLine("Array after sorting: ");
            //foreach (int ele in arr)
            //    Console.Write($"{ele} ");
            //Console.WriteLine();

            //arr = new int[]{ 3, 1, 2, 5, 4 };
            //Array.Reverse(arr);
            //Console.WriteLine("Array after reversing: ");
            //foreach (int ele in arr)
            //    Console.Write($"{ele} ");
            //Console.WriteLine();

            //arr = new int[] { 3, 1, 2, 5, 4 };
            //int[] arr2 = { 6, 7, 8, 9, 10 };
            //Array.Copy(arr2, arr, 5);
            //Console.WriteLine("Array after coping: ");
            //foreach (int ele in arr)
            //    Console.Write($"{ele} ");
            //Console.WriteLine();

            //arr = new int[] { 3, 1, 2, 5, 4 };
            //Console.WriteLine($"index of 2 is {Array.IndexOf(arr, 2)}"); 

            //Array.Clear(arr, 0, arr.Length); 
            //Console.WriteLine("Array after clear: ");
            //foreach (int ele in arr)
            //    Console.Write($"{ele} ");
            #endregion

            #region P05
            //int[] arr = { 1, 2, 3, 4, 5 }; 
            //int size = arr.Length;
            //for(int i = 0; i < size; i++)
            //    Console.Write($"{arr[i]} ");
            //Console.WriteLine();

            //foreach(int ele in arr)
            //    Console.Write($"{ele} ");
            //Console.WriteLine();

            //int j = size - 1;
            //while (j >= 0)
            //{
            //    Console.Write($"{arr[j]} ");
            //    j--;
            //}
            #endregion

            #region P06
            //int num;
            //bool flag;
            //do
            //{
            //    Console.WriteLine("Enter the number: ");
            //    flag = int.TryParse(Console.ReadLine(), out num);

            //} while (!flag || num <= 0 || num % 2 == 0 );
            #endregion

            #region P07
            //int Rows = 3;
            //int Cols = 3;
            //int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            //Console.Write("Matrix:");
            //for (int i = 0; i < Rows; i++) {
            //    Console.WriteLine();
            //    for (int ii = 0; ii < Cols; ii++)
            //        Console.Write($"{arr[i, ii]} ");
            //}
            #endregion

            #region P08
            //int month;
            //Console.WriteLine("Enter Month number:");
            //month = int.Parse(Console.ReadLine());

            //if (month == 1) Console.WriteLine("January");
            //else if (month == 2) Console.WriteLine("February");
            //else if (month == 3) Console.WriteLine("March");
            //else if (month == 4) Console.WriteLine("April");
            //else if (month == 5) Console.WriteLine("May");
            //else if (month == 6) Console.WriteLine("June");
            //else if (month == 7) Console.WriteLine("July");
            //else if (month == 8) Console.WriteLine("August");
            //else if (month == 9) Console.WriteLine("September");
            //else if (month == 10) Console.WriteLine("October");
            //else if (month == 11) Console.WriteLine("November");
            //else if (month == 12) Console.WriteLine("December");
            //else Console.WriteLine("Invalid month number!");

            //switch (month)
            //{
            //    case 1: Console.WriteLine("January"); break;
            //    case 2: Console.WriteLine("February"); break;
            //    case 3: Console.WriteLine("March"); break;
            //    case 4: Console.WriteLine("April"); break;
            //    case 5: Console.WriteLine("May"); break;
            //    case 6: Console.WriteLine("June"); break;
            //    case 7: Console.WriteLine("July"); break;
            //    case 8: Console.WriteLine("August"); break;
            //    case 9: Console.WriteLine("September"); break;
            //    case 10: Console.WriteLine("October"); break;
            //    case 11: Console.WriteLine("November"); break;
            //    case 12: Console.WriteLine("December"); break;
            //    default: Console.WriteLine("Invalid month number!"); break;
            //}
            #endregion

            #region P09
            //int[] arr = { 8, 6, 9, 6, 7 };
            //Array.Sort(arr); //6 6 7 8 9

            //Console.WriteLine($"index of value 6 = {Array.IndexOf(arr, 6)}");
            //Console.WriteLine($"last index of value 6 = {Array.LastIndexOf(arr, 6)}");
            #endregion

            #region P10
            //int[] arr = { 3, 5, 6, 8, 4 };

            //int sum = 0, size = arr.Length;
            //for(int i = 0; i < size; i++)
            //    sum += arr[i];
            //Console.WriteLine($"The sum is : {sum}");

            //sum = 0;
            //foreach (int ele in arr)
            //    sum += ele;
            //Console.WriteLine($"The sum is : {sum}");
            #endregion

            #region Part02
            //bool flag;
            //int dayNum;
            //do
            //{
            //    Console.Write("Enter a number (1-7) for the day of the week: ");
            //    flag = int.TryParse(Console.ReadLine(), out dayNum);
            //} while (!flag || dayNum < 1 || dayNum > 7);

            //DayOfWeek day = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), dayNum.ToString());
            //Console.WriteLine($"The day is: {day}");

            ////Q3: The program repeatedly asks until the user enters a number between 1 and 7
            #endregion


        }
    }
}
