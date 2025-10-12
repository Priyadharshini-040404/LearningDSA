using System.Collections.Generic;

using System.Linq;

namespace DivideAndConquer.Models

{

    public static class MergeSort

    {

        public static List<OrderItem> Sort(List<OrderItem> list)

        {

            if (list == null) return new List<OrderItem>();

            if (list.Count <= 1) return list;

            int mid = list.Count / 2;

            var left = Sort(list.GetRange(0, mid));

            var right = Sort(list.GetRange(mid, list.Count - mid));

            return Merge(left, right);

        }

        private static List<OrderItem> Merge(List<OrderItem> left, List<OrderItem> right)

        {

            var result = new List<OrderItem>();

            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)

            {

                if (left[i].Price <= right[j].Price) result.Add(left[i++]);

                else result.Add(right[j++]);

            }

            if (i < left.Count) result.AddRange(left.GetRange(i, left.Count - i));

            if (j < right.Count) result.AddRange(right.GetRange(j, right.Count - j));

            return result;

        }

    }

}
 