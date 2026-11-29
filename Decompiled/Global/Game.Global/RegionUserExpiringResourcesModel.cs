using Models.Data;
using Models.Models.ExpiringResource;

namespace Game.Global;

public class RegionUserExpiringResourcesModel
{
	public ExpiringResourceModel GetRealmsList { get; }

	public ExpiringResourceModel SearchRealmById { get; }

	public RegionUserExpiringResourcesModel(RegionUserClientData data)
	{
	}
}
