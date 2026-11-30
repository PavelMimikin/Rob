using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PhysicsScene;
using Models.Models.PlotSlot;
using Models.References.Builder;
using Models.Utils.Data.Colliders;

namespace ClientCore.Builder
{
	public class PlotCollidersUpdater : IClientUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private readonly PlotGradeDescription _grade;

		private readonly CollidersIdData _collidersIdData;

		private bool _hasOwner;

		private int _spotIndex;

		public PlotCollidersUpdater(PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel)
		{
		}

		public void Update()
		{
		}

		private void AddPlotColliders()
		{
		}

		private void RemovePlotColliders()
		{
		}
	}
}
