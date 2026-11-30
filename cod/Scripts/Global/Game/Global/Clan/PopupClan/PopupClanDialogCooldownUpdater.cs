using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Models.Models.Coins;

namespace Game.Global.Clan.PopupClan
{
	public class PopupClanDialogCooldownUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly PopupClanDialogView _dialogView;

		private readonly INow _now;

		private readonly CoinsAccessModel _coinsAccessModel;

		private bool? _isCreateCooldownOver;

		private bool? _isCreateActive;

		private bool? _isJoinActive;

		public PopupClanDialogCooldownUpdater(ClanModel clanModel, PopupClanDialogView dialogView, INow now, CoinsAccessModel coinsAccessModel)
		{
		}

		public void Update()
		{
		}

		private bool CheckConditions()
		{
			return false;
		}
	}
}
