using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;
using Models.References.CargoProductionWorkbench;

namespace Models.Data.Settlement.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoProductionWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CargoProductionWorkbenchRecipeDescription> _003CRecipe_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CResultCountLeft_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoProductionWorkbenchUpgradesData _003CUpgrades_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData<CargoDescription>> _003CResultCargoSlots_003Ek__BackingField;

		public IPrimitiveData<CargoProductionWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CargoProductionWorkbenchRecipeDescription> Recipe
		{
			[CompilerGenerated]
			get
			{
				return _003CRecipe_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> EndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ResultCountLeft
		{
			[CompilerGenerated]
			get
			{
				return _003CResultCountLeft_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchUpgradesData Upgrades
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgrades_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoProductionWorkbenchResultCargoSlotDescription, IPrimitiveData<CargoDescription>> ResultCargoSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CResultCargoSlots_003Ek__BackingField;
			}
		}
	}
}
