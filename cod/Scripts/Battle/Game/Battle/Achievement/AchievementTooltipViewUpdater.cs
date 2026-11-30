using Core.Updater;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.UI.Map;
using Game.Global.Ui;
using UnityEngine;

namespace Game.Battle.Achievement
{
	public class AchievementTooltipViewUpdater : IUpdater
	{
		private readonly AchievementsDialogModel _dialogModel;

		private readonly AchievementSticker[] _stickers;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly MapView _mapView;

		private readonly AchievementTooltipView _view;

		private readonly TooltipPositionSettings _positionSettings;

		private bool _isShown;

		private string _shownId;

		private Vector2 _shownScreenPosition;

		private Vector2 _shownSize;

		public AchievementTooltipViewUpdater(AchievementsDialogModel dialogModel, AchievementSticker[] stickers, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, MapView mapView, AchievementTooltipView view)
		{
		}

		public void Update()
		{
		}

		private void Show(AchievementSticker sticker)
		{
		}

		private void UpdatePosition()
		{
		}
	}
}
