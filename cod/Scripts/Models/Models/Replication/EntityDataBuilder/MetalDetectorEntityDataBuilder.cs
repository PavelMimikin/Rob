using Framework.Replication.Data;
using Models.References.Location;

namespace Models.Replication.EntityDataBuilder
{
	public class MetalDetectorEntityDataBuilder : IEntityDataBuilder
	{
		private readonly LocationDescription _location;

		public MetalDetectorEntityDataBuilder(LocationDescription location)
		{
		}

		public IData Build(int id)
		{
			return null;
		}
	}
}
