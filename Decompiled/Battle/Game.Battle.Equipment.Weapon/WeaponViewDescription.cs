using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Battle.KillLogs;
using IK;
using Models.References;
using Models.References.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.Weapon;

[Serializable]
public class WeaponViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[SerializeField]
	private AssetReference _muzzleFlashVFX;

	[SerializeField]
	private AssetReference _muzzleFlashVFXFPS;

	[SerializeField]
	private AssetReference _dropShellsVFX;

	[SerializeField]
	private AssetReference _shotSmokeVFX;

	[SerializeField]
	private AssetReference _muzzleSparkVFX;

	[field: SerializeField]
	public IdentifiedProperty<WeaponDescription> Identified { get; private set; }

	public string Id => null;

	[field: SerializeField]
	public float DropShellDelay { get; private set; }

	[field: SerializeField]
	public float FocalLength { get; private set; }

	[field: SerializeField]
	public AimType AimType { get; private set; }

	[field: SerializeField]
	public Switch WwiseSwitch { get; private set; }

	[field: SerializeField]
	public Switch ItemType { get; private set; }

	[field: SerializeField]
	public Event Reload { get; private set; }

	[field: SerializeField]
	public WeaponAimViewDescription[] AimMode { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float DisableCameraPhysicsForUseOptics { get; private set; }

	[field: SerializeField]
	public SightsType OpticsSightsType { get; private set; }

	[field: SerializeField]
	public bool IsBursting { get; private set; }

	[field: SerializeField]
	public SexIKSet MaleSet { get; private set; }

	[field: SerializeField]
	public SexIKSet FemaleSet { get; private set; }

	[field: SerializeField]
	public AnimationIKClip WeaponShotClip { get; private set; }

	[field: SerializeField]
	public AnimationIKClip WeaponReloadClip { get; private set; }

	[field: SerializeField]
	public AnimationIKClip CinemachineShotClip { get; private set; }

	[field: SerializeField]
	public WeaponFireViewDescription WeaponFire { get; private set; }

	[field: SerializeField]
	public AnimationIKClip IdleClip { get; private set; }

	[field: SerializeField]
	public AnimationIKClip TransitionToIdle { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float TransitionToIdleOnTakeTime { get; private set; }

	[field: SerializeField]
	[field: Range(0f, 1f)]
	public float TransitionToIdleOnReloadTime { get; private set; }

	[field: SerializeField]
	public Vector3 MuzzleFromHandOffsetMan
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector3 MuzzleFromHandOffsetWoman
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public AnimatorOverrideController OverrideFPSWeaponController { get; private set; }

	[field: Header("Kill Logs")]
	[field: SerializeField]
	public KillLogIconSize KillLogIconSize { get; private set; }

	[field: SerializeField]
	public Sprite KillLogIcon { get; private set; }

	public Dictionary<AimModeDescription, WeaponAimViewDescription> WeaponAimViewDescription { get; private set; }

	public PooledLoadedComponentContent<ParticleSystem> MuzzleFlash { get; private set; }

	public PooledLoadedComponentContent<ParticleSystem> MuzzleFlashFPS { get; private set; }

	public PooledLoadedComponentContent<ParticleSystem> MuzzleSpark { get; private set; }

	public LoadedComponentContent<ParticleSystem> DropShell { get; private set; }

	public LoadedComponentContent<ParticleSystem> ShotSmoke { get; private set; }

	public ILoadedContent[] Content { get; private set; }

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}
}
