using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Game.Global.RealmInfo;
using JetBrains.Annotations;
using Models.Data.Chat;
using Models.Data.RealmInfo;
using Models.Data.RealmInfo.ClanConquestObjects;
using Models.Data.RealmInfo.Realm;
using Models.References;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Game.Global
{
	public class RealmInfoModel
	{
		private readonly RealmInfoData _realmInfoData;

		private readonly IRealmInfoSourceModel _realmInfoSourceModel;

		[CompilerGenerated]
		private readonly IData _003CRealmInfoData_003Ek__BackingField;

		public Dictionary<SectorDescription, ClanConquestSectorModel> Sectors
		{
			get
			{
				return null;
			}
		}

		public IData RealmInfoData
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmInfoData_003Ek__BackingField;
			}
		}

		public LastCreatedRealmData LastCreatedRealm
		{
			get
			{
				return null;
			}
		}

		public RealmChatMessagesData Chat
		{
			get
			{
				return null;
			}
		}

		public RealmInfoModel(RealmInfoData realmInfoData, IRealmInfoSourceModel realmInfoSourceModel)
		{
		}

		public int GetPopulationAmount(SectorDescription sector, SettlementDescription settlement)
		{
			return 0;
		}

		public bool HasAnyOwners(SectorDescription sector)
		{
			return false;
		}

		public bool TryGetOwnerNameAndTag(SectorDescription sector, SettlementDescription settlement, out string ownerName, [CanBeNull] out string ownerTag)
		{
			ownerName = null;
			ownerTag = null;
			return false;
		}

		public bool TryGetSettlementName(SectorDescription sector, SettlementDescription settlement, out string settlementName)
		{
			settlementName = null;
			return false;
		}

		public bool TryGetClanConquestSectorModel(SectorDescription sector, out ClanConquestSectorModel sectorModel)
		{
			sectorModel = default(ClanConquestSectorModel);
			return false;
		}

		public bool TryGetClanConquestObjectModel(ClanConquestObjectTypeDescription objectType, out RealmClanConquestObjectData data)
		{
			data = null;
			return false;
		}
	}
}
