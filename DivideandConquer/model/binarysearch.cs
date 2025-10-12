using System;

using System.Collections.Generic;

namespace DivideAndConquer.Models

{

	public static class BinarySearch

	{

		/// <summary>

		/// Binary search on a list of OrderItem assumed to be sorted by Price ascending.

		/// Returns index of a matching element (within tolerance) or -1.

		/// </summary>

		public static int Search(List<OrderItem> sortedList, double targetPrice, double tolerance = 0.01)

		{

			if (sortedList == null || sortedList.Count == 0) return -1;

			int left = 0;

			int right = sortedList.Count - 1;

			while (left <= right)

			{

				int mid = left + (right - left) / 2;

				double midPrice = sortedList[mid].Price;

				double diff = Math.Abs(midPrice - targetPrice);

				if (diff <= tolerance)

					return mid;

				if (midPrice < targetPrice)

					left = mid + 1;

				else

					right = mid - 1;

			}

			return -1;

		}

	}

}

 