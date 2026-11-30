using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Party
{
	public class PlayerPartyData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CInParty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePartyData _003CParty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePartyMembersData _003CMembers_003Ek__BackingField;

		public IPrimitiveData<bool> InParty
		{
			[CompilerGenerated]
			get
			{
				return _003CInParty_003Ek__BackingField;
			}
		}

		public BattlePartyData Party
		{
			[CompilerGenerated]
			get
			{
				return _003CParty_003Ek__BackingField;
			}
		}

		public BattlePartyMembersData Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public PlayerPartyData(BattlePartyData partyData, BattlePartyMembersData membersData, bool inParty)
		{
		}
	}
}
