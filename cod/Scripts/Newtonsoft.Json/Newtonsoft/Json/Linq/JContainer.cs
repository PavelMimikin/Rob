using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Newtonsoft.Json.Linq
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, ITypedList, IBindingList, ICollection, IList, INotifyCollectionChanged
	{
		[CompilerGenerated]
		private sealed class _003CGetDescendants_003Ed__36 : IEnumerable<JToken>, IEnumerable, IEnumerator<JToken>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private JToken _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private bool self;

			public bool _003C_003E3__self;

			[Nullable(0)]
			public JContainer _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<JToken> _003C_003E7__wrap1;

			[Nullable(0)]
			private JToken _003Co_003E5__3;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<JToken> _003C_003E7__wrap3;

			JToken IEnumerator<JToken>.Current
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
			public _003CGetDescendants_003Ed__36(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<JToken> IEnumerable<JToken>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadContentFromAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader reader;

			[Nullable(0)]
			public JContainer _003C_003E4__this;

			[Nullable(0)]
			public JsonLoadSettings settings;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			private IJsonLineInfo _003ClineInfo_003E5__2;

			[Nullable(0)]
			private JContainer _003Cparent_003E5__3;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReadTokenFromAsync_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Nullable(0)]
			public JsonReader reader;

			public CancellationToken cancellationToken;

			[Nullable(0)]
			public JContainer _003C_003E4__this;

			[Nullable(0)]
			public JsonLoadSettings options;

			private int _003CstartDepth_003E5__2;

			[Nullable(0)]
			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Nullable(2)]
		internal ListChangedEventHandler _listChanged;

		[Nullable(2)]
		internal AddingNewEventHandler _addingNew;

		[Nullable(2)]
		internal NotifyCollectionChangedEventHandler _collectionChanged;

		[Nullable(2)]
		private object _syncRoot;

		private bool _busy;

		protected abstract IList<JToken> ChildrenTokens { get; }

		public override bool HasValues
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		public override JToken First
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public override JToken Last
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		JToken IList<JToken>.this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		bool ICollection<JToken>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		[Nullable(2)]
		object IList.this[int index]
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		public int Count
		{
			get
			{
				return 0;
			}
		}

		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		bool IBindingList.AllowEdit
		{
			get
			{
				return false;
			}
		}

		bool IBindingList.AllowNew
		{
			get
			{
				return false;
			}
		}

		bool IBindingList.AllowRemove
		{
			get
			{
				return false;
			}
		}

		bool IBindingList.IsSorted
		{
			get
			{
				return false;
			}
		}

		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				return ListSortDirection.Ascending;
			}
		}

		[Nullable(2)]
		PropertyDescriptor IBindingList.SortProperty
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return false;
			}
		}

		bool IBindingList.SupportsSearching
		{
			get
			{
				return false;
			}
		}

		bool IBindingList.SupportsSorting
		{
			get
			{
				return false;
			}
		}

		public event ListChangedEventHandler ListChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		public event AddingNewEventHandler AddingNew
		{
			add
			{
			}
			remove
			{
			}
		}

		[Nullable(2)]
		public event NotifyCollectionChangedEventHandler CollectionChanged
		{
			[NullableContext(2)]
			add
			{
			}
			[NullableContext(2)]
			remove
			{
			}
		}

		[AsyncStateMachine(typeof(_003CReadTokenFromAsync_003Ed__0))]
		internal Task ReadTokenFromAsync(JsonReader reader, [Nullable(2)] JsonLoadSettings options, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CReadContentFromAsync_003Ed__1))]
		private Task ReadContentFromAsync(JsonReader reader, [Nullable(2)] JsonLoadSettings settings, CancellationToken cancellationToken = default(CancellationToken))
		{
			return null;
		}

		internal JContainer()
		{
		}

		internal JContainer(JContainer other, [Nullable(2)] JsonCloneSettings settings)
		{
		}

		internal void CheckReentrancy()
		{
		}

		internal virtual IList<JToken> CreateChildrenCollection()
		{
			return null;
		}

		protected virtual void OnAddingNew(AddingNewEventArgs e)
		{
		}

		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
		}

		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
		}

		internal bool ContentsEqual(JContainer container)
		{
			return false;
		}

		public override JEnumerable<JToken> Children()
		{
			return default(JEnumerable<JToken>);
		}

		[NullableContext(2)]
		public override IEnumerable<T> Values<T>()
		{
			return null;
		}

		public IEnumerable<JToken> Descendants()
		{
			return null;
		}

		public IEnumerable<JToken> DescendantsAndSelf()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetDescendants_003Ed__36))]
		internal IEnumerable<JToken> GetDescendants(bool self)
		{
			return null;
		}

		[NullableContext(2)]
		internal bool IsMultiContent([NotNullWhen(true)] object content)
		{
			return false;
		}

		internal JToken EnsureParentToken([Nullable(2)] JToken item, bool skipParentCheck, bool copyAnnotations)
		{
			return null;
		}

		[NullableContext(2)]
		internal abstract int IndexOfItem(JToken item);

		[NullableContext(2)]
		internal virtual bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations)
		{
			return false;
		}

		internal virtual void RemoveItemAt(int index)
		{
		}

		[NullableContext(2)]
		internal virtual bool RemoveItem(JToken item)
		{
			return false;
		}

		internal virtual JToken GetItem(int index)
		{
			return null;
		}

		[NullableContext(2)]
		internal virtual void SetItem(int index, JToken item)
		{
		}

		internal virtual void ClearItems()
		{
		}

		internal virtual void ReplaceItem(JToken existing, JToken replacement)
		{
		}

		[NullableContext(2)]
		internal virtual bool ContainsItem(JToken item)
		{
			return false;
		}

		internal virtual void CopyItemsTo(Array array, int arrayIndex)
		{
		}

		internal static bool IsTokenUnchanged(JToken currentValue, [Nullable(2)] JToken newValue)
		{
			return false;
		}

		internal virtual void ValidateToken(JToken o, [Nullable(2)] JToken existing)
		{
		}

		[NullableContext(2)]
		public virtual void Add(object content)
		{
		}

		[NullableContext(2)]
		internal bool TryAdd(object content)
		{
			return false;
		}

		internal void AddAndSkipParentCheck(JToken token)
		{
		}

		[NullableContext(2)]
		public void AddFirst(object content)
		{
		}

		[NullableContext(2)]
		internal bool TryAddInternal(int index, object content, bool skipParentCheck, bool copyAnnotations)
		{
			return false;
		}

		internal static JToken CreateFromContent([Nullable(2)] object content)
		{
			return null;
		}

		public JsonWriter CreateWriter()
		{
			return null;
		}

		public void ReplaceAll(object content)
		{
		}

		public void RemoveAll()
		{
		}

		internal abstract void MergeItem(object content, [Nullable(2)] JsonMergeSettings settings);

		[NullableContext(2)]
		public void Merge(object content)
		{
		}

		[NullableContext(2)]
		public void Merge(object content, JsonMergeSettings settings)
		{
		}

		private void ValidateContent(object content)
		{
		}

		internal void ReadTokenFrom(JsonReader reader, [Nullable(2)] JsonLoadSettings options)
		{
		}

		internal void ReadContentFrom(JsonReader r, [Nullable(2)] JsonLoadSettings settings)
		{
		}

		[NullableContext(2)]
		private static JProperty ReadProperty([Nullable(1)] JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, [Nullable(1)] JContainer parent)
		{
			return null;
		}

		internal int ContentsHashCode()
		{
			return 0;
		}

		string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
		{
			return null;
		}

		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			return null;
		}

		int IList<JToken>.IndexOf(JToken item)
		{
			return 0;
		}

		void IList<JToken>.Insert(int index, JToken item)
		{
		}

		void IList<JToken>.RemoveAt(int index)
		{
		}

		void ICollection<JToken>.Add(JToken item)
		{
		}

		void ICollection<JToken>.Clear()
		{
		}

		bool ICollection<JToken>.Contains(JToken item)
		{
			return false;
		}

		void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
		{
		}

		bool ICollection<JToken>.Remove(JToken item)
		{
			return false;
		}

		[NullableContext(2)]
		private JToken EnsureValue(object value)
		{
			return null;
		}

		[NullableContext(2)]
		int IList.Add(object value)
		{
			return 0;
		}

		void IList.Clear()
		{
		}

		[NullableContext(2)]
		bool IList.Contains(object value)
		{
			return false;
		}

		[NullableContext(2)]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		[NullableContext(2)]
		void IList.Insert(int index, object value)
		{
		}

		[NullableContext(2)]
		void IList.Remove(object value)
		{
		}

		void IList.RemoveAt(int index)
		{
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		void IBindingList.AddIndex(PropertyDescriptor property)
		{
		}

		object IBindingList.AddNew()
		{
			return null;
		}

		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
		}

		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			return 0;
		}

		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
		}

		void IBindingList.RemoveSort()
		{
		}

		internal static void MergeEnumerableContent(JContainer target, IEnumerable content, [Nullable(2)] JsonMergeSettings settings)
		{
		}
	}
}
