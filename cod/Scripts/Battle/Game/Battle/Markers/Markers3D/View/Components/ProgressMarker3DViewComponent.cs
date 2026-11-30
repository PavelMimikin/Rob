using Game.Battle.Markers.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Markers.Markers3D.View.Components
{
	public class ProgressMarker3DViewComponent : MarkerProgressView
	{
		[SerializeField]
		private Image _progressBar;

		public override void SetProgress(float value)
		{
		}

		public override void SetColor(Color value)
		{
		}
	}
}
