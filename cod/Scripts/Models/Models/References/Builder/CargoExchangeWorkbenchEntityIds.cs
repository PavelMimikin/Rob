using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoExchangeWorkbench;

namespace Models.References.Builder
{
	public class CargoExchangeWorkbenchEntityIds : IEquatable<CargoExchangeWorkbenchEntityIds>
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

		public IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds { get; set; }

		public IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds { get; set; }

		public IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds { get; set; }

		public CargoExchangeWorkbenchEntityIds(int ModelEntityId, IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds, IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds)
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
		public static bool operator !=(CargoExchangeWorkbenchEntityIds left, CargoExchangeWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoExchangeWorkbenchEntityIds left, CargoExchangeWorkbenchEntityIds right)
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
		public virtual bool Equals(CargoExchangeWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoExchangeWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoExchangeWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out IReadOnlyDictionary<CargoExchangeWorkbenchSlotDescription, int> SlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupUpgradeSlotEntityIds, out IReadOnlyDictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotUpgradeSlotEntityIds)
		{
			ModelEntityId = default(int);
			SlotEntityIds = null;
			SpeedupUpgradeSlotEntityIds = null;
			AdditionalSlotUpgradeSlotEntityIds = null;
		}
	}
}
