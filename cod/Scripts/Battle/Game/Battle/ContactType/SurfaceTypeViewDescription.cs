using System;
using AK.Wwise;
using Content.ContentWrappers;
using Game.Battle.Cars;
using Game.Battle.LocationEffects;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Utils.Builder.Scripts.Editor.Other;

namespace Game.Battle.ContactType
{
	[Serializable]
	public class SurfaceTypeViewDescription : ISerializationCallbackReceiver
	{
		private const int FullHitVfxPoolSize = 4;

		private const int SimplifiedHitVfxPoolSize = 8;

		[HideInInspector]
		[SerializeField]
		private string _id;

		[Header("VFXs")]
		[SerializeField]
		private AssetReference _hitAsset;

		[SerializeField]
		private AssetReference _simplifiedHitAsset;

		[SerializeField]
		private AssetReference _burnoutAsset;

		[SerializeField]
		private AssetReference _dustAsset;

		[SerializeField]
		private AssetReference _skidTrailAsset;

		[SerializeField]
		private AssetReference _vehicleLowVelocityContactVfx;

		[SerializeField]
		private AssetReference _vehicleHighVelocityContactVfx;

		[SerializeField]
		private AssetReference _vehicleScratchVfx;

		[SerializeField]
		private AssetReference _helicopterBladesVfx;

		public PooledLoadedComponentContent<BurnoutSmokeVfx> BurnoutVfxContent;

		public PooledLoadedComponentContent<BurnoutSmokeVfx> DustVfxContent;

		private PooledLoadedComponentContent<LocationHitParticleView> _simplifiedHitVfx;

		[field: SerializeField]
		public SurfaceTypeValue SurfaceType { get; private set; }

		[field: Header("Sounds")]
		[field: SerializeField]
		public Switch SoundSwitch { get; private set; }

		[field: SerializeField]
		public Event MeleeHit { get; private set; }

		[field: SerializeField]
		public Event WeaponHit { get; private set; }

		[field: SerializeField]
		public Event VehicleCollisionLowVelocitySound { get; private set; }

		[field: SerializeField]
		public Event VehicleCollisionHighVelocitySound { get; private set; }

		[field: SerializeField]
		public Event VehicleScratchSound { get; private set; }

		[field: Header("Settings")]
		[field: SerializeField]
		public bool NeedContactVfx { get; private set; }

		[field: SerializeField]
		public bool CanCarSkiddingThisSurface { get; private set; }

		[field: SerializeField]
		public bool CanCarDustingThisSurface { get; private set; }

		[field: SerializeField]
		public AnimationCurve CarSuspensionShakingBySpeed { get; private set; }

		public PooledLoadedComponentContent<LocationHitParticleView> HitVfx { get; private set; }

		public PooledLoadedComponentContent<SkidTrail> SkidTrailVfx { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> VehicleLowVelocityContactVfx { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> VehicleHighVelocityContactVfx { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> VehicleScratchVfx { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> HelicopterBladesVfx { get; private set; }

		public bool TryGetSimplifiedHitVfx(out PooledLoadedComponentContent<LocationHitParticleView> result)
		{
			result = null;
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
