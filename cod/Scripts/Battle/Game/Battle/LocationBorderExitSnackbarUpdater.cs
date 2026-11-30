using Core.Updater;
using Game.Locations;
using Models.Models.PositionModel;
using Models.References.Location;

namespace Game.Battle
{
	public class LocationBorderExitSnackbarUpdater : IUpdater
	{
		private const float _minCoordinate = 0f;

		private readonly LocationBorderExitSnackbarView _locationBorderExitSnackbarView;

		private readonly ExitZoneViewDescriptions _exitZoneViewDescriptions;

		private readonly IPositionModel _playerPositionModel;

		private readonly float _rightBorderCoordinate;

		private readonly float _leftBorderCoordinate;

		private readonly float _topBorderCoordinate;

		private readonly float _botBorderCoordinate;

		private bool _isVisible;

		public LocationBorderExitSnackbarUpdater(LocationBorderExitDescription locationBorderExitDescription, IPositionModel playerPositionModel, ExitZoneViewDescriptions exitZoneViewDescriptions, LocationBorderExitSnackbarView locationBorderExitSnackbarView)
		{
		}

		public void Update()
		{
		}

		private float GetMinDistanceToBorder()
		{
			return 0f;
		}

		private bool GetIsVisible(float minDistance)
		{
			return false;
		}
	}
}
