using Game.Battle.Markers.Views;
using UnityEngine;

namespace Game.Battle.Markers.Markers3D.View
{
	public class TimerMarker3DView : Marker3DView
	{
		[field: SerializeField]
		public MarkerIconView IconView { get; private set; }

		[field: SerializeField]
		public MarkerTimerView TimerView { get; private set; }

		protected override void ResetContent()
		{
		}
	}
}
