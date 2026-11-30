using UnityEngine;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	public class TargetActionsLocalization : ScriptableObject
	{
		[field: SerializeField]
		public HintTargetNames HintTargetNames { get; private set; }

		[field: SerializeField]
		public HintTipKeys HintTipKeys { get; private set; }

		[field: SerializeField]
		public UnavailableTargetActionsKeys UnavailableKeys { get; private set; }
	}
}
