using Game.Battle.EntityModel.Plot.Builder;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot
{
	public class PlotView : MonoBehaviour
	{
		[SerializeField]
		public GameObject SpatialAudioParent;

		[SerializeField]
		public LocationPlotBuilderPanelView BuilderPanelView;
	}
}
