using System.Runtime.CompilerServices;

namespace Game.Global.Settings
{
	public class SettingsTabsModel
	{
		public enum Tab
		{
			Graphic = 1,
			Sound = 2,
			Control = 3,
			Social = 4,
			Other = 5
		}

		[CompilerGenerated]
		private readonly TabData<Tab> _003CCurrentTab_003Ek__BackingField;

		public TabData<Tab> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

		public bool HasFocusedInputField { get; set; }
	}
}
