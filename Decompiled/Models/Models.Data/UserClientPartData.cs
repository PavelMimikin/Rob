using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Chat;

namespace Models.Data;

public class UserClientPartData : CompositeData
{
	public RegionConnectionData RegionConnectionData { get; }

	public IPrimitiveData<long> ConnectRegionCooldownEndTs { get; }

	public IPrimitiveData<long> ServerRestartTs { get; }

	public IPrimitiveData<long> LeaveRegionCooldownTs { get; }

	public IPrimitiveData<bool> IsRequesting { get; }

	public IPrimitiveData<int> CustomizationVersion { get; }

	public PrivateChatMessagesData ChatMessages { get; }

	public IPrimitiveData<long> SendMessageInChatExpiringResourceTs { get; }

	public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount { get; }
}
