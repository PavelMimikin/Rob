using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Collections
{
	public class SortedCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CT_003E_002DGetEnumerator_003Ed__22 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			public SortedCollection<T> _003C_003E4__this;

			private IEnumerator<T> _003C_003E7__wrap1;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(T);
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CT_003E_002DGetEnumerator_003Ed__22(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SortedCollection<T> _003C_003E4__this;

			private IEnumerator<T> _003C_003E7__wrap1;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__23(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private readonly ObservableCollection<T> itemList;

		private readonly Comparison<T> comparison;

		public T this[int index]
		{
			get
			{
				return default(T);
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		bool ICollection<T>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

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

		public SortedCollection(Comparison<T> comparison)
		{
		}

		public void Add(T item)
		{
		}

		public int IndexOf(T item)
		{
			return 0;
		}

		public bool Remove(T item)
		{
			return false;
		}

		public void Move(T item)
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void Clear()
		{
		}

		void ICollection<T>.CopyTo(T[] array, int arrayIndex)
		{
		}

		[IteratorStateMachine(typeof(SortedCollection<>._003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CT_003E_002DGetEnumerator_003Ed__22))]
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return null;
		}

		[IteratorStateMachine(typeof(SortedCollection<>._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__23))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
