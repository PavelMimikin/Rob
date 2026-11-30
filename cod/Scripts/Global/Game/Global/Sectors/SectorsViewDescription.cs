using Core;
using Models.References.Realm;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Sectors
{
	public class SectorsViewDescription : ViewDescriptions<SectorDescription, SectorViewDescription>
	{
		[field: SerializeField]
		public LocalizedString Category { get; private set; }

		[field: SerializeField]
		public LocalizedString UndefinedOwnerOfSettlement { get; private set; }

		[field: SerializeField]
		public LocalizedString UndefinedNameOfSettlement { get; private set; }

		[field: SerializeField]
		public LocalizedString UndefinedDefenderOfSettlement { get; private set; }

		[field: SerializeField]
		public Sprite ObjectIcon { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, string>.ReadOnly SettlementDefaultName { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly SettlementName { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString>.ReadOnly SectorCenterHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString CategorySector { get; private set; }

		[field: SerializeField]
		public Text BuyerIsUnavailableForPlayerDueToHisRegistration { get; private set; }
	}
}
