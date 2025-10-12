using System;
using System.Diagnostics;
using EcomMVC.Model;
using EcomMVC.View;

namespace EcomMVC.Controller
{
    public class TransactionController
    {
        private readonly TransactionModel model = new();
        private readonly TransactionView view = new();

        public void LoadData(string path)
        {
            model.LoadData(path);
            view.DisplayMessage("Data loaded successfully!\n");
        }

        public void SortByDate()
        {
            var sw = Stopwatch.StartNew();
            model.BubbleSortByDate();
            sw.Stop();
            view.DisplayTransactions(model.Transactions, 50);
            view.DisplayMessage($"Bubble Sort by Transaction Date completed in {sw.ElapsedMilliseconds} ms\n");
        }

        public void SortByAmount()
        {
            var sw = Stopwatch.StartNew();
            model.QuickSortByAmount();
            sw.Stop();
            view.DisplayTransactions(model.Transactions, 50);
            view.DisplayMessage($"Quick Sort by Purchase Amount completed in {sw.ElapsedMilliseconds} ms\n");
        }

        public void SortByUserName()
        {
            var sw = Stopwatch.StartNew();
            model.MergeSortByUserName();
            sw.Stop();
            view.DisplayTransactions(model.Transactions, 50);
            view.DisplayMessage($"Merge Sort by User Name completed in {sw.ElapsedMilliseconds} ms\n");
        }

        public void SortByCountry()
        {
            var sw = Stopwatch.StartNew();
            model.HeapSortByCountry();
            sw.Stop();
            view.DisplayTransactions(model.Transactions, 50);
            view.DisplayMessage($"Heap Sort by Country completed in {sw.ElapsedMilliseconds} ms\n");
        }
    }
}
