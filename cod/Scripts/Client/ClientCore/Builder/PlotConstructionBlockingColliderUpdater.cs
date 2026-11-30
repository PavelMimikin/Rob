using System.Collections.Generic;
using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;

namespace ClientCore.Builder
{
	public class PlotConstructionBlockingColliderUpdater : IClientUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private bool _isBlockingColliderActive;

		private bool _isLocked;

		private int _spotIndex;

		private bool _hasOwner;

		private readonly List<PhysicsBodyId> _blockingBodyIds;

		public PlotConstructionBlockingColliderUpdater(PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel)
		{
		}

		public void Update()
		{
		}

		private void AddBlockingCollider(PlotSchemeDescription plotSchemeDescription)
		{
		}

		private void RemoveBlockingCollider()
		{
		}
	}
}
