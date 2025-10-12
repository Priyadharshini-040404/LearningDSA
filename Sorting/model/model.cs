using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualBasic.FileIO; // Add reference to Microsoft.VisualBasic

namespace EcomMVC.Model
{
    public class Transaction
    {
        public string TransactionID { get; set; }
        public string UserName { get; set; }
        public int Age { get; set; }
        public string Country { get; set; }
        public string ProductCategory { get; set; }
        public double PurchaseAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime TransactionDate { get; set; }
    }

    public class TransactionModel
    {
        public List<Transaction> Transactions { get; set; } = new();

        public void LoadData(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File not found: " + path);
                return;
            }

            using (TextFieldParser parser = new TextFieldParser(path))
            {
                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                if (!parser.EndOfData)
                    parser.ReadLine(); // Skip header

                int count = 0;
                while (!parser.EndOfData && count < 50) // ✅ Load only first 50 rows
                {
                    string[] data = parser.ReadFields();
                    if (data.Length < 8) continue; // Skip invalid rows

                    Transactions.Add(new Transaction
                    {
                        TransactionID = data[0],
                        UserName = data[1],
                        Age = int.TryParse(data[2], out int age) ? age : 0,
                        Country = data[3],
                        ProductCategory = data[4],
                        PurchaseAmount = double.TryParse(data[5], out double amount) ? amount : 0,
                        PaymentMethod = data[6],
                        TransactionDate = DateTime.TryParse(data[7], out DateTime dt) ? dt : DateTime.MinValue
                    });
                    count++;
                }
            }

            if (Transactions.Count == 0)
                Console.WriteLine("No transactions found in the CSV file.");
            else
                Console.WriteLine($"✅ Loaded only first {Transactions.Count} transactions for testing.\n");
        }


        #region Sorting Algorithms

        // Bubble Sort by Transaction Date
        public void BubbleSortByDate()
        {
            for (int i = 0; i < Transactions.Count - 1; i++)
            {
                for (int j = 0; j < Transactions.Count - i - 1; j++)
                {
                    if (Transactions[j].TransactionDate > Transactions[j + 1].TransactionDate)
                    {
                        var temp = Transactions[j];
                        Transactions[j] = Transactions[j + 1];
                        Transactions[j + 1] = temp;
                    }
                }
            }
        }

        // Quick Sort by Purchase Amount
        public void QuickSortByAmount()
        {
            QuickSort(0, Transactions.Count - 1);
        }

        private void QuickSort(int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(low, high);
                QuickSort(low, pi - 1);
                QuickSort(pi + 1, high);
            }
        }

        private int Partition(int low, int high)
        {
            double pivot = Transactions[high].PurchaseAmount;
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (Transactions[j].PurchaseAmount <= pivot)
                {
                    i++;
                    var temp = Transactions[i];
                    Transactions[i] = Transactions[j];
                    Transactions[j] = temp;
                }
            }
            var temp1 = Transactions[i + 1];
            Transactions[i + 1] = Transactions[high];
            Transactions[high] = temp1;
            return i + 1;
        }

        // Merge Sort by UserName
        public void MergeSortByUserName()
        {
            Transactions = MergeSort(Transactions);
        }

        private List<Transaction> MergeSort(List<Transaction> list)
        {
            if (list.Count <= 1) return list;
            int mid = list.Count / 2;
            var left = MergeSort(list.GetRange(0, mid));
            var right = MergeSort(list.GetRange(mid, list.Count - mid));
            return Merge(left, right);
        }

        private List<Transaction> Merge(List<Transaction> left, List<Transaction> right)
        {
            var result = new List<Transaction>();
            int i = 0, j = 0;
            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].UserName, right[j].UserName) <= 0)
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }
            result.AddRange(left.GetRange(i, left.Count - i));
            result.AddRange(right.GetRange(j, right.Count - j));
            return result;
        }

        // Heap Sort by Country
        public void HeapSortByCountry()
        {
            int n = Transactions.Count;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(n, i);

            for (int i = n - 1; i >= 0; i--)
            {
                var temp = Transactions[0];
                Transactions[0] = Transactions[i];
                Transactions[i] = temp;
                Heapify(i, 0);
            }
        }

        private void Heapify(int n, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;

            if (l < n && string.Compare(Transactions[l].Country, Transactions[largest].Country) > 0)
                largest = l;

            if (r < n && string.Compare(Transactions[r].Country, Transactions[largest].Country) > 0)
                largest = r;

            if (largest != i)
            {
                var swap = Transactions[i];
                Transactions[i] = Transactions[largest];
                Transactions[largest] = swap;
                Heapify(n, largest);
            }
        }

        #endregion
    }
}
