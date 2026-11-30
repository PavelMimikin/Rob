using Framework.Replication.Data;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class GrenadeEntityDataBuilder : IEntityDataBuilder
	{
		private readonly EntitiesParamsModel _paramsModel;

		public GrenadeEntityDataBuilder(EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
