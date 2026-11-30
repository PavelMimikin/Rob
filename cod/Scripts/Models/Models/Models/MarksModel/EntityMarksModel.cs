using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.Data.Marks;
using Models.Models.MarkModel;
using Models.References;

namespace Models.Models.MarksModel
{
	public class EntityMarksModel : IMarksModel, IEnumerable<IMarkModel>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__6 : IEnumerator<IMarkModel>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private IMarkModel _003C_003E2__current;

			public EntityMarksModel _003C_003E4__this;

			private Dictionary<MarkDescription, EntityMarkModel>.ValueCollection.Enumerator _003C_003E7__wrap1;

			IMarkModel IEnumerator<IMarkModel>.Current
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
			public _003CGetEnumerator_003Ed__6(int _003C_003E1__state)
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

		private readonly Dictionary<MarkDescription, EntityMarkModel> _marks;

		private int _index;

		public IEnumerable<EntityMarkModel> Marks
		{
			get
			{
				return null;
			}
		}

		public EntityMarksModel(MarksData<EntityMarkData> data)
		{
		}

		public void Add(int entityId, long ts)
		{
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__6))]
		public IEnumerator<IMarkModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
