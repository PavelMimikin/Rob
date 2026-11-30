using System;
using Core;
using Models.References;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	[Serializable]
	public class TargetBattlesLocalization
	{
		[field: SerializeField]
		public IdentifiedProperty<UserTargetBattleDescription> Description { get; private set; }

		[field: SerializeField]
		public LocalizedString Title { get; private set; }
	}
}
