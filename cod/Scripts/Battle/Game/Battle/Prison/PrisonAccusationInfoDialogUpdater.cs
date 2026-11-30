using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Prison;
using UI;

namespace Game.Battle.Prison
{
	public class PrisonAccusationInfoDialogUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly PrisonAccusationDialogModel _dialogModel;

		private readonly PrisonAccusationDocumentView _dialogView;

		private readonly PrisonImprisonmentView _imprisonmentView;

		private int _dailyEarnedYears;

		private readonly int _debtBonusYears;

		private readonly bool _hasDebtBonus;

		public PrisonAccusationInfoDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, PrisonAccusationDialogModel dialogModel, PrisonAccusationView dialogView)
		{
		}

		private void DefineDialogView()
		{
		}

		private static Text<int> GetTermLimitHint(PrisonLocalization localization, int requestedYears, int currentYears)
		{
			return null;
		}

		public void Update()
		{
		}

		private void UpdateTerm(int dailyEarnedYears)
		{
		}
	}
}
