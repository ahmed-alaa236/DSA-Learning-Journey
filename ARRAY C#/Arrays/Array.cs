internal static class Program
{
    private static void Main()
    {
        #region arrays fundmentals

        //int[] numbers = { 10, 20, 30, 40, 50 };
        //int X = numbers[2];
        ////Accessing the element at index 2, which is 30
        //Console.WriteLine("The value at index 2 is: " +X);
        //Console.WriteLine(numbers.Length);
        //Console.WriteLine(numbers.Length - 1); // Last index
        //Console.WriteLine(numbers[numbers.Length - 1]); // Accessing the last element
        //Console.WriteLine(numbers[2]);//read the value at index 2
        //numbers[2] = 35; //modify the value at index 2


        //Default Values
        //int[] numbers = new int[5];

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    Console.WriteLine(numbers[i]);
        //}


        //IndexOutOfRangeException
        //int[] numbers = { 10, 20, 30 };
        //Console.WriteLine(numbers[3]);




        #endregion$ErrorActionPreference = "Stop"

        #region print all the values in the array



        //int[] numbers = { 10, 20, 30, 40, 50 };

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    Console.WriteLine($"index: {i}, value: {numbers[i]}"); //o(n) traverse
        //}

        //foreach (int number in numbers)
        //{
        //    Console.WriteLine($"value: {number}");
        //}


        #endregion

        #region calculate the sum of array elements
        //int[] numbers1 = { 10, 20, 30 };

        //int sum = 0;

        //foreach (int number in numbers1)
        //{
        //    sum += number;
        //}

        //Console.WriteLine(sum);
        #endregion

        #region find the maximum element in an array
        //int[] numbers0 = { 15, 7, 42, 23, 9 };
        //int max = numbers0[0];

        //for (int i = 1; i < numbers0.Length; i++)
        //{
        //    if (numbers0[i] > max)
        //    {
        //        max = numbers0[i];
        //    }
        //}

        //Console.WriteLine(max);


        #endregion

        #region Traversal in Reverse Order

        //int[] numbers01 = { 10, 20, 30, 40, 50 };

        //for (int i = numbers01.Length - 1; i >= 0; i--)
        //{
        //    Console.WriteLine(numbers01[i]);
        //}
        #endregion

        #region count the Even Numbers?


        //int[] numbers02 = { 2, 7, 4, 9, 6, 11 };
        //   int count = 0;
        //    for (int i = 0; i < numbers02.Length; i++)
        //    {
        //        if (numbers02[i] % 2 == 0)
        //        {
        //            count++;
        //        }
        //    }



        //Console.WriteLine($"Count of even numbers: {count}");


        #endregion

        #region Find the Minimum Element

        //int[] numbers03 = { 14, 6, 23, 2, 18 };
        //int minValue = numbers03[0];
        //for (int i = 0; i < numbers03.Length; i++)
        //{
        //    if (numbers03[i] < minValue)
        //    {
        //        minValue = numbers[i];
        //    }
        //}
        //Console.WriteLine($"Minimum value: {minValue}");



        #endregion

        #region Calculate the Sum of Array Elements
        //Time Complexity: O(n)
        //Problem Description Given an integer array, write a C# program to calculate the sum of all its elements.

        //int[] numbers05 = { 10, 20, 30, 40, 50 };
        //int sum03 = 0;

        //for (int i = 0; i < numbers05.Length; i++)
        //{
        //    sum03 += numbers05[i];
        //}

        //Console.WriteLine(sum03);
        #endregion

        #region Reverse an Array In Place

        //int[] numbers06 = { 10, 20, 30, 40, 50 };

        //for (int i = numbers06.Length - 1; i >= 0; i--)
        //{
        //    Console.WriteLine(numbers06[i]);
        //}
        #endregion

        #region Swapping
        /*
        int a = 10;
        int b = 50;

        int temp = a;

        Console.WriteLine(temp); //10
        a = b;
        Console.WriteLine(a); //50
        Console.WriteLine(b); //50


        b = temp; //10
        */
        #endregion

        #region Reverse an Array In Place.

        //int[] numbers = { 10, 20, 30, 40, 50 };

        //for (int i = 0; i < numbers.length / 2; i++)
        //{
        //    int lastelementindex = numbers.length - 1 - i; //5-1-0=4, 5-1-1=3, 

        //    int temp = numbers[i]; // temp = 10, temp = 20
        //    numbers[i] = numbers[lastelementindex]; // first value 5-1-0=4 => 50, 5-1-1=3 => 40
        //    numbers[lastelementindex] = temp; // numbers[lastvalue] => 10, 
        //}

        //for (int i = 0; i < numbers.length; i++)
        //{
        //    console.writeline(numbers[i]);
        //}
        #endregion

        #region Array.Sort(numbers) sorting and reverse an array 

        //int[] numbers = { 50, 10, 40, 20, 30 };

        //Array.Sort(numbers);

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    Console.WriteLine(numbers[i]);
        //}

        //int[] numbers = { 5, 2, 9, 1, 7 };

        //Array.Reverse(numbers);

        //Array.Sort(numbers);

        //foreach (int number in numbers)
        //{
        //    Console.Write(number + " ");
        //}

        #endregion

        #region Find the Second-Largest Distinct Element
        //int[] numbers = { 12, 35, 1, 10, 34, 1 };

        //int largest =0;
        //int secondLargest =0;

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    int current = numbers[i];

        //    if (current > largest)
        //    {
        //        secondLargest = largest;
        //        largest = current;
        //    }
        //    else if (current > secondLargest && current < largest)
        //    {
        //        secondLargest = current;
        //    }
        //}
        //Console.WriteLine($"Largest: {largest}");
        //Console.WriteLine($"Second Largest: {secondLargest}");

        #endregion

        #region Check Whether an Array Is Sorted

        //int[] numbers = { 1, 3, 2, 4, 5 };

        //bool isSorted = true;

        //for (int i = 0; i < numbers.Length - 1; i++)
        //{
        //    if (numbers[i] > numbers[i + 1])
        //    {
        //        isSorted = false;
        //        break;
        //    }
        //}

        //if (isSorted)
        //{
        //    Console.WriteLine("Array is sorted.");
        //}
        //else
        //{
        //    Console.WriteLine("Array is not sorted.");
        //}



        //----------

        //int[] numbers0 = { 1, 3, 2, 4, 5 };

        //// Create a copy of the original array
        //int[] sortedNumbers = (int[])numbers.Clone();

        //// Sort the copy
        //Array.Sort(sortedNumbers);

        //// Compare the original array with the sorted copy
        //bool isSorted0 = numbers.SequenceEqual(sortedNumbers);

        //if (isSorted0)
        //{
        //    Console.WriteLine("Array is sorted.");
        //}
        //else
        //{
        //    Console.WriteLine("Array is not sorted.");
        //}







        #endregion

        #region Copy an Array


        //int[] numbers = { 10, 20, 30, 40, 50 }
        //;

        //int[] copiedNumbers = new int[numbers.Length];

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    copiedNumbers[i] = numbers[i];
        //}



        //Console.Write("Original array: ");

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //   Console.Write(numbers[i] + " ");
        //}





        //Console.WriteLine();


        //Console.Write("Copied array: ");
        //for (int i = 0; i < copiedNumbers.Length; i++)
        //{
        //    Console.Write(copiedNumbers[i] + " ");
        //}


        #endregion

        #region Count Frequency of an Element


        //int[] numbers = { 2, 5, 2, 8, 2, 5, 10 };
        //int target = 2;
        //int count  = 0;
        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    if (numbers[i] == target)
        //    {
        //        count++;
        //    }
        //}
        //Console.WriteLine($"The number {target} appears {count} times in the array.");




        #endregion


        #region Insert an Element into an Array
        //int[] numbers = { 10, 20, 30, 40, 50 };

        //int newElement = 25;
        //int insertIndex = 2;

        //int[] newarr = new int[numbers.Length + 1];

        //for (int i = 0; i < newarr.Length; i++)
        //{
        //    if (i < insertIndex)
        //    {
        //        newarr[i] = numbers[i];
        //    }
        //    else if (i == insertIndex)
        //    {
        //        newarr[i] = newElement;
        //    }
        //    else
        //    {
        //        newarr[i] = numbers[i - 1];
        //    }
        //}

        //Console.Write("Updated array: ");

        //for (int i = 0; i < newarr.Length; i++)
        //{
        //    Console.Write(newarr[i] + " ");
        //}



        //.net 
        //int[] numbers = { 10, 20, 30, 40, 50 };

        //int newElement = 25;
        //int insertIndex = 2;

        //int[] updatedNumbers = new int[numbers.Length + 1];

        //// Copy elements before the insertion index.
        //Array.Copy(numbers, 0, updatedNumbers, 0, insertIndex);

        //// Insert the new element.
        //updatedNumbers[insertIndex] = newElement;

        //// Copy the remaining elements.
        //Array.Copy(
        //    numbers,
        //    insertIndex,
        //    updatedNumbers,
        //    insertIndex + 1,
        //    numbers.Length - insertIndex
        //);

        //Console.WriteLine(string.Join(" ", updatedNumbers));


        #endregion

        #region Delete an Element from an Array


        //int[] numbers = { 10, 20, 30, 40, 50 };
        //int deleteIndex = 2;

        //int[] updatedNumbers = new int[numbers.Length - 1];

        //int j = 0;

        //for (int i = 0; i < numbers.Length; i++)
        //{
        //    if (i != deleteIndex)
        //    {
        //        updatedNumbers[j] = numbers[i];
        //        j++;
        //    }
        //}

        //Console.WriteLine("Original array: " + string.Join(" ", numbers));
        //Console.WriteLine("Updated array: " + string.Join(" ", updatedNumbers));




        //int[] numbers = { 10, 20, 30, 40, 50 };

        //int deleteIndex = 2;

        //int[] newarr = new int[numbers.Length - 1];

        //for (int i = 0; i < newarr.Length; i++)
        //{
        //    if (i < deleteIndex)
        //    {
        //        newarr[i] = numbers[i];
        //    }
        //    else
        //    {
        //        newarr[i] = numbers[i + 1];
        //    }
        //}

        //Console.Write("Updated array: ");

        //for (int i = 0; i < newarr.Length; i++)
        //{
        //    Console.Write(newarr[i] + " ");
        //}
        #endregion

        #region Compare Two Elements

        /*
        int[] numbers = { 10, 20, 30, 20, 50 };
        int i = 1;
        int j = 3;

        if (numbers[i] == numbers[j])
        {
            Console.WriteLine("Equal");
        }
        else
        {
            Console.WriteLine("Not Equal");
        }
        //--------------------------------------
        int[] numbers = { 10, 20, 30, 20, 50 };

        for (int i = 0; i < numbers.Length; i++)
        {
            for (int j = i + 1; j < numbers.Length; j++)
            {
                if (numbers[i] == numbers[j])
                {
                    Console.WriteLine("Duplicate Found: " + numbers[i]);
                }
            }
        }*/
        #endregion

        #region Boolean Return and ContainsDuplicate
        /*
        static bool IsEven(int number)
        {
            if (number % 2 == 0)
            {
                return true;
            }

            return false;
        }

        bool result = IsEven(10);

        Console.WriteLine(result);


        static bool ContainsDuplicate(int[] numbers)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        int[] numbers = { 10, 20, 30, 20, 50 };

        bool result = ContainsDuplicate(numbers);

        Console.WriteLine(result); 

        bool hasDuplicate = ContainsDuplicate(new int[] { 10, 20, 30, 25, 50 });
        Console.WriteLine($"Contains duplicate: {hasDuplicate}");
        */
        #endregion


        Console.WriteLine("Press any key to exit...");








    }
}
