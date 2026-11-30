using UnityEngine;

namespace Game.Global.Settings.Tutorial
{
	[CreateAssetMenu(fileName = "TutorialSettingsPreset", menuName = "ScriptableObjects/Settings/TutorialSettingsPreset")]
	public class TutorialSettingsPreset : ScriptableObject
	{
		[field: SerializeField]
		public bool ShowInfoHints { get; private set; }

		[field: SerializeField]
		public bool ShowPresentationDialogs { get; private set; }
	}
}
