using Game.Battle.Markers.Markers3D.Models;
using Game.Battle.Markers.Markers3D.View.Components;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers.Markers3D.View
{
	public class IconBlockRaidMarker3DView : Marker3DView
	{
		[SerializeField]
		private StateGroup _markerState;

		[SerializeField]
		private TimerMarker3DViewComponent _raidedTimer;

		[SerializeField]
		private TimerMarker3DViewComponent _unRaidedTimer;

		public void SetMarkerState(Marker3DBlockRaidModel.RaidMarkerType markerType, long timerTs = 0L)
		{
		}

		protected override void ResetContent()
		{
		}
	}
}
