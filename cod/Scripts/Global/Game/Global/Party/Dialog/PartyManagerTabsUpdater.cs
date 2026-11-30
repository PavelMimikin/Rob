using System.Collections.Generic;
using Core.Updater;
using Game.Shared.Models;
using Game.Steam;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerTabsUpdater : IUpdater
	{
		private readonly KeyboardMousePartyManagerDialogView _dialogView;

		private readonly PartyManagerDialogModel _dialogModel;

		private readonly List<IUpdater> _clickUpdaters;

		private PartyManagerTab? _partyManagerTab;

		public PartyManagerTabsUpdater(ISteamAdapter steamAdapter, GlobalUISoundModel uiSoundModel, PartyManagerDialogModel dialogModel, KeyboardMousePartyManagerDialogView dialogView)
		{
		}

		public void Update()
		{
		}
	}
}
