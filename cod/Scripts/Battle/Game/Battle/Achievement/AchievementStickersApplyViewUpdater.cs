using System.Collections.Generic;
using Core.Updater;
using Game.Global.Achievement;
using Game.Global.PlayerPrefsFile;
using Game.Global.Ui.Map;
using Models.Models.PlayerBattle;

namespace Game.Battle.Achievement
{
	public class AchievementStickersApplyViewUpdater : IUpdater
	{
		private readonly PlayerBattleModel _playerBattleModel;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly AchievementsDialogModel _dialogModel;

		private readonly AchievementViewDescriptions _viewDescriptions;

		private readonly AchievementSticker[] _stickers;

		private readonly bool[] _isQueued;

		private readonly Queue<int> _applyQueue;

		private AchievementStickerView _applying;

		private ZoomAndMoveToTargetMapAction _focusAction;

		private int _focusIndex;

		private bool _wasFocusCompleted;

		private float _delayLeft;

		public AchievementStickersApplyViewUpdater(PlayerBattleModel playerBattleModel, PlayerPrefsModel playerPrefsModel, AchievementsDialogModel dialogModel, AchievementViewDescriptions viewDescriptions, AchievementSticker[] stickers)
		{
		}

		public void Update()
		{
		}

		private void UpdateQueue()
		{
		}

		private void StartFocus(int index)
		{
		}

		private void UpdateFocus()
		{
		}

		private void PlayApply(int index)
		{
		}

		private ZoomAndMoveToTargetMapAction CreateFocusAction(int index)
		{
			return null;
		}

		private void EnqueueUnrevealed()
		{
		}
	}
}
