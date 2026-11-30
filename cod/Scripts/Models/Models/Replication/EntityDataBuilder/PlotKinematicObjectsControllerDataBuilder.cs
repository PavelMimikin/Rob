using Framework.Replication.Data;
using Models.Models.Settlement;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class PlotKinematicObjectsControllerDataBuilder : IEntityDataBuilder
	{
		private readonly SettlementModel _settlementModel;

		private readonly EntitiesParamsModel _paramsModel;

		public PlotKinematicObjectsControllerDataBuilder(SettlementModel settlementModel, EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
