using Core.Updater;
using UI;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class KeyboardRouletteDialogBetsInputTriggersUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly PointerButtonView _pointerSceneView;

		private readonly RouletteView _rouletteView;

		private readonly Camera _camera;

		private Vector2? _lastCursorPosition;

		public KeyboardRouletteDialogBetsInputTriggersUpdater(RouletteDialogModel dialogModel, PointerButtonView pointerSceneView, RouletteView rouletteView, Camera camera)
		{
		}

		public void Update()
		{
		}
	}
}
