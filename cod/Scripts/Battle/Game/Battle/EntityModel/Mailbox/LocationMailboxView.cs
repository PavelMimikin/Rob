using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.Mailbox
{
	public class LocationMailboxView : MonoBehaviour
	{
		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }
	}
}
