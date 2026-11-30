using Core.Updater;
using Framework.Core.Now;
using Game.Battle.ClanBattle;
using Game.Battle.Ui.HUD;
using Models.Models.ClanBattle;
using Models.References;
using Models.References.ClanBattle;
using UnityEngine.Localization;

namespace Game.Battle.UiUpdater
{
	public class ClanBattleQuestPanelUpdater : IUpdater
	{
		private const long _criticalTime = 300000L;

		private const long _minShowTime = 2000L;

		private readonly ClanBattleQuestPanelView _view;

		private readonly BattleModeDescription _battleMode;

		private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel;

		private readonly ClanBattleModel _clanBattleModel;

		private readonly INow _now;

		private readonly ClanBattleViewDescription _clanBattleViewDescription;

		private bool _isAttacker;

		private long _milliseconds;

		private ClanBattleQuestPanelView.PhaseState _phaseState;

		private LocalizedString _phaseLocalizeString;

		private bool _isChange;

		private long _lastChangePhase;

		public ClanBattleQuestPanelUpdater(ClanBattleQuestPanelView view, BattleModeDescription battleMode, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, ClanBattleModel clanBattleModel, INow now, ClanBattleViewDescription clanBattleViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateData()
		{
		}

		private void UpdateView()
		{
		}

		private ClanBattleQuestPanelView.TypeState GetTypeState(bool isAttacker, ClanBattleQuestPanelView.PhaseState phaseState)
		{
			return ClanBattleQuestPanelView.TypeState.Attacker;
		}

		private ClanBattleQuestPanelView.PhaseState GetPhaseState(ClanBattlePhaseDescription phase, long milliseconds)
		{
			return ClanBattleQuestPanelView.PhaseState.Preparation;
		}
	}
}
