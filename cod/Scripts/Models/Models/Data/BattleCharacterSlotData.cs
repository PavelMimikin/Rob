using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class BattleCharacterSlotData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CPublicId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CNickname_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CClanTag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CEOSProductUserId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasChatAccess_003Ek__BackingField;

		public IPrimitiveData<int> EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> PublicId
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Nickname
		{
			[CompilerGenerated]
			get
			{
				return _003CNickname_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> ClanTag
		{
			[CompilerGenerated]
			get
			{
				return _003CClanTag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> EOSProductUserId
		{
			[CompilerGenerated]
			get
			{
				return _003CEOSProductUserId_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasChatAccess
		{
			[CompilerGenerated]
			get
			{
				return _003CHasChatAccess_003Ek__BackingField;
			}
		}
	}
}
