using Core.Updater;
using Models.Models.ClanBattlePhase;
using UI;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleLeaveBattleButtonUpdater : IUpdater
	{
		private readonly ClickButtonView _leaveButton;

		private readonly ClanBattlePhaseModel _phaseModel;

		public ClanBattleLeaveBattleButtonUpdater(ClickButtonView leaveButton, ClanBattlePhaseModel phaseModel)
		{
		}

		public void Update()
		{
		}
	}
}
