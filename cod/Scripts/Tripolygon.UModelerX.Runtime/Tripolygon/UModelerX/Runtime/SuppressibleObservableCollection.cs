using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Tripolygon.UModelerX.Runtime
{
	public class SuppressibleObservableCollection<T> : ObservableCollection<T>
	{
		private sealed class SuppressScope : IDisposable
		{
			private SuppressibleObservableCollection<T> _owner;

			public SuppressScope(SuppressibleObservableCollection<T> owner)
			{
			}

			public void Dispose()
			{
			}
		}

		private int _suppressDepth;

		public bool IsNotificationSuppressed
		{
			get
			{
				return false;
			}
		}

		public SuppressibleObservableCollection()
		{
		}

		public SuppressibleObservableCollection(IEnumerable<T> collection)
		{
		}

		public SuppressibleObservableCollection(List<T> list)
		{
		}

		protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
		}

		protected override void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		public IDisposable BeginSuppress()
		{
			return null;
		}

		public void NotifyReset()
		{
		}
	}
}
