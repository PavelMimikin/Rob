using System;
using Core;
using Framework.Core.Identified;
using Models.References.ClanBattle;
using UI;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan.ViewDescriptions
{
	[Serializable]
	public class ClanBattleCompetitorsTeamsSizeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<ClanBattleCompetitorsTeamsSizeDescription> Identified { get; private set; }

		[field: SerializeField]
		public Text SizeLocalization { get; private set; }

		[field: SerializeField]
		public LocalizedString ConquestBusinessTitleSizeLocalization { get; private set; }

		[field: SerializeField]
		public LocalizedString LaunderingBonusLocalization { get; private set; }

		[field: SerializeField]
		public LocalizedString IncomeBonusLocalization { get; private set; }

		[field: SerializeField]
		public LocalizedString MinClanMoneyLocalization { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
