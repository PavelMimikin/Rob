using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.VehicleSlot;

namespace Models.Models.VehicleSlots
{
	public class VehicleSlotsModel<TVehicleSlotDescription, TVehicle> : IEnumerable<VehicleSlotModel<TVehicleSlotDescription, TVehicle>>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__7 : IEnumerator<VehicleSlotModel<TVehicleSlotDescription, TVehicle>>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private VehicleSlotModel<TVehicleSlotDescription, TVehicle> _003C_003E2__current;

			public VehicleSlotsModel<TVehicleSlotDescription, TVehicle> _003C_003E4__this;

			private Dictionary<TVehicleSlotDescription, VehicleSlotModel<TVehicleSlotDescription, TVehicle>>.ValueCollection.Enumerator _003C_003E7__wrap1;

			VehicleSlotModel<TVehicleSlotDescription, TVehicle> IEnumerator<VehicleSlotModel<TVehicleSlotDescription, TVehicle>>.Current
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
			public _003CGetEnumerator_003Ed__7(int _003C_003E1__state)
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

		private readonly Dictionary<TVehicleSlotDescription, VehicleSlotModel<TVehicleSlotDescription, TVehicle>> _slots;

		public VehicleSlotsModel(IReferenceMapData<TVehicleSlotDescription, IPrimitiveData<TVehicle>> selectedVehiclesInSlots)
		{
		}

		public TVehicleSlotDescription FindFirstEmptySlotDescription()
		{
			return default(TVehicleSlotDescription);
		}

		public TVehicleSlotDescription FindFirstNotEmptySlotDescription()
		{
			return default(TVehicleSlotDescription);
		}

		public VehicleSlotModel<TVehicleSlotDescription, TVehicle> FindFirstEmptySlot()
		{
			return null;
		}

		public VehicleSlotModel<TVehicleSlotDescription, TVehicle> FindFirstNotEmptySlot()
		{
			return null;
		}

		public VehicleSlotModel<TVehicleSlotDescription, TVehicle> GetSlotByDescription(TVehicleSlotDescription description)
		{
			return null;
		}

		[IteratorStateMachine(typeof(VehicleSlotsModel<, >._003CGetEnumerator_003Ed__7))]
		public IEnumerator<VehicleSlotModel<TVehicleSlotDescription, TVehicle>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
