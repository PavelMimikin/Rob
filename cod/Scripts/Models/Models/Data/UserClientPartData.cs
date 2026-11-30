using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Chat;

namespace Models.Data
{
	public class UserClientPartData : CompositeData
	{
		[CompilerGenerated]
		private readonly RegionConnectionData _003CRegionConnectionData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CConnectRegionCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CServerRestartTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CLeaveRegionCooldownTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRequesting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CCustomizationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PrivateChatMessagesData _003CChatMessages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;

		public RegionConnectionData RegionConnectionData
		{
			[CompilerGenerated]
			get
			{
				return _003CRegionConnectionData_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ConnectRegionCooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CConnectRegionCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ServerRestartTs
		{
			[CompilerGenerated]
			get
			{
				return _003CServerRestartTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> LeaveRegionCooldownTs
		{
			[CompilerGenerated]
			get
			{
				return _003CLeaveRegionCooldownTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRequesting
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRequesting_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> CustomizationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomizationVersion_003Ek__BackingField;
			}
		}

		public PrivateChatMessagesData ChatMessages
		{
			[CompilerGenerated]
			get
			{
				return _003CChatMessages_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> SendMessageInChatExpiringResourceTs
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> SendMessageInChatExpiringResourceAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CSendMessageInChatExpiringResourceAmount_003Ek__BackingField;
			}
		}
	}
}
