using Framework.Core.Identified;
using Models.Data.FurnitureLoot;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.Models.SetPosition;
using Models.References;

namespace Models.Models.FurnitureLoot;

public class FurnitureLootModel
{
	public int Id { get; }

	public SetPositionModel PositionModel { get; }

	public IPositionModel InteractPositionModel { get; }

	public IPrimitiveModel<int> SpawnTickIndex { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public IPrimitiveModel<long> OwnerPublicId { get; }

	public bool LootChanged { get; set; }

	public IPrimitiveModel<FurnitureTypeDescription> FurnitureType { get; }

	public IPrimitiveModel<IIdentified> FurnitureId { get; }

	public FurnitureLootModel(int id, FurnitureLootData data)
	{
	}
}
