using Content.ContentWrappers;
using UnityEngine;

namespace Game.Battle.EntityModel.Cargo
{
	public class CargoView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public Transform HintPosition { get; private set; }

		[field: SerializeField]
		public Transform BreakVfxParent { get; private set; }

		[field: SerializeField]
		public GameObject BreakVfxDecal { get; private set; }

		[field: SerializeField]
		public MeshRenderer[] BreakVfxRenderers { get; private set; }

		[field: SerializeField]
		public Transform TimerParent { get; private set; }

		[field: SerializeField]
		public GameObject View { get; private set; }

		public void SetVisibleView(bool visible)
		{
		}

		public void SetLocalPosition(Vector3 position, Quaternion orientation)
		{
		}

		public void SetCameraCollisionsEnabled(bool value)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
