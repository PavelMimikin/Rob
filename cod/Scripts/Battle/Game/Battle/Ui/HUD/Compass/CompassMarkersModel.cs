using System.Collections.Generic;

namespace Game.Battle.Ui.HUD.Compass
{
	public class CompassMarkersModel
	{
		private readonly HashSet<CompassMarkerModel> _markers;

		private readonly HashSet<CompassMarkerModel> _addedMarkers;

		private readonly HashSet<CompassMarkerModel> _removedMarkers;

		public HashSet<CompassMarkerModel> Markers
		{
			get
			{
				return null;
			}
		}

		public HashSet<CompassMarkerModel> AddedMarkers
		{
			get
			{
				return null;
			}
		}

		public HashSet<CompassMarkerModel> RemovedMarkers
		{
			get
			{
				return null;
			}
		}

		public void AddMarker(CompassMarkerModel marker)
		{
		}

		public void RemoveMarker(CompassMarkerModel marker)
		{
		}

		public void ClearMarkers()
		{
		}
	}
}
