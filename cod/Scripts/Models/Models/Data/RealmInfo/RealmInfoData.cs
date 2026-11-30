using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.Chat;
using Models.Data.RealmInfo.ClanConquestObjects;
using Models.Data.RealmInfo.ClanConquestSectors;
using Models.Data.RealmInfo.OwnedSettlements;
using Models.Data.RealmInfo.Realm;
using Models.Data.RealmInfo.RealmPopulation;

namespace Models.Data.RealmInfo
{
	public class RealmInfoData : CompositeData
	{
		[CompilerGenerated]
		private readonly RealmPopulationData _003CPopulation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmOwnedSettlementsData _003COwnedSettlements_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmClanConquestSectorsData _003CClanConquestSectors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmClanConquestObjectsData _003CClanConquestObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RealmChatMessagesData _003CChatMessages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LastCreatedRealmData _003CLastCreatedRealm_003Ek__BackingField;

		public RealmPopulationData Population
		{
			[CompilerGenerated]
			get
			{
				return _003CPopulation_003Ek__BackingField;
			}
		}

		public RealmOwnedSettlementsData OwnedSettlements
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedSettlements_003Ek__BackingField;
			}
		}

		public RealmClanConquestSectorsData ClanConquestSectors
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestSectors_003Ek__BackingField;
			}
		}

		public RealmClanConquestObjectsData ClanConquestObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CClanConquestObjects_003Ek__BackingField;
			}
		}

		public RealmChatMessagesData ChatMessages
		{
			[CompilerGenerated]
			get
			{
				return _003CChatMessages_003Ek__BackingField;
			}
		}

		public LastCreatedRealmData LastCreatedRealm
		{
			[CompilerGenerated]
			get
			{
				return _003CLastCreatedRealm_003Ek__BackingField;
			}
		}
	}
}
