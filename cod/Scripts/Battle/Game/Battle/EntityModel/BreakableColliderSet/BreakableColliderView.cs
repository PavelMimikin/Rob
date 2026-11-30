using Content.ContentWrappers;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	public class BreakableColliderView : MonoBehaviour, IComponentContent
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform SoundEmitter { get; private set; }

		[field: SerializeField]
		public MeshRenderer[] Renderers { get; private set; }

		[field: SerializeField]
		public Material IdleMaterial { get; private set; }

		[field: SerializeField]
		public Material BrokenMaterial { get; private set; }

		[field: SerializeField]
		public bool DisableRenderersWhenBreaking { get; private set; }

		[field: SerializeField]
		public Collider[] Colliders { get; private set; }

		public void SetBroken(bool value)
		{
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
