using Models.Data.Settlement.Loot;
using Models.Models.PrimitiveModel;
using Models.Models.SetPosition;

namespace Models.Models.PlotLoot;

public class PlotLootModel
{
	public int Id { get; }

	public SetPositionModel PositionModel { get; }

	public IPrimitiveModel<long> RemoveTsModel { get; }

	public IPrimitiveModel<bool> HasCargo { get; }

	public PlotLootModel(int id, PlotLootData data)
	{
	}
}
