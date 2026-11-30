using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global.Clan.ClanDialog.Updater
{
	public class EditClanInputActiveUpdater : IUpdater
	{
		private readonly TabData<ClanTabs> _tabs;

		private readonly ClanTabs _activeWithTab;

		private readonly InputAction _editAction;

		private bool _isVisible;

		public EditClanInputActiveUpdater(TabData<ClanTabs> tabs, ClanTabs activeWithTab, InputAction editAction)
		{
		}

		public void Update()
		{
		}

		private void SetVisible(bool isVisible)
		{
		}
	}
}
