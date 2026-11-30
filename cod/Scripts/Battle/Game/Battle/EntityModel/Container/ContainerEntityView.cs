using Game.Locations;
using UnityEngine;

namespace Game.Battle.EntityModel.Container
{
	public class ContainerEntityView : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _overlayPosition;

		[field: SerializeField]
		public ContainerAnimationView AnimationView { get; private set; }

		[field: SerializeField]
		public Transform DrillParent { get; private set; }

		public Vector3 OverlayPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}
	}
}
