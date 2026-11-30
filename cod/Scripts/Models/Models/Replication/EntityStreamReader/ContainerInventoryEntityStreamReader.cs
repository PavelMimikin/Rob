using Framework.Replication.Enum;
using Models.References.Container;

namespace Models.Replication.EntityStreamReader
{
	public class ContainerInventoryEntityStreamReader : LocationEntityStreamReader<LocationContainerDescription>
	{
		public ContainerInventoryEntityStreamReader(ReadOnlyEnum<LocationContainerDescription> @enum)
			: base((ReadOnlyEnum<LocationContainerDescription>)null)
		{
		}

		protected override int GetEntityId(LocationContainerDescription description)
		{
			return 0;
		}
	}
}
