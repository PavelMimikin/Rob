using UnityEngine;

namespace Game.Locations
{
	public class LocationLeavePointView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		private void OnDrawGizmosSelected()
		{
		}
	}
}
