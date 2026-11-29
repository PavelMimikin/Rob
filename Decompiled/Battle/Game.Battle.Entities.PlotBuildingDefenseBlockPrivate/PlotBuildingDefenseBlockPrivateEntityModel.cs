using Game.Battle.EntityModel;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.PlotBuildingDefenseBlockPrivate;

public class PlotBuildingDefenseBlockPrivateEntityModel : Game.Battle.EntityModel.EntityModel
{
	public DefenseBlockPrivateModel ServerModel { get; }

	public PlotBuildingDefenseBlockPrivateEntityModel(int id, DefenseBlockPrivateModel serverModel)
		: base(0)
	{
	}
}
