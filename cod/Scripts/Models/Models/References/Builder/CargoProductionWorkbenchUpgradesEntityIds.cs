using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoProductionWorkbench;

namespace Models.References.Builder
{
	public class CargoProductionWorkbenchUpgradesEntityIds : IEquatable<CargoProductionWorkbenchUpgradesEntityIds>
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

		public IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds { get; set; }

		public CargoProductionWorkbenchUpgradesEntityIds(IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds)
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
		public static bool operator !=(CargoProductionWorkbenchUpgradesEntityIds left, CargoProductionWorkbenchUpgradesEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoProductionWorkbenchUpgradesEntityIds left, CargoProductionWorkbenchUpgradesEntityIds right)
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
		public virtual bool Equals(CargoProductionWorkbenchUpgradesEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoProductionWorkbenchUpgradesEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoProductionWorkbenchUpgradesEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IReadOnlyDictionary<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription, int> ResultWeightsEntityIds)
		{
			ResultWeightsEntityIds = null;
		}
	}
}
