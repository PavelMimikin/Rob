using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime.Collections;

public class BindableCollection<T> : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged where T : class
{
	private IList<T> list;

	[CompilerGenerated]
	private NotifyCollectionChangedEventHandler m_CollectionChanged;

	[CompilerGenerated]
	private PropertyChangedEventHandler m_PropertyChanged;

	public IList<T> List => null;

	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public BindableCollection()
	{
	}

	public BindableCollection(IList<T> list)
	{
	}

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
	}

	protected void OnPropertyChanged(PropertyChangedEventArgs e)
	{
	}

	public void Refresh(Func<T, T> func)
	{
	}

	public void Refresh()
	{
	}

	public void Attach()
	{
	}

	public void Attach(IList<T> list)
	{
	}

	public void Detach()
	{
	}

	public void Detach(IList<T> list)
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

	protected virtual void OnAttach()
	{
	}

	protected virtual void OnDetach()
	{
	}

	private void Base_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
	}
}
