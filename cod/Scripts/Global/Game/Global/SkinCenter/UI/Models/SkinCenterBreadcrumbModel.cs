using Game.Global.UI.SkinCenter;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.UI.Models
{
	public class SkinCenterBreadcrumbModel
	{
		public LocalizedString CurrentLevelTitle { get; private set; }

		public LocalizedString BackLevelTitle { get; private set; }

		public SkinCenterTab BackLevelTab { get; private set; }

		public int UpdateIterator { get; private set; }

		public bool CanBack { get; private set; }

		public void Set(LocalizedString backTitle, SkinCenterTab backTab)
		{
		}

		public void Set(LocalizedString backTitle, SkinCenterTab backTab, LocalizedString currentLevelTitle)
		{
		}

		public void Clear()
		{
		}
	}
}
