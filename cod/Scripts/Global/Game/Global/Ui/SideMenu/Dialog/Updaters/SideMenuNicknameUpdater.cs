using Core.Updater;
using UI;

namespace Game.Global.UI.SideMenu.Dialog.Updaters
{
	public class SideMenuNicknameUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly TextLabel<string, string> _nickname;

		private string _tag;

		private string _name;

		public SideMenuNicknameUpdater(GlobalModel globalModel, TextLabel<string, string> nickname)
		{
		}

		public void Update()
		{
		}
	}
}
