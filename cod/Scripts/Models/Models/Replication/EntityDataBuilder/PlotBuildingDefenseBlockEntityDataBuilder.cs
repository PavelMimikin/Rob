using Framework.Replication.Data;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class PlotBuildingDefenseBlockEntityDataBuilder : IEntityDataBuilder
	{
		private readonly EntitiesParamsModel _paramsModel;

		public PlotBuildingDefenseBlockEntityDataBuilder(EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
