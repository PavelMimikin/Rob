using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using Game.Global.SkinCenter;
using Game.Global.UI.Map;
using UI;

namespace Game.Battle.Achievement
{
	public class AchievementsDialogInputUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly AchievementsDialogModel _dialogModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly MapView _mapView;

		private readonly AchievementSticker[] _stickers;

		private readonly List<IUpdater> _updaters;

		private float _wasZoom;

		public AchievementsDialogInputUpdater(GlobalModel globalModel, AchievementsDialogModel dialogModel, SkinCenterModel skinCenterModel, AchievementsDialogView view, AchievementSticker[] stickers, InputActions inputActions)
		{
		}

		public void Update()
		{
		}

		private void ClearSelectionOnMapMove()
		{
		}

		private void CloseDialog()
		{
		}

		private void OpenSkinCenter()
		{
		}

		private void Select(string id, PointerButtonView button)
		{
		}

		private void ClearSelection(PointerButtonView button)
		{
		}
	}
}
