using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.Models.Triggers.TriggersEvents.Data;
using Models.References.Trigger;

namespace Models.Models.Triggers.TriggersCollection
{
	public class TriggersCollection : IUpdateTriggersCollection, ITriggersCollection, IEnumerable<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__3 : IEnumerator<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData> _003C_003E2__current;

			public TriggersCollection _003C_003E4__this;

			private List<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>>.Enumerator _003C_003E7__wrap1;

			ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData> IEnumerator<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028Models_002EReferences_002ETrigger_002ELocationTriggerDescription_002CModels_002EModels_002ETriggers_002ETriggersEvents_002EData_002ETriggerEventBlackboardData_0029_003E_002Eget_Current();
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
			public _003CGetEnumerator_003Ed__3(int _003C_003E1__state)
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
			private ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData> System_002ECollections_002EGeneric_002EIEnumerator_003C_0028Models_002EReferences_002ETrigger_002ELocationTriggerDescription_002CModels_002EModels_002ETriggers_002ETriggersEvents_002EData_002ETriggerEventBlackboardData_0029_003E_002Eget_Current()
			{
				return default(ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>);
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private readonly List<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>> _items;

		public void Trigger(LocationTriggerDescription trigger, TriggerEventBlackboardData blackboard)
		{
		}

		public void Clear()
		{
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__3))]
		public IEnumerator<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
