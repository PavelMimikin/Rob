using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models
{
	public sealed class UMPropertyDescriptorCollection : IEnumerable<UMPropertyDescriptor>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DUMPropertyDescriptor_003E_002DGetEnumerator_003Ed__9 : IEnumerator<UMPropertyDescriptor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private UMPropertyDescriptor _003C_003E2__current;

			public UMPropertyDescriptorCollection _003C_003E4__this;

			private IEnumerator _003C_003E7__wrap1;

			UMPropertyDescriptor IEnumerator<UMPropertyDescriptor>.Current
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
			public _003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DUMPropertyDescriptor_003E_002DGetEnumerator_003Ed__9(int _003C_003E1__state)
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
		private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public UMPropertyDescriptorCollection _003C_003E4__this;

			private IEnumerator _003C_003E7__wrap1;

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
			public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__10(int _003C_003E1__state)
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

		private readonly OrderedDictionary descriptorByName;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public UMPropertyDescriptor this[int index]
		{
			get
			{
				return null;
			}
		}

		public UMPropertyDescriptor this[string name]
		{
			get
			{
				return null;
			}
		}

		internal UMPropertyDescriptorCollection(UMPropertyDescriptor[] descriptors)
		{
		}

		public bool ContainsKey(string name)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CTripolygon_002DUModeler_002DModels_002DUMPropertyDescriptor_003E_002DGetEnumerator_003Ed__9))]
		IEnumerator<UMPropertyDescriptor> IEnumerable<UMPropertyDescriptor>.GetEnumerator()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__10))]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
