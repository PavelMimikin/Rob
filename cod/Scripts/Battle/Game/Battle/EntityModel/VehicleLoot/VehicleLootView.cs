using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleLoot
{
	public class VehicleLootView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform TimerParent { get; private set; }

		public void SetPosition(Vector3 position, Quaternion orientation)
		{
		}
	}
}
