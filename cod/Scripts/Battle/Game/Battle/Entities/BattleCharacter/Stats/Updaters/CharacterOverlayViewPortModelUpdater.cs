using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Stats.Updaters
{
	public class CharacterOverlayViewPortModelUpdater : IUpdater
	{
		private const float BOUNDS_TOLERANCE = 0.01f;

		private readonly Camera _camera;

		private readonly RectTransform _rectCanvas;

		private readonly RectTransform _parentContainer;

		private readonly IRegisterDisposable _registerDisposable;

		private readonly OverlayModel _overlayModel;

		public CharacterOverlayViewPortModelUpdater(Camera camera, RectTransform rectCanvas, RectTransform parentContainer, OverlayModel overlayModel)
		{
		}

		public void Update()
		{
		}

		private CharacterOverlayStatView.VisibleState GetVisibleState(CharacterStatus status, Vector3 position, bool isShowInBorder, out bool inScreen, out Vector2 anchoredPosition)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			inScreen = default(bool);
			anchoredPosition = default(Vector2);
			return CharacterOverlayStatView.VisibleState.Default;
		}
	}
}
