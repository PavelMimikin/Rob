using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoInventory;

namespace Models.References.Builder
{
	public class CargoChargeWorkbenchEntityIds : IEquatable<CargoChargeWorkbenchEntityIds>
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

		public IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds { get; set; }

		public CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds { get; set; }

		public CargoChargeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds, CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds)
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
		public static bool operator !=(CargoChargeWorkbenchEntityIds left, CargoChargeWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoChargeWorkbenchEntityIds left, CargoChargeWorkbenchEntityIds right)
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
		public virtual bool Equals(CargoChargeWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoChargeWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoChargeWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoInventorySlotDescription, int> CargoInventorySlotEntityIds, out CargoChargeWorkbenchUpgradesEntityIds UpgradesEntityIds)
		{
			ModelEntityId = default(int);
			CargoInventorySlotEntityIds = null;
			UpgradesEntityIds = null;
		}
	}
}
