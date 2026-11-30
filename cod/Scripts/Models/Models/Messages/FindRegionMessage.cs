using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages
{
	public class FindRegionMessage : Message
	{
		private readonly IPrimitiveData<RegionClusterDescription> _cluster;

		public RegionClusterDescription Cluster
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public FindRegionMessage(RegionClusterDescription cluster)
		{
		}

		public FindRegionMessage()
		{
		}
	}
}
