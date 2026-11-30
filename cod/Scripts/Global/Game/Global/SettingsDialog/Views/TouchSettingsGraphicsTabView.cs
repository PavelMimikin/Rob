using UI;
using UnityEngine;

namespace Game.Global.SettingsDialog.Views
{
	public class TouchSettingsGraphicsTabView : SettingsTabView
	{
		[field: SerializeField]
		public QualitySettingsView QualitySettingsView { get; private set; }
	}
}
