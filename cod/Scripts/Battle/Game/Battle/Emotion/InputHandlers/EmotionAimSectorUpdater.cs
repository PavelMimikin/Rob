using Core.Updater;
using Game.Battle.Emotion.Models;
using Game.Battle.Emotion.Updaters;

namespace Game.Battle.Emotion.InputHandlers
{
	public class EmotionAimSectorUpdater : IUpdater
	{
		private const float _fullCircle = 360f;

		private readonly EmotionAimModel _aimModel;

		private readonly SectorInputModel _sectorInputModel;

		private readonly bool _isFirstItemInCenter;

		private readonly bool _isClockwise;

		private readonly float _sectorAngle;

		private readonly float _deadZoneDistanceSqr;

		private readonly int _sectorAmount;

		public EmotionAimSectorUpdater(EmotionAimModel aimModel, SectorInputModel sectorInputModel, float deadZoneDistance, int sectorAmount, bool isFirstItemInCenter, bool isClockwise)
		{
		}

		public void Update()
		{
		}
	}
}
