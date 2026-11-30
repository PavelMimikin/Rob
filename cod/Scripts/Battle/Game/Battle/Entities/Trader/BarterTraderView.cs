using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.Entities.Trader
{
	public class BarterTraderView : BaseEntityBarterView
	{
		[field: SerializeField]
		public Transform MarkerTransform { get; private set; }

		[field: SerializeField]
		public MapMarkerType MapMarkerType { get; private set; }

		[field: SerializeField]
		public BarterAnimationView BarterAnimationView { get; private set; }
	}
}
