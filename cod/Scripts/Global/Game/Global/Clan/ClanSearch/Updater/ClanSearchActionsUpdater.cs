using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;

namespace Game.Global.Clan.ClanSearch.Updater
{
	public class ClanSearchActionsUpdater : IUpdater
	{
		private const float _delay = 1f;

		private readonly ClanSearchDialogModel _dialogModel;

		private readonly ClanModel _clanModel;

		private readonly ClanSearchDialogView _dialogView;

		private readonly INow _now;

		private ClanSearchDialogView.ActionState _lastState;

		private float _delayCounter;

		private bool IsDelayActive
		{
			get
			{
				return false;
			}
		}

		public ClanSearchActionsUpdater(ClanSearchDialogModel dialogModel, ClanModel clanModel, ClanSearchDialogView dialogView, INow now)
		{
		}

		public void Update()
		{
		}

		private ClanSearchDialogView.ActionState GetState()
		{
			return ClanSearchDialogView.ActionState.Join;
		}
	}
}
