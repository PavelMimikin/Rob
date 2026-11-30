using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Battle.Entities.Player.Debug;
using Models.Models.CargoOpenWorkbench;
using Models.Models.DescriptionModel;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.WorldEntities;
using Models.References.Location;
using Models.References.Plot;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugEntityIdUpdater : IUpdater
	{
		private readonly LocationDescription _location;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly DebugEntityIdView _view;

		private readonly Camera _camera;

		private readonly DebugEntityLabelBoard _board;

		[TupleElementNames(new string[] { "name", "contains" })]
		private readonly ValueTuple<string, Func<int, bool>>[] _interactTypeNames;

		private bool _canUpdate;

		public DebugEntityIdUpdater(LocationDescription location, IBattleEntitiesModel battleEntitiesModel, WorldEntitiesModel worldEntitiesModel, BattleScreenView battleScreenView)
		{
		}

		private void OnDrawGizmos()
		{
		}

		private void DrawEntities()
		{
		}

		private void DrawLabels()
		{
		}

		private void InteractEntities()
		{
		}

		private string ResolveInteractTypeName(int entityId)
		{
			return null;
		}

		private void MoneyWorkbenches()
		{
		}

		private void AccessEntities()
		{
		}

		private void CargoOpenWorkbenches()
		{
		}

		private void CargoOpenWorkbench(CargoOpenWorkbenchModel cargoOpenWorkbenchModel)
		{
		}

		private void MoneyWorkbench(IMoneyWorkbenchModel moneyWorkbenchModel)
		{
		}

		private void Vehicles()
		{
		}

		private void PlotVehicles()
		{
		}

		private void PlotVehicleGarages()
		{
		}

		private void DrawPlotVehicleGarage<T>(string title, DescriptionModel<LocationGarageDescription<T>> descriptionModel)
		{
		}

		private void FurnitureLoots()
		{
		}

		private void Storages()
		{
		}

		private void PlotContainers()
		{
		}

		private void VehicleSpawners()
		{
		}

		public void Update()
		{
		}

		private DebugEntityLabel Begin(DebugEntityLabelCategory category, string title, Vector3 position)
		{
			return null;
		}

		private bool CheckDistanceToCharacter(Vector3 targetPosition)
		{
			return false;
		}
	}
}
