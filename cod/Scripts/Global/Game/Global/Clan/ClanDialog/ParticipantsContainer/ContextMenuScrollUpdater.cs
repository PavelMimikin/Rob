using Core.Updater;
using UnityEngine.UI;

namespace Game.Global.Clan.ClanDialog.ParticipantsContainer
{
	public class ContextMenuScrollUpdater : IUpdater
	{
		private readonly ClanDialogModel _clanDialogModel;

		private readonly ScrollRect _scrollRect;

		private bool _wasScrolled;

		public ContextMenuScrollUpdater(ClanDialogModel clanDialogModel, ScrollRect scrollRect)
		{
		}

		public void Update()
		{
		}
	}
}
