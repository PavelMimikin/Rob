using Core.Updater;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Entities.FurnitureLoot
{
	public class FurnitureLootPositionViewUpdater : IUpdater
	{
		private readonly IPositionModel _positionModel;

		private readonly FurnitureLootView _view;

		private Vector3 _position;

		public FurnitureLootPositionViewUpdater(IPositionModel positionModel, FurnitureLootView view)
		{
		}

		public void Update()
		{
		}
	}
}
