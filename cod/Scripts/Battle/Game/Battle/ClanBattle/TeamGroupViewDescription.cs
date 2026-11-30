using System;
using Models.References.ClanBattle;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ClanBattle
{
	[Serializable]
	public class TeamGroupViewDescription
	{
		[field: SerializeField]
		public LocalizedString Preparation { get; private set; }

		[field: SerializeField]
		public LocalizedString Process { get; private set; }

		[field: SerializeField]
		public LocalizedString Completion { get; private set; }

		public LocalizedString GetPhaseLocalize(ClanBattlePhaseDescription description)
		{
			return null;
		}
	}
}
