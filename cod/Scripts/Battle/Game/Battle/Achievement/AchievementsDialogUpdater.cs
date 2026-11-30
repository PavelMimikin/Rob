using Core;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global;
using Game.Global.Reputation;
using Game.Global.Sounds;
using Game.Global.UI.SkinCenter;
using Inputs;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementsDialogUpdater : IUpdater
	{
		private readonly AchievementsDialogModel _dialogModel;

		private readonly SkinCenterDialogModel _skinCenterDialogModel;

		private readonly ReputationDialogModel _reputationDialogModel;

		private readonly BattleCharacterModel _playerModel;

		private readonly AchievementsDialogView _view;

		private readonly IUpdater[] _updaters;

		private bool _isCovered;

		public AchievementsDialogUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, Transform parent, UpdaterPool updaterPool, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateCovered()
		{
		}

		private bool IsReturnBlocked()
		{
			return false;
		}

		private static UISoundEventView[] GetStickerSoundViews(AchievementSticker[] stickers)
		{
			return null;
		}
	}
}
