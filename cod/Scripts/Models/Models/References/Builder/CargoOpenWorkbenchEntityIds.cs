using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoOpenWorkbench;

namespace Models.References.Builder
{
	public class CargoOpenWorkbenchEntityIds : IEquatable<CargoOpenWorkbenchEntityIds>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int ModelEntityId { get; set; }

		[TupleElementNames(new string[] { "SlotEntityId", "SlotInventoryEntityId" })]
		[field: TupleElementNames(new string[] { "SlotEntityId", "SlotInventoryEntityId" })]
		public IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple<int, int>> SlotsEntityId
		{
			get; [param: TupleElementNames(new string[] { "SlotEntityId", "SlotInventoryEntityId" })]
			set;
		}

		public CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds { get; set; }

		public CargoOpenWorkbenchEntityIds(int ModelEntityId, [TupleElementNames(new string[] { "SlotEntityId", "SlotInventoryEntityId" })] IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple<int, int>> SlotsEntityId, CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(CargoOpenWorkbenchEntityIds left, CargoOpenWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoOpenWorkbenchEntityIds left, CargoOpenWorkbenchEntityIds right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(CargoOpenWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoOpenWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoOpenWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, [TupleElementNames(new string[] { "SlotEntityId", "SlotInventoryEntityId" })] out IReadOnlyDictionary<CargoOpenWorkbenchSlotDescription, ValueTuple<int, int>> SlotsEntityId, out CargoOpenWorkbenchUpgradeSlotsEntityIds UpgradeSlotsEntityIds)
		{
			ModelEntityId = default(int);
			SlotsEntityId = null;
			UpgradeSlotsEntityIds = null;
		}
	}
}
