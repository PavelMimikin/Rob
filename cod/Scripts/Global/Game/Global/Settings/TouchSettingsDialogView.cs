using Game.Global.SettingsDialog.Views;
using UnityEngine;

namespace Game.Global.Settings
{
	public class TouchSettingsDialogView : SettingsDialogView
	{
		[field: SerializeField]
		public TouchSettingsGraphicsTabView GraphicsTab { get; private set; }
	}
}
