using System.Collections.Generic;
using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;

namespace Game.Battle.EntityModel.Vehicles.Views
{
	public class VehicleEntityView : MonoBehaviour
	{
		[SerializeField]
		public Collider[] _colliders;

		[Header("Doors")]
		[SerializeField]
		public TweenAnimation[] doorsAnim;

		[SerializeField]
		public TweenGroup _trunkAnimation;

		[Header("Upgrades")]
		[SerializeField]
		public Renderer[] _insideHoodRenderers;

		[SerializeField]
		public TweenGroup _hoodAnimation;

		public bool _isTrunkOpened;

		public bool _isHoodOpened;

		public HashSet<Collider> Colliders;

		private UnityRaycastTargetObject _trunkTarget;

		private UnityRaycastTargetObject _hoodTarget;

		private UnityRaycastTargetObject _underTarget;

		[field: Header("Colliders")]
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Collider Collider { get; private set; }

		[field: SerializeField]
		public Collider TrunkCollider { get; private set; }

		[field: SerializeField]
		public Collider HoodCollider { get; private set; }

		[field: SerializeField]
		public Collider UnderCarriageCollider { get; private set; }

		[field: Header("Common")]
		[field: SerializeField]
		public VehicleMarkerRootView MarkerRoot { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: Header("Trunk")]
		[field: SerializeField]
		public TargetObjectView TrunkTargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform TrunkMarkerParent { get; private set; }

		[field: SerializeField]
		public TargetObjectView HoodTargetObjectView { get; private set; }

		[field: SerializeField]
		public TargetObjectView UndercarriageTargetObjectView { get; private set; }

		public bool IsHoodAnimationPlaying
		{
			get
			{
				return false;
			}
		}

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public bool HasHood
		{
			get
			{
				return false;
			}
		}

		public bool HasUndercarriage
		{
			get
			{
				return false;
			}
		}

		private void Awake()
		{
		}

		public void SetCameraCollisionActive(bool isActive)
		{
		}

		public void PlayAnimDoor(int index)
		{
		}

		public void SetHoodAnimationProgress(bool isHoodOpened, float progress)
		{
		}

		public void SetHoodOpened(bool isHoodOpened)
		{
		}

		public void SetEnableInsideHoodRenderers(bool enable)
		{
		}

		public void SetTrunkAnimationProgress(bool isTrunkOpened, float progress)
		{
		}

		public void SetTrunkOpened(bool isTrunkOpened)
		{
		}
	}
}
