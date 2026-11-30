using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Models.Models.BreachStateEntity;
using UnityEngine;

namespace Game.Battle.Entities.KinematicObject.Updaters
{
	public class BreachMarker3DUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly Markers3DModel _markers3DModel;

		private readonly BreachStateEntityModel _breachModel;

		private readonly HashSet<Collider> _viewColliders;

		private readonly Transform _parent;

		private readonly bool _isVehicle;

		private Marker3DBreachModel _breachMarkerModel;

		private bool _isActive;

		public BreachMarker3DUpdater(BattleModel battleModel, BreachStateEntityModel breachModel, HashSet<Collider> viewColliders, Transform parent, bool isVehicle, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void CreateMarker()
		{
		}

		private void RemoveMarker()
		{
		}
	}
}
