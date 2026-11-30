using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Locations
{
	public class HideObjectView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public TweenGroup HideAnimation { get; private set; }

		[field: SerializeField]
		public TweenGroup GetOutAnimation { get; private set; }

		[field: SerializeField]
		public Transform CameraPoint { get; private set; }
	}
}
