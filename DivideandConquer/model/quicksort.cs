using System.Collections.Generic;

namespace DivideAndConquer.Models

{

    public static class QuickSort

    {

        public static void Sort(List<OrderItem> list, int low, int high)

        {

            if (list == null || list.Count <= 1) return;

            if (low < high)

            {

                int pi = Partition(list, low, high);

                Sort(list, low, pi - 1);

                Sort(list, pi + 1, high);

            }

        }

        private static int Partition(List<OrderItem> list, int low, int high)

        {

            double pivot = list[high].Price;

            int i = low - 1;

            for (int j = low; j < high; j++)

            {

                if (list[j].Price <= pivot)

                {

                    i++;

                    var tmp = list[i];

                    list[i] = list[j];

                    list[j] = tmp;

                }

            }

            var tmp2 = list[i + 1];

            list[i + 1] = list[high];

            list[high] = tmp2;

            return i + 1;

        }

    }

}
 