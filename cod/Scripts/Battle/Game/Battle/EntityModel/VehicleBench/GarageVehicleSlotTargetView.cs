using Game.Battle.Target;
using Game.Targets;
using UnityEngine;

namespace Game.Battle.EntityModel.VehicleBench
{
	public class GarageVehicleSlotTargetView : MonoBehaviour
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform Container { get; private set; }

		public ITargetObject RegisterAndGetTargetObject(Collider collider, Transform hintPosition, int entityId)
		{
			return null;
		}

		public ITargetObject RegisterAndGetTargetObject(Collider collider, TargetObjectView hintSource, int entityId)
		{
			return null;
		}

		public void Unregister()
		{
		}
	}
}
