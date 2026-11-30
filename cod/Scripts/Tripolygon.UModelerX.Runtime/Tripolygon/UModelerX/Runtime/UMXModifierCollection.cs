using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class UMXModifierCollection : IList<UMXModifier>, ICollection<UMXModifier>, IEnumerable<UMXModifier>, IEnumerable, INotifyCollectionChanged, INotifyPropertyChanged, ISerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModelerX_002DRuntime_002DUMXModifier_003E_002DGetEnumerator_003Ed__43 : IEnumerator<UMXModifier>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private UMXModifier _003C_003E2__current;

			public UMXModifierCollection _003C_003E4__this;

			private List<UMXModifier>.Enumerator _003C_003E7__wrap1;

			UMXModifier IEnumerator<UMXModifier>.Current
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
			public _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModelerX_002DRuntime_002DUMXModifier_003E_002DGetEnumerator_003Ed__43(int _003C_003E1__state)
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
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UMXModifierCollection _003C_003E4__this;

			private List<UMXModifier>.Enumerator _003C_003E7__wrap1;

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
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__44(int _003C_003E1__state)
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

		[SerializeReference]
		private List<UMXModifier> modifierList;

		[NonSerialized]
		private readonly SuppressibleObservableCollection<UMXModifier> modifiers;

		[SerializeField]
		private int currentIndex;

		private UMXModifier currentModifier;

		private UModelerXEditableMesh modelerMesh;

		private List<UMXModifier> stackModifierList;

		public UModelerXEditableMesh ModelerMesh
		{
			get
			{
				return null;
			}
		}

		public UMXModifier this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public UMXModifier this[Guid modifierID]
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

		public UMXModifier CurrentItem
		{
			get
			{
				return null;
			}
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

		bool ICollection<UMXModifier>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public event NotifyCollectionChangedEventHandler CollectionChanged
		{
			add
			{
			}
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

		internal UMXModifierCollection()
		{
		}

		public void Add(UMXModifier item)
		{
		}

		public void Clear()
		{
		}

		public void Insert(int index, UMXModifier item)
		{
		}

		public bool Contains(UMXModifier item)
		{
			return false;
		}

		public bool Remove(UMXModifier item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		public void Move(int oldIndex, int newIndex)
		{
		}

		public int IndexOf(UMXModifier item)
		{
			return 0;
		}

		public void SetCurrentIndex(int index)
		{
		}

		public IDisposable BeginSuppressNotifications()
		{
			return null;
		}

		public void NotifyReset()
		{
		}

		internal void Initialize(UModelerXEditableMesh modelerMesh)
		{
		}

		internal void Release()
		{
		}

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
		}

		protected void InvokePropertyChangedEvent(string propertyName)
		{
		}

		private void Modifiers_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModelerX_002DRuntime_002DUMXModifier_003E_002DGetEnumerator_003Ed__43))]
		IEnumerator<UMXModifier> IEnumerable<UMXModifier>.GetEnumerator()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__44))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		void ICollection<UMXModifier>.CopyTo(UMXModifier[] array, int arrayIndex)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		internal bool CheckLoadObject()
		{
			return false;
		}

		public void PushModifierList()
		{
		}

		public void PopModifierList()
		{
		}

		internal UMXModifier DeserializeInsertModifier(UModelerXEditableMesh modelerMesh, int insertIndex, string modifierClassName)
		{
			return null;
		}

		internal UMXModifier DeserializeInsertModifier(UModelerXEditableMesh modelerMesh, int insertIndex, Type ModifierType)
		{
			return null;
		}

		internal void OnDuplicate(UModelerXEditableMesh inModeler)
		{
		}
	}
}
