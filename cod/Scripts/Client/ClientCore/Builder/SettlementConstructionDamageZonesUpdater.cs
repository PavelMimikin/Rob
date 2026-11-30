using System;
using System.Collections.Generic;
using System.Numerics;
using ClientCore.Utils;
using Models.Models.DamageZone;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.References.DamageZone;

namespace ClientCore.Builder
{
	public class SettlementConstructionDamageZonesUpdater<TModel, TValue> : IClientUpdater where TModel : class where TValue : class
	{
		private readonly TModel _model;

		private readonly Vector3 _slotPosition;

		private readonly Quaternion _slotOrientation;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly Func<TModel, TValue> _getValueFunc;

		private readonly Func<TValue, IReadOnlyList<DamageZoneDescription>> _damageZonesFunc;

		private readonly IReadOnlyList<DamageZoneModel> _damageZones;

		private TValue _oldValue;

		private int _spotIndex;

		public SettlementConstructionDamageZonesUpdater(TModel model, Vector3 slotPosition, Quaternion slotOrientation, PlotSlotModel plotSlotModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, LocationPlotSpotsModel locationPlotSpotsModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList<DamageZoneDescription>> damageZonesFunc, IReadOnlyList<DamageZoneModel> damageZones)
		{
		}

		public void Update()
		{
		}

		private void Remove(TValue description)
		{
		}

		private void Add(TValue description)
		{
		}
	}
}
