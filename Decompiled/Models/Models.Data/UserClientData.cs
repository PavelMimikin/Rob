using Framework.Replication.Data;

namespace Models.Data;

public class UserClientData : CompositeData
{
	public UserCommonPartData CommonPart { get; }

	public UserClientPartData ClientPart { get; }

	public UserClientData()
	{
	}

	public UserClientData(UserCommonPartData commonPart, UserClientPartData clientPart)
	{
	}
}
