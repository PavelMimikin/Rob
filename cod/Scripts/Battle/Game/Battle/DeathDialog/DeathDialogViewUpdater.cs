using Core.Updater;
using Framework.Core.Now;
using Game.Global.Chat.BlackList;
using UnityEngine.Localization;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogViewUpdater : IUpdater
	{
		private readonly DeathScreenView _view;

		private readonly INow _now;

		private readonly BattleModel _battleModel;

		private readonly BlackListModel _blackListModel;

		private readonly DeathScreenModel _model;

		private readonly LocalizedString[] _buttonTitles;

		public DeathDialogViewUpdater(DeathScreenView view, BattleModel battleModel, BlackListModel blackListModel)
		{
		}

		public void Update()
		{
		}
	}
}
