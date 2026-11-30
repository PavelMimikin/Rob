using UnityEngine;

namespace Game.Global.Settings.BattleAssistance
{
	[CreateAssetMenu(fileName = "BattleAssistanceSettingsPreset", menuName = "ScriptableObjects/Settings/BattleAssistanceSettingsPreset")]
	public class BattleAssistanceSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public bool IsAimAssistEnabled { get; private set; }

		[field: SerializeField]
		public bool IsAutoFireEnabled { get; private set; }

		[field: SerializeField]
		public bool IsAutoAimEnabled { get; private set; }

		[field: SerializeField]
		public bool IsBattleAssistanceLawless { get; private set; }
	}
}
