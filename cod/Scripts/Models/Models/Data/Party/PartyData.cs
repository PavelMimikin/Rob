using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.References;
using Models.References.Location;
using Models.References.Party;
using Models.References.Realm;

namespace Models.Data.Party
{
	public class PartyData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> _003CInvites_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> _003CMembers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsReadyCheck_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PartyMemberSlotDescription> _003CReadyCheckInitiator_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CReadyCheckEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceData<BattleModeDescription> _003CPartyEnterBattleMode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceData<LocationDescription> _003CPartyEnterLocation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceData<SectorDescription> _003CPartyEnterSector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceData<SettlementDescription> _003CPartyEnterSettlement_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatMessagesData _003CChat_003Ek__BackingField;

		public ReferenceMapData<PartyInviteSlotDescription, PartyInviteData> Invites
		{
			[CompilerGenerated]
			get
			{
				return _003CInvites_003Ek__BackingField;
			}
		}

		public ReferenceMapData<PartyMemberSlotDescription, PartyMemberData> Members
		{
			[CompilerGenerated]
			get
			{
				return _003CMembers_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsReadyCheck
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReadyCheck_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PartyMemberSlotDescription> ReadyCheckInitiator
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckInitiator_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ReadyCheckEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CReadyCheckEndTs_003Ek__BackingField;
			}
		}

		public ReferenceData<BattleModeDescription> PartyEnterBattleMode
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyEnterBattleMode_003Ek__BackingField;
			}
		}

		public ReferenceData<LocationDescription> PartyEnterLocation
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyEnterLocation_003Ek__BackingField;
			}
		}

		public ReferenceData<SectorDescription> PartyEnterSector
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyEnterSector_003Ek__BackingField;
			}
		}

		public ReferenceData<SettlementDescription> PartyEnterSettlement
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyEnterSettlement_003Ek__BackingField;
			}
		}

		public ChatMessagesData Chat
		{
			[CompilerGenerated]
			get
			{
				return _003CChat_003Ek__BackingField;
			}
		}
	}
}
