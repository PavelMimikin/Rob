using UnityEngine;

namespace Game.Locations
{
	public class MapMeshView : MonoBehaviour
	{
		[field: SerializeField]
		public Camera Camera { get; private set; }

		[field: SerializeField]
		public GameObject MarkersContainer { get; private set; }

		[field: SerializeField]
		public Vector2 VisualMargin { get; private set; }

		[field: SerializeField]
		public Renderer[] Renderers { get; set; }

		private void Awake()
		{
		}
	}
}
