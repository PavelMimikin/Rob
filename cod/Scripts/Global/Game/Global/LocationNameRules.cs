using Game.Global.Sectors;
using JetBrains.Annotations;
using Models.Models.Settlement;
using Models.References;
using Models.References.Location;
using Models.References.Realm;
using UI;
using UnityEngine.Localization;

namespace Game.Global
{
	public static class LocationNameRules
	{
		public static bool TryGetSettlementDefaultName(SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, out LocalizedString title, out string suffix)
		{
			title = null;
			suffix = null;
			return false;
		}

		public static bool TryGetSettlementOwner(SettlementModel settlementModel, RealmInfoModel realmInfoModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, out string ownerName, [CanBeNull] out string ownerTag)
		{
			ownerName = null;
			ownerTag = null;
			return false;
		}

		public static bool TryGetSettlementName(RealmInfoModel realmInfoModel, SectorsViewDescription sectorsViewDescriptions, SectorDescription sectorDescription, SettlementDescription settlementDescription, out string settlementName)
		{
			settlementName = null;
			return false;
		}

		public static bool TryGetNameCity(LocationNameViewDescriptions locationNameViewDescriptions, LocationDescription locationDescription, out Text title, out LocalizedString subtitle)
		{
			title = null;
			subtitle = null;
			return false;
		}
	}
}
