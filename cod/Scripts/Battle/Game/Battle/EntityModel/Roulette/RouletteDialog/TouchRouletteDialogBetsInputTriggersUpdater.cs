using Core.Updater;
using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class TouchRouletteDialogBetsInputTriggersUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly PointerButtonView _pointerSceneView;

		private readonly RouletteView _rouletteView;

		private readonly Camera _camera;

		private readonly RouletteViewDescriptions _rouletteViewDescriptions;

		private bool _lastTouchIsTriggered;

		public TouchRouletteDialogBetsInputTriggersUpdater(RouletteDialogModel dialogModel, PointerButtonView pointerSceneView, RouletteView rouletteView, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}

		private void UpdateHover()
		{
		}

		private void UpdateClick()
		{
		}
	}
}
