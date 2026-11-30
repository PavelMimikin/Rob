using System;
using System.Numerics;
using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.References.Colliders;
using Models.Utils.Data.Colliders;

namespace ClientCore.Builder
{
	public class SettlementConstructionCollidersUpdater<TModel, TValue> : IClientUpdater where TModel : class where TValue : class
	{
		private readonly TModel _model;

		private readonly Vector3 _slotPosition;

		private readonly Quaternion _slotOrientation;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly Func<TModel, TValue> _getValueFunc;

		private readonly Func<TValue, CollidersDescription> _collidersFunc;

		private readonly CollidersIdData _collidersIdData;

		private TValue _oldValue;

		private int _spotIndex;

		public SettlementConstructionCollidersUpdater(TModel model, Vector3 slotPosition, Quaternion slotOrientation, PlotSlotModel plotSlotModel, PhysicsSceneModel physicsSceneModel, LocationPlotSpotsModel locationPlotSpotsModel, Func<TModel, TValue> getValueFunc, Func<TValue, CollidersDescription> collidersFunc, CollidersIdData collidersIdData)
		{
		}

		public void Update()
		{
		}

		private void Remove()
		{
		}

		private void Add(TValue description)
		{
		}
	}
}
