using System.Runtime.CompilerServices;
using Models.Data.Settlement.Loot;
using Models.Models.BuildingLootDestroy;
using Models.Models.BuildingLootInitialize;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.BuildingLoot;

namespace Models.Models.BuildingLoot
{
	public class BuildingLootModel
	{
		[CompilerGenerated]
		private readonly LocationBuildingLootDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingLootDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRemoveTsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<BuilderBuildingTypeDescription> _003CSourceBuildingType_003Ek__BackingField;

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public LocationBuildingLootDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public BuildingLootInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public BuildingLootDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RemoveTsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveTsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public bool LootChanged { get; set; }

		public IPrimitiveModel<BuilderBuildingTypeDescription> SourceBuildingType
		{
			[CompilerGenerated]
			get
			{
				return _003CSourceBuildingType_003Ek__BackingField;
			}
		}

		public BuildingLootModel(LocationBuildingLootDescription description, BuildingLootData data, PlotSlotDescription plotDescription)
		{
		}

		public void Set(long removeTs)
		{
		}

		public void Unset()
		{
		}
	}
}
