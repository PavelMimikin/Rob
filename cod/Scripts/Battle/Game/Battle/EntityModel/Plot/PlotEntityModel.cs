using System.Runtime.CompilerServices;
using Models.Models.Plot;
using Models.Models.PlotSlot;

namespace Game.Battle.EntityModel.Plot
{
	public class PlotEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PlotModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotSlotModel _003CPlotSlotModel_003Ek__BackingField;

		public readonly ClientMoneyWorkbenchModel ClientMoneyWorkbenchModel;

		public PlotModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public PlotSlotModel PlotSlotModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSlotModel_003Ek__BackingField;
			}
		}

		public PlotEntityModel(int id, PlotModel serverModel, PlotSlotModel plotSlotModel)
			: base(0)
		{
		}
	}
}
