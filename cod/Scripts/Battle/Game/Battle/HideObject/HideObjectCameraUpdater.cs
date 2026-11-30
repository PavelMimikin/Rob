using System.Collections.Generic;
using Cinemachine;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Locations;
using Models.Models.BattleCharacter;
using Models.References.HideObject;
using Models.References.Location;

namespace Game.Battle.HideObject
{
	public class HideObjectCameraUpdater : IUpdater
	{
		private readonly CinemachineVirtualCamera _hideCamera;

		private readonly BattleCharacterModel _serverModel;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly LocationDescription _location;

		private readonly Dictionary<int, HideObjectView> _locationHideObjects;

		private LocationHideObjectDescription _lastHideObject;

		public HideObjectCameraUpdater(LocationScreenViewModel locationScreenViewModel, CinemachineVirtualCamera hideCamera, BattleCharacterModel serverModel, PlayerRotationInputModel rotationInputModel, LocationDescription location)
		{
		}

		public void Update()
		{
		}
	}
}
