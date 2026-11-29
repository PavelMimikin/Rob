using Models.Models.Plot;
using Models.Models.PlotSlot;

namespace Game.Battle.EntityModel.Plot;

public class PlotEntityModel : EntityModel
{
	public readonly ClientMoneyWorkbenchModel ClientMoneyWorkbenchModel;

	public PlotModel ServerModel { get; }

	public PlotSlotModel PlotSlotModel { get; }

	public PlotEntityModel(int id, PlotModel serverModel, PlotSlotModel plotSlotModel)
		: base(0)
	{
	}
}
