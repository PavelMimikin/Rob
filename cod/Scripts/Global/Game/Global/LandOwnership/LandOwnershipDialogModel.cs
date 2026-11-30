using System.Runtime.CompilerServices;
using Game.Shared.Models.Screens;

namespace Game.Global.LandOwnership
{
	public class LandOwnershipDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<LandOwnershipTabs> _003CCurrentTab_003Ek__BackingField;

		public TabData<LandOwnershipTabs> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

		public void Open()
		{
		}

		public void Reset()
		{
		}
	}
}
