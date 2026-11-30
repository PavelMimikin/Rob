using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.CargoProductionWorkbench;

namespace Models.References.Builder
{
	public class CargoProductionWorkbenchEntityIds : IEquatable<CargoProductionWorkbenchEntityIds>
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

		public CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds { get; set; }

		public IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds { get; set; }

		public CargoProductionWorkbenchEntityIds(int ModelEntityId, CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds)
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
		public static bool operator !=(CargoProductionWorkbenchEntityIds left, CargoProductionWorkbenchEntityIds right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CargoProductionWorkbenchEntityIds left, CargoProductionWorkbenchEntityIds right)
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
		public virtual bool Equals(CargoProductionWorkbenchEntityIds other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CargoProductionWorkbenchEntityIds([System.Runtime.CompilerServices.Nullable(1)] CargoProductionWorkbenchEntityIds original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ModelEntityId, out CargoProductionWorkbenchUpgradesEntityIds UpgradesEntityIds, out IReadOnlyDictionary<CargoProductionWorkbenchResultCargoSlotDescription, int> ResultCargoSlotsEntityIds)
		{
			ModelEntityId = default(int);
			UpgradesEntityIds = null;
			ResultCargoSlotsEntityIds = null;
		}
	}
}
