using UnityEngine;

namespace Game.Battle.Map
{
	public class MinimapView : MonoBehaviour
	{
		[field: SerializeField]
		public RectTransform MapRectTransform { get; private set; }

		[field: SerializeField]
		public float Zoom { get; private set; }

		[field: SerializeField]
		public float ZoomVehicle { get; private set; }

		[field: SerializeField]
		public float ZoomSpeed { get; private set; }
	}
}
