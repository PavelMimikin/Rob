using Framework.Replication.Data;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class PlotEntityDataBuilder : IEntityDataBuilder
	{
		private readonly EntitiesParamsModel _paramsModel;

		public PlotEntityDataBuilder(EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
