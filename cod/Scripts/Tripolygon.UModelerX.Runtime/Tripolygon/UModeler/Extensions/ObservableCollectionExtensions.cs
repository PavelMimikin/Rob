using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Tripolygon.UModeler.Extensions
{
	public static class ObservableCollectionExtensions
	{
		public static void AddRange<T>(this ObservableCollection<T> collection, IEnumerable<T> enumerable)
		{
		}

		public static void Sync<T>(this ObservableCollection<T> collection, IList<T> itemList)
		{
		}

		public static void Sort<T>(this ObservableCollection<T> collection, Comparison<T> comparison)
		{
		}

		public static void Sort<T>(this ObservableCollection<T> collection, IList<T> sortList)
		{
		}
	}
}
