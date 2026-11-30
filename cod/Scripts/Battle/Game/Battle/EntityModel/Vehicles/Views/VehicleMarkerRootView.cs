using UnityEngine;

namespace Game.Battle.EntityModel.Vehicles.Views
{
	public class VehicleMarkerRootView : MonoBehaviour
	{
		[SerializeField]
		private Collider _collider;

		private float? _raySize;

		[field: SerializeField]
		public Transform Center { get; private set; }

		public Vector3 GetPosition()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
