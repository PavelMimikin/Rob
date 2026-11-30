using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Tripolygon.UModelerX.Runtime.Collections
{
	public class CustomCollection<T> : ObservableCollection<T> where T : class
	{
		private int currentIndex;

		private readonly HashSet<int> selectedIndices;

		private IList<T> list;

		protected bool offPropertyChagned;

		public IList<T> List
		{
			get
			{
				return null;
			}
		}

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

		public IReadOnlyCollection<int> SelectedIndices
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyCollection<T> SelectedItems
		{
			get
			{
				return null;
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

		public CustomCollection(IList<T> list)
		{
		}

		public void Attach(IList<T> list)
		{
		}

		public void Detach()
		{
		}

		protected virtual void OnAttach()
		{
		}

		private void Base_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
		}

		public void SetSelectedIndices(IEnumerable<int> indices)
		{
		}

		public void AddSelectedIndex(int index)
		{
		}

		public void RemoveSelectedIndex(int index)
		{
		}

		public void ClearSelection()
		{
		}

		protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
		}

		protected override void ClearItems()
		{
		}

		protected override void InsertItem(int index, T item)
		{
		}

		protected override void RemoveItem(int index)
		{
		}

		protected override void SetItem(int index, T item)
		{
		}
	}
}
