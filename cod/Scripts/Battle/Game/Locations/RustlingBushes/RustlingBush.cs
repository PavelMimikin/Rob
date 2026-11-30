using UnityEngine;

namespace Game.Locations.RustlingBushes
{
	[RequireComponent(typeof(Collider))]
	public class RustlingBush : MonoBehaviour
	{
		private int _spatialStructId;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
