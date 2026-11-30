using Core.Updater;
using Game.Battle.EntityModel.Player.Shoot;
using Game.Battle.Equipment.Weapon;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.UiUpdater
{
	public class BlockedShotUiUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ShotBlockedModel _shotBlockedModel;

		private readonly Camera _camera;

		private readonly RectTransform _rectCanvas;

		private readonly RectTransform _parent;

		private readonly Image _blockedShotMarker;

		private readonly RectTransform _rect;

		private readonly float _alphaChangeSpeed;

		private readonly float _positionChangeSpeed;

		private readonly Vector2 _defaultPosition;

		private readonly WeaponViewDescriptions _weaponViewDescriptions;

		private Vector2 _currentPosition;

		private float _alpha;

		private bool _isVisible;

		public BlockedShotUiUpdater(BattleModel battleModel, WeaponViewDescriptions weaponViewDescriptions, Camera camera, RectTransform rectCanvas, Image blockedShotMarker)
		{
		}

		public void Update()
		{
		}

		private void UpdateView()
		{
		}
	}
}
