using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ArrayPrograms
    {
        //1
        public void sum()
        {
            int[] transactions = { 200, -150, 340, 500, -100 };
            int totalSum = 0;
            for (int i = 0; i < transactions.Length; i++)
            {
                totalSum += transactions[i];
            }
            Console.WriteLine("Total sum of transactions: " + totalSum);
        }
        //2
        public void AverageScore()
        {
            float[] scores = { 85.5f, 90.3f, 78.4f, 88.9f, 92.1f };

            float sum = 0;
            int count = scores.Length;

            for (int i = 0; i < count; i++)
            {
                sum += scores[i];
            }
            float average = sum / count;
            Console.WriteLine("Average score: " + average);
        }
        //3
        public void ExpensiveItem()
        {
            int[] prices = { 1500, 2300, 999, 3200, 1750 };
            int maxPrice = prices[0];
            for (int i = 1; i < prices.Length; i++)
            {
                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                }

            }
            Console.WriteLine("Most expensive item price: " + maxPrice);
        }
        //4
        public void NumberCount()
        {
            int[] participantCodes = { 102, 215, 324, 453, 536 };
            int femalecount = 0;
            int malecount = 0;
            for (int i = 0; i < participantCodes.Length; i++)
            {
                if (participantCodes[i] % 2 == 0)
                {
                    femalecount++;
                }
                else
                {
                    malecount++;
                }
            }
            Console.WriteLine($"Number of female participants {femalecount}");
            Console.WriteLine($"Number of male participants {malecount}");
        }
        //5
        public void searchitem()
        {
            int[] searchHistory = { 101, 202, 303, 404, 505 };

            Console.WriteLine("Original Search History:");
            foreach (int item in searchHistory)
            {
                Console.Write(item + " ");
            }

            // Reverse the array in-place using a loop
            int n = searchHistory.Length;
            for (int i = 0; i < n / 2; i++)
            {
                int temp = searchHistory[i];
                searchHistory[i] = searchHistory[n - 1 - i];
                searchHistory[n - 1 - i] = temp;
            }

            Console.WriteLine("\nReversed Search History:");
            foreach (int item in searchHistory)
            {
                Console.Write(item + " ");
            }
        }

        //question 6
        public void measurement()
        {
            int[] measurements = { 2, 4, 6, 8 };
            int factor = 3;

            Console.WriteLine("Original Measurements:");
            foreach (int m in measurements)
            {
                Console.Write(m + " ");
            }

            // Multiply each element by the factor
            for (int i = 0; i < measurements.Length; i++)
            {
                measurements[i] *= factor;
            }

            Console.WriteLine("\nAdjusted Measurements:");
            foreach (int m in measurements)
            {
                Console.Write(m + " ");
            }
        }
        //7
       
        public void bookCode (){
            
            int[] bookCodes = { 101, 203, 304, 405, 506 };
            int searchCode = 304;

            int index = -1;

            
            for (int i = 0; i < bookCodes.Length; i++)
            {
                if (bookCodes[i] == searchCode)
                {
                    index = i;  
                    break;      
                }
            }

            
            if (index != -1)
            {
                Console.WriteLine("Book code found at index: " + index);
            }
            else
            {
                Console.WriteLine("Book code not found.");
            }
        }
    
    //8

       public void Grades()
        {
            int[] grades = { 56, 78, 89, 45, 67 };

            for (int i = 0; i < grades.Length - 1; i++)
            {
                for (int j = i + 1; j < grades.Length; j++)
                {
                    if (grades[i] > grades[j])
                    {
                        int temp = grades[i];
                        grades[i] = grades[j];
                        grades[j] = temp;
                    }
                }
            }
            Console.WriteLine("Second smallest grade: " + grades[1]);
        }
        //9
      public void duplicates()
        {
            // Input array with duplicates
            int[] ids = { 102, 215, 102, 324, 215 };

            // List to store unique IDs
            List<int> uniqueIds = new List<int>();

            // Loop through the array
            for (int i = 0; i < ids.Length; i++)
            {
                // Add only if not already present
                if (!uniqueIds.Contains(ids[i]))
                {
                    uniqueIds.Add(ids[i]);
                }
            }

            // Display unique IDs
            Console.WriteLine("Unique IDs:");
            foreach (int id in uniqueIds)
            {
                Console.Write(id + " ");
            }
        }
        //10
       
        public void CommonElements()
        {
            int[] dataset1 = { 1, 2, 3, 4, 5 };
            int[] dataset2 = { 3, 4, 5, 6, 7 };

            List<int> commonElements = new List<int>();

            for (int i = 0; i < dataset1.Length; i++)
            {
                for (int j = 0; j < dataset2.Length; j++)
                {
                    if (dataset1[i] == dataset2[j] && !commonElements.Contains(dataset1[i]))
                    {
                        commonElements.Add(dataset1[i]); 
                    }
                }
            }

            
            Console.WriteLine("Common elements:");
            foreach (int num in commonElements)
            {
                Console.Write(num + " ");
            }
        }
    }
}

