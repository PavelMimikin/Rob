using Framework.Replication.Data;

namespace Models.Data;

public class RegionUserClientData : CompositeData
{
	public RegionUserCommonPartData CommonPart { get; }

	public RegionUserClientPartData ClientPart { get; }

	public RegionUserClientData()
	{
	}

	public RegionUserClientData(RegionUserCommonPartData commonPart, RegionUserClientPartData clientPart)
	{
	}
}
