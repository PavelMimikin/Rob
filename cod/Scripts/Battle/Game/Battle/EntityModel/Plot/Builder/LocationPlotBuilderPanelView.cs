using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class LocationPlotBuilderPanelView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
