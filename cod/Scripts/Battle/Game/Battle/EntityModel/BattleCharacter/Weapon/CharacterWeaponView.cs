using Content.ContentWrappers;
using Game.Global;
using Game.Global.SkinCenter.View;
using IK;
using Models.References;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.BattleCharacter.Weapon
{
	public class CharacterWeaponView : MonoBehaviour, IComponentContent
	{
		public enum OpticsState
		{
			Hip = 0,
			Aimed = 1
		}

		private StateTransformInfo _cachedArmedState;

		private StateTransformInfo _cachedAimingState;

		[field: SerializeField]
		public Transform Muzzle { get; private set; }

		[field: SerializeField]
		public Transform Extractor { get; private set; }

		[field: SerializeField]
		public Transform LeftHand { get; private set; }

		[field: SerializeField]
		public bool HasMagazine { get; private set; }

		[field: SerializeField]
		public Transform Magazine { get; private set; }

		[field: SerializeField]
		public RendersVisibleView RendersVisibleView { get; private set; }

		[field: SerializeField]
		public BoxCollider BoxCollider { get; private set; }

		[field: SerializeField]
		[field: Space]
		private StateElementBase FirstPersonOpticsState { get; set; }

		[field: SerializeField]
		public RecoilAnimationData RecoilAnimationData { get; private set; }

		[field: SerializeField]
		public AnimationIKView ShotAnimation { get; private set; }

		[field: SerializeField]
		public AnimationIKView ReloadAnimation { get; private set; }

		[field: SerializeField]
		public DiscardTransformView DiscardTransformView { get; private set; }

		[field: SerializeField]
		public StateElementBase CharactersGenderState { get; private set; }

		[field: SerializeField]
		public StateTransform LeftHandTargetState { get; private set; }

		[field: SerializeField]
		public WeaponMaterialView WeaponMaterialView { get; private set; }

		[field: SerializeField]
		public WeaponInertiaData WeaponInertiaData { get; private set; }

		[field: SerializeField]
		public Vector3 AimOffset { get; private set; }

		[field: SerializeField]
		public WeaponViewData[] WeaponViewData { get; private set; }

		[field: SerializeField]
		public MaterialInstanceWrapper MaterialInstanceProvider { get; private set; }

		public WeaponViewData GetWeaponViewData(AimModeDescription aimModeDescription)
		{
			return null;
		}

		public void SetAimingWeight(float weight)
		{
		}

		private void LateUpdate()
		{
		}

		public void SetFirstPersonOpticsState(OpticsState state)
		{
		}

		public void ResetOnDisposeContent()
		{
		}
	}
}
