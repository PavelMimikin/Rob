using Models.Models.PlotLoot;

namespace Game.Battle.EntityModel.PlotLoot.Models;

public class PlotLootEntityModel : EntityModel
{
	public PlotLootModel ServerModel { get; }

	public PlotLootEntityModel(int id, PlotLootModel serverModel)
		: base(0)
	{
	}
}
