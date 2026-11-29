using Game.Battle.EntityModel;
using Models.Models.HoldingCell;

namespace Game.Battle.Entities.HoldingCell.Models;

public class HoldingCellEntityModel : Game.Battle.EntityModel.EntityModel
{
	public HoldingCellModel ServerModel { get; }

	public HoldingCellClientModel ClientModel { get; }

	public HoldingCellEntityModel(int id, HoldingCellModel serverModel)
		: base(0)
	{
	}
}
