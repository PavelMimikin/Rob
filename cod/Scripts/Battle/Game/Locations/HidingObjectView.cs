using UnityEngine;

namespace Game.Locations
{
	[RequireComponent(typeof(Collider))]
	public class HidingObjectView : MonoBehaviour
	{
		private int _spatialStructId;

		[field: SerializeField]
		public bool RequiresCrouch { get; private set; }

		[field: SerializeField]
		public bool ProvidesOutsideVision { get; private set; }

		[field: SerializeField]
		public bool IsDynamic { get; private set; }

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}
	}
}
