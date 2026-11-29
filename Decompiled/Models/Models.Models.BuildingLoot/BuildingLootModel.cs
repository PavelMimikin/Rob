using Models.Data.Settlement.Loot;
using Models.Models.BuildingLootDestroy;
using Models.Models.BuildingLootInitialize;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.References;
using Models.References.BuildingLoot;

namespace Models.Models.BuildingLoot;

public class BuildingLootModel
{
	public int Id => 0;

	public LocationBuildingLootDescription Description { get; }

	public bool IsActive => false;

	public IPositionModel PositionModel { get; }

	public BuildingLootInitializeModel InitializeModel { get; }

	public BuildingLootDestroyModel DestroyModel { get; }

	public IPrimitiveModel<long> RemoveTsModel { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public bool LootChanged { get; set; }

	public IPrimitiveModel<BuilderBuildingTypeDescription> SourceBuildingType { get; }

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
