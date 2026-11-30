using Game.Battle.Target;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.EntityModel.FirstAidCabinet
{
	public class FirstAidCabinetView : MonoBehaviour, IRoomCulledView
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}
	}
}
