using System;
using System.Collections.Generic;
using Core.Updater;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Colliders;

namespace Game.Battle.Entities.Plot.Builder
{
	public class BuilderConstructionBlockingCollidersUpdater<TModel, TValue> : IUpdater where TModel : class where TValue : class
	{
		private readonly PlotSlotModel _plotSlotModel;

		private readonly IPrimitiveModel<bool> _blockingColliderFlagModel;

		private readonly TModel _model;

		private readonly Func<TModel, TValue> _getValueFunc;

		private readonly Func<TValue, BoxColliderDescription[]> _blockingCollidersFunc;

		private readonly PlotConstructionSlotDescription _plotConstructionSlotDescription;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private bool _isBlockingColliderActive;

		private int _spotIndex;

		private bool _hasOwner;

		private TValue _oldDescription;

		private readonly List<PhysicsBodyId> _bodies;

		public BuilderConstructionBlockingCollidersUpdater(PlotSlotModel plotSlotModel, IPrimitiveModel<bool> blockingColliderFlagModel, TModel model, Func<TModel, TValue> getValueFunc, Func<TValue, BoxColliderDescription[]> blockingCollidersFunc, PlotConstructionSlotDescription plotConstructionSlotDescription, PhysicsSceneModel physicsSceneModel, LocationPlotSpotsModel locationPlotSpotsModel)
		{
		}

		public void Update()
		{
		}

		private void AddBlockingCollider(TValue description)
		{
		}

		private void RemoveBlockingCollider()
		{
		}
	}
}
