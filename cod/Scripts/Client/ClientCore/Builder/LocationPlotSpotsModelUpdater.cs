using ClientCore.Utils;
using Models.Models.LocationPlotSpots;
using Models.Models.PlotSlot;

namespace ClientCore.Builder
{
	public class LocationPlotSpotsModelUpdater : IClientUpdater
	{
		private readonly PlotSlotModel _plotSlotModel;

		private readonly LocationPlotSpotsModel _locationPlotSpotsModel;

		private bool _contains;

		private int _spotIndex;

		private bool _isLocked;

		private int _lockedSpotIndex;

		public LocationPlotSpotsModelUpdater(PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateSlotSpot()
		{
		}

		private void UpdateSlotLockedArea()
		{
		}
	}
}
