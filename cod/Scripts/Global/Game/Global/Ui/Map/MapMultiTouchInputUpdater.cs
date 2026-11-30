using Core.Updater;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Map
{
	public class MapMultiTouchInputUpdater : IUpdater
	{
		private readonly MapModel _mapModel;

		private readonly MapView _mapView;

		private readonly InputAction _touchFirstPosition;

		private readonly InputAction _touchSecondPosition;

		private readonly InputAction _secondContactPress;

		private readonly InputAction _secondContactRelease;

		private bool _isZoomed;

		private float _oldLen;

		private Vector2 _normalizedPosition;

		private Vector2 _touchCenterPosition;

		private const float _eps = 0.01f;

		public MapMultiTouchInputUpdater(InputActions.BattleActions inputActionsBattle, MapModel mapModel, MapView mapView)
		{
		}

		public void Update()
		{
		}

		private void StopZoom()
		{
		}

		private Vector2 GetTouchCenterPosition(Vector2 firstPosition, Vector2 secondPosition)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
