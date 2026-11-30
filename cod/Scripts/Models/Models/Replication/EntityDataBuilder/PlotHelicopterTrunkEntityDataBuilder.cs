using Framework.Replication.Data;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class PlotHelicopterTrunkEntityDataBuilder : IEntityDataBuilder
	{
		private readonly EntitiesParamsModel _paramsModel;

		public PlotHelicopterTrunkEntityDataBuilder(EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
