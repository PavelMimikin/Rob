using Core.Updater;
using Framework.Core.Now;
using Game.Battle.EntityModel.Player;
using Game.Global.Party;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerInPartyStatusViewUpdater : IUpdater
	{
		private readonly KeyboardMemberPanelView _uiView;

		private readonly PartyModel _partyModel;

		private readonly INow _now;

		private bool _isInParty;

		public PlayerInPartyStatusViewUpdater(KeyboardMemberPanelView uiView, PartyModel partyModel, INow now)
		{
		}

		public void Update()
		{
		}

		private void SetSinglePlayer()
		{
		}

		private void UpdateLeader()
		{
		}

		private void UpdateColor()
		{
		}

		private void UpdateCheckStatus()
		{
		}
	}
}
