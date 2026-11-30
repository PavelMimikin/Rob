using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	internal class DependencyEventCollection : IEnumerable<DependencyEvent>, IEnumerable, IDisposable
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DDependencyEvent_003E_002DGetEnumerator_003Ed__8 : IEnumerator<DependencyEvent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private DependencyEvent _003C_003E2__current;

			public DependencyEventCollection _003C_003E4__this;

			private DependencyEvent[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

			DependencyEvent IEnumerator<DependencyEvent>.Current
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
			public _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DDependencyEvent_003E_002DGetEnumerator_003Ed__8(int _003C_003E1__state)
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
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DependencyEventCollection _003C_003E4__this;

			private DependencyEvent[] _003C_003E7__wrap1;

			private int _003C_003E7__wrap2;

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
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9(int _003C_003E1__state)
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
			void IEnumerator.Reset()
			{
			}
		}

		private readonly DependencyEvent[] items;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public DependencyEvent this[int index]
		{
			get
			{
				return null;
			}
		}

		public DependencyEventCollection(Type type, PropertyInstance instance, Action<MemberInfo, object[]> action)
		{
		}

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DDependencyEvent_003E_002DGetEnumerator_003Ed__8))]
		IEnumerator<DependencyEvent> IEnumerable<DependencyEvent>.GetEnumerator()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__9))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
