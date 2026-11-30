using Core.Updater;
using Game.Battle.Entities.BuildingLoot;
using Models.Models.PositionModel;
using UnityEngine;

namespace Game.Battle.Entities.PlotLoot
{
	public class PlotLootPositionViewUpdater : IUpdater
	{
		private readonly IPositionModel _positionModel;

		private readonly BuildingLootView _view;

		private Vector3 _position;

		public PlotLootPositionViewUpdater(IPositionModel positionModel, BuildingLootView view)
		{
		}

		public void Update()
		{
		}
	}
}
