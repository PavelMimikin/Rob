using Game.Battle.Target;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.Entities.Building.Views
{
	public class LootObjectView : MonoBehaviour, IRoomCulledView
	{
		private bool _isTaken;

		private bool _isRoomCulled;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public bool IsVisibleOutOfReplication { get; private set; }

		public void SetPosition(Vector3 position)
		{
		}

		public void SetRotation(Quaternion rotation)
		{
		}

		public void SetTaken(bool value)
		{
		}

		public void SetRoomCulled(bool value)
		{
		}

		private void UpdateActive()
		{
		}
	}
}
