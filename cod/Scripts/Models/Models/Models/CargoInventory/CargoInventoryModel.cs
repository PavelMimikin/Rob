using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.CargoInventorySlot;
using Models.References.CargoInventory;

namespace Models.Models.CargoInventory
{
	public abstract class CargoInventoryModel : IEnumerable<CargoInventorySlotModel>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class _003CGetEnumerator_003Ed__13 : IEnumerator<CargoInventorySlotModel>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private CargoInventorySlotModel _003C_003E2__current;

			public CargoInventoryModel _003C_003E4__this;

			private int _003CslotsCount_003E5__2;

			private Dictionary<CargoInventorySlotDescription, CargoInventorySlotModel>.Enumerator _003C_003E7__wrap2;

			CargoInventorySlotModel IEnumerator<CargoInventorySlotModel>.Current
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
			public _003CGetEnumerator_003Ed__13(int _003C_003E1__state)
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

		private readonly Dictionary<CargoInventorySlotDescription, CargoInventorySlotModel> _slots;

		public abstract int MaxSlotsCount { get; }

		public abstract int SlotsCount { get; }

		public CargoInventorySlotModel this[CargoInventorySlotDescription slotDescription]
		{
			get
			{
				return null;
			}
		}

		public CargoInventorySlotModel this[int slotIndex]
		{
			get
			{
				return null;
			}
		}

		protected CargoInventoryModel(CargoInventoryData data)
		{
		}

		public bool TryGetSlot(CargoInventorySlotDescription slotDescription, out CargoInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public bool TryGetNotEmptySlot(out CargoInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		public bool TryGetEmptySlot(out CargoInventorySlotModel slot)
		{
			slot = null;
			return false;
		}

		[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__13))]
		public IEnumerator<CargoInventorySlotModel> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
