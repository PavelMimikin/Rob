using System.Collections.Generic;
using Game.Battle.Target;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.Entities.Plot.LocationPlot.Unlock
{
	public class PlotUnlockBuilderView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public List<OrientedBoundingBoxData> GrassObbs { get; private set; }
	}
}
