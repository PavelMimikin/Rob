using Core.Updater;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogSelectedCardUpdater : IUpdater
	{
		private readonly ClanSearchDialogModel _dialogModel;

		private readonly ClanSearchDialogView _dialogView;

		private string _needSelectClanId;

		private bool _cardHided;

		public ClanSearchDialogSelectedCardUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView)
		{
		}

		public void Update()
		{
		}
	}
}
