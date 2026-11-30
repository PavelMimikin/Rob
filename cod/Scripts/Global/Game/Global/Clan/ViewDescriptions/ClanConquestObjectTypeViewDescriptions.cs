using Core;
using Models.References.ClanBattle;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan.ViewDescriptions
{
	public class ClanConquestObjectTypeViewDescriptions : ViewDescriptions<ClanConquestObjectTypeDescription, ClanConquestObjectTypeViewDescription>
	{
		[field: SerializeField]
		public LocalizedString OpenTip { get; private set; }

		[field: SerializeField]
		public Sprite ClanBalanceSprite { get; private set; }

		[field: SerializeField]
		public Text<LocalizedString, LocalizedString>.ReadOnly OwnedObjectTemplate { get; private set; }

		[field: SerializeField]
		public LocalizedString SectorProfitLabel { get; private set; }

		[field: SerializeField]
		public LocalizedString BusinessProfitLabel { get; private set; }

		[field: SerializeField]
		public LocalizedString LaunderingBonusLabel { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly ProfitBonusPercent { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly ProfitBonusValue { get; private set; }

		[field: SerializeField]
		public Text<string>.ReadOnly LaunderingBonusValue { get; private set; }
	}
}
