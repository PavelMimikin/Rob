using Game.Battle.Markers.Views;
using Game.Global.Party;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.Markers.Markers3D.View
{
	public class VehicleMarker3DView : Marker3DView
	{
		[Space]
		[SerializeField]
		private TweenAnimation _bounceTweenAnimation;

		[SerializeField]
		private ColorPartyViewDescription _colorPartyViewDescription;

		[field: SerializeField]
		public MarkerIconView IconView { get; private set; }

		public void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		protected override void ResetContent()
		{
		}
	}
}
