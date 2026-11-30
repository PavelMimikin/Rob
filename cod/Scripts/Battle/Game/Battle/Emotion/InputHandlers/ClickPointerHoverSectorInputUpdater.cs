using Core.Updater;
using Game.Battle.Emotion.Updaters;
using Game.Global;
using UI;
using UnityEngine.InputSystem;

namespace Game.Battle.Emotion.InputHandlers
{
	public class ClickPointerHoverSectorInputUpdater : IUpdater
	{
		private readonly PointerHoverButtonView _pointerHoverButtonView;

		private readonly SectorInputModel _sectorInputModel;

		private readonly ActionInputsUpdater _updater;

		public ClickPointerHoverSectorInputUpdater(PointerHoverButtonView pointerHoverButtonView, SectorInputModel sectorInputModel, InputAction[] inputActions = null)
		{
		}

		public void Update()
		{
		}

		private void Select(int index)
		{
		}
	}
}
