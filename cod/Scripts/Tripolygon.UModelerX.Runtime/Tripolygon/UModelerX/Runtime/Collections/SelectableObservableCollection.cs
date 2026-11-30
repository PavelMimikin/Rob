using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Tripolygon.UModelerX.Runtime.Collections
{
	public class SelectableObservableCollection<T> : BindableCollection<T> where T : class
	{
		private int currentIndex;

		public int CurrentIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public T CurrentItem
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public new event PropertyChangedEventHandler PropertyChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		public SelectableObservableCollection(IList<T> list)
		{
		}

		protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
		}

		protected override void RemoveItem(int index)
		{
		}

		protected override void ClearItems()
		{
		}
	}
}
