using Game.Battle.Target;
using Game.Locations;
using Game.Targets;
using UnityEngine;

namespace Game.Battle.EntityModel.Cargo
{
	public class CargoSlotView : MonoBehaviour, IRoomCulledView
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform Container { get; private set; }

		public ITargetObject RegisterCargoAndGetTargetObject(CargoView cargo, int entityId)
		{
			return null;
		}

		public void SetRoomCulled(bool value)
		{
		}

		public void UnregisterCargo()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
