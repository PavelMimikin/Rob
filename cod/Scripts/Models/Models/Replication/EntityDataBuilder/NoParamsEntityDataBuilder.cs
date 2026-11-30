using System;
using Framework.Replication.Data;

namespace Models.Replication.EntityDataBuilder
{
	public class NoParamsEntityDataBuilder : IEntityDataBuilder
	{
		private readonly Func<IData> _build;

		public NoParamsEntityDataBuilder(Func<IData> build)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
