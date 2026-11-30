using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class KeyboardMouseSettingsGraphicsTabView : SettingsTabView
	{
		[field: SerializeField]
		public QualitySettingsView QualitySettingsView { get; private set; }
	}
}
