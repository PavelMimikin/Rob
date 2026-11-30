using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Kefir.InspectorAttributes;
using Models.References.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Equipment.Weapon
{
	public class WeaponViewDescriptions : ViewDescriptions<WeaponDescription, WeaponViewDescription>
	{
		[Space]
		[SerializeField]
		private AssetReference _preloadedMuzzleFlashVFX;

		[SerializeField]
		private AssetReference _preloadedFirstPersonMuzzleFlashVFX;

		[SerializeField]
		private AssetReference _preloadedDropShellsVFX;

		[SerializeField]
		private AssetReference _preloadedShotSmokeVFX;

		[field: SerializeField]
		public RTPC BulletsLeftInMagazine { get; private set; }

		[field: SerializeField]
		public Switch MeleeSwitch { get; private set; }

		[field: SerializeField]
		public float NoWeaponInHandDistance { get; private set; }

		[field: SerializeField]
		public float MaxRaycastDistance { get; private set; }

		[field: SerializeField]
		public float NoAimingWithWeaponDistance { get; private set; }

		[field: SerializeField]
		public float HidePlayerWithSqrMagnitude { get; private set; }

		[field: SerializeField]
		public RuntimeAnimatorController DefaultFPSWeaponController { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> PreloadedMuzzleFlash { get; private set; }

		public PooledLoadedComponentContent<ParticleSystem> PreloadedFirstPersonMuzzleFlash { get; private set; }

		public LoadedComponentContent<ParticleSystem> PreloadedDropShell { get; private set; }

		public LoadedComponentContent<ParticleSystem> PreloadedShotSmoke { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Время, за которое появляется прогресс-бар аммуниции", null)]
		public float AmmoBarShowTime { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Время, за которое исчезает прогресс-бар аммуниции", null)]
		public float AmmoBarHideTime { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Время, за которое прогресс-бар аммуниции остается видимым после перезарядки", null)]
		public float AmmoBarShowAfterReloadDelay { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Пороговый процент патронов, определяющий мало ли их осталось", null)]
		[field: Range(0f, 100f)]
		public int AmmoBarLowValuePercentThreshold { get; private set; }

		protected override void AfterDeserialize()
		{
		}
	}
}
