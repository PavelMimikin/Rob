namespace Game.Global.Settings;

public class SettingsTabsModel
{
	public enum Tab
	{
		Graphic = 1,
		Sound,
		Control,
		Social,
		Other
	}

	public TabData<Tab> CurrentTab { get; }

	public bool HasFocusedInputField { get; set; }
}
