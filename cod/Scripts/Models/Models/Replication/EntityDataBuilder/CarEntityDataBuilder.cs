using Framework.Replication.Data;
using Models.Replication.EntitiesParams;

namespace Models.Replication.EntityDataBuilder
{
	public class CarEntityDataBuilder : IEntityDataBuilder
	{
		private readonly EntitiesParamsModel _paramsModel;

		public CarEntityDataBuilder(EntitiesParamsModel paramsModel)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
