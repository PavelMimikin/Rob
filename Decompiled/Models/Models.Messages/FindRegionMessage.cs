using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Messages;

public class FindRegionMessage : Message
{
	private readonly IPrimitiveData<RegionClusterDescription> _cluster;

	public RegionClusterDescription Cluster => null;

	public override string Type => null;

	public FindRegionMessage(RegionClusterDescription cluster)
	{
	}

	public FindRegionMessage()
	{
	}
}
