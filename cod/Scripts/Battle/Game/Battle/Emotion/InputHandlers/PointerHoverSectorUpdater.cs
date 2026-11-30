using Core.Updater;
using Game.Battle.Emotion.Updaters;
using UI;
using UnityEngine;

namespace Game.Battle.Emotion.InputHandlers
{
	public class PointerHoverSectorUpdater : IUpdater
	{
		private readonly PointerHoverButtonView _backgroundView;

		private readonly SectorInputModel _sectorInputModel;

		private readonly bool _isFirstItemInCenter;

		private readonly bool _isClockwise;

		private readonly RectTransform _rect;

		private readonly float _sectorAngle;

		private readonly float _minDistanceSqr;

		private readonly float _maxDistanceSqr;

		private const float _fullCircle = 360f;

		public PointerHoverSectorUpdater(PointerHoverButtonView backgroundView, SectorInputModel sectorInputModel, float areaMinDistance, float areaMaxDistance, int sectorAmount, bool isFirstItemInCenter, bool isClockwise)
		{
		}

		public void Update()
		{
		}

		private Vector2 GetPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}
	}
}
