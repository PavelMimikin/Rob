using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoOpenWorkbench;

namespace Models.References.Builder
{
	public class CargoOpenWorkbenchUpgradeSlotsEntityIds : IEquatable<CargoOpenWorkbenchUpgradeSlotsEntityIds>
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

		public IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds { get; set; }

		public IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds { get; set; }

		public CargoOpenWorkbenchUpgradeSlotsEntityIds(IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds, IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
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
		public static bool operator !=(CargoOpenWorkbenchUpgradeSlotsEntityIds left, CargoOpenWorkbenchUpgradeSlotsEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoOpenWorkbenchUpgradeSlotsEntityIds left, CargoOpenWorkbenchUpgradeSlotsEntityIds right)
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
		public virtual bool Equals(CargoOpenWorkbenchUpgradeSlotsEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoOpenWorkbenchUpgradeSlotsEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoOpenWorkbenchUpgradeSlotsEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyDictionary<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription, int> AdditionalSlotsEntityIds, out IReadOnlyDictionary<CargoOpenWorkbenchSpeedupUpgradeSlotDescription, int> SpeedupSlotsEntityIds)
		{
			AdditionalSlotsEntityIds = null;
			SpeedupSlotsEntityIds = null;
		}
	}
}
