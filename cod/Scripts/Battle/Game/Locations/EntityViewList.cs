using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Locations
{
	[Serializable]
	public class EntityViewList<TView> where TView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CWhere_003Ed__4 : IEnumerable<ValueTuple<int, TView>>, IEnumerable, IEnumerator<ValueTuple<int, TView>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[TupleElementNames(new string[] { "EntityId", "View" })]
			private ValueTuple<int, TView> _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public EntityViewList<TView> _003C_003E4__this;

			private Func<TView, bool> func;

			public Func<TView, bool> _003C_003E3__func;

			private int _003Ci_003E5__2;

			private int _003CiMax_003E5__3;

			ValueTuple<int, TView> IEnumerator<ValueTuple<int, TView>>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002EInt32EntityId_002CTViewView_0029_003E_002Eget_Current();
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
			public _003CWhere_003Ed__4(int _003C_003E1__state)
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

			[DebuggerHidden]
			private ValueTuple<int, TView> System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002EInt32EntityId_002CTViewView_0029_003E_002Eget_Current()
			{
				return default(ValueTuple<int, TView>);
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ValueTuple<int, TView>> IEnumerable<ValueTuple<int, TView>>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[SerializeField]
		private List<int> _ids;

		[SerializeField]
		private List<TView> _views;

		public void AddRange([TupleElementNames(new string[] { "EntityId", "View" })] IEnumerable<ValueTuple<int, TView>> views)
		{
		}

		public void CopyTo(Dictionary<int, TView> dictionary)
		{
		}

		[IteratorStateMachine(typeof(EntityViewList<>._003CWhere_003Ed__4))]
		public IEnumerable<ValueTuple<int, TView>> Where(Func<TView, bool> func)
		{
			return null;
		}
	}
}
