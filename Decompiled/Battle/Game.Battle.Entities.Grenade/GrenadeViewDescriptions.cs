using System.Runtime.CompilerServices;
using AK.Wwise;
using Cinemachine;
using Content.ContentWrappers;
using Core;
using Game.Battle.Entities.Grenade.Views;
using Models.References.Grenade;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Battle.Entities.Grenade;

public class GrenadeViewDescriptions : ViewDescriptions<GrenadeDescription, GrenadeViewDescription>
{
	[SerializeField]
	[Tooltip("Расстояние на котором тряска камеры будет работать")]
	private float _grenadeExplosionDistance;

	[SerializeField]
	[Header("Asset references")]
	private AssetReference _collisionWithSurfaceVfx;

	[SerializeField]
	private AssetReference _trajectoryVfx;

	[SerializeField]
	private AssetReference _trajectoryHitPreviewVfx;

	[field: SerializeField]
	[field: Tooltip("Через какое время после начала броска показываем индикацию")]
	public float DelayToShowIndicator { get; private set; }

	[field: SerializeField]
	public Event BlindEvent { get; private set; }

	[field: SerializeField]
	[field: Header("Grenade camera shaking")]
	[field: Tooltip("Длительность тряски камеры при взрыве гранаты рядом с игроком")]
	public long ShakingDuration { get; private set; }

	[field: SerializeField]
	[field: Tooltip("График затухания амплитуды для тряски камеры")]
	public AnimationCurve ShakingAmplitudeEvaluator { get; private set; }

	[field: SerializeField]
	[field: Tooltip("Частота тряски камеры при взрыве гранаты")]
	public float MaxFrequencyGain { get; private set; }

	[field: Tooltip("Задержка появления гранаты на случай, если нам не удалось найти персонажа, бросившего гранату")]
	[field: SerializeField]
	[field: Range(0f, 1000f)]
	public long OtherOwnersGrenadeSpawnTimeDelay { get; private set; }

	[field: Tooltip("Граната может появиться далеко от персонажа, её бросившего. Дистанция указывает предел, насколько далеко мы можем отодвинуть гранату от её реальной позиции в сторону руки персонажа")]
	[field: SerializeField]
	[field: Range(0f, 10f)]
	public float SmoothingOfGrenadeSpawnPositionMaxDistance { get; private set; }

	[field: Tooltip("Граната может появиться далеко от персонажа, её бросившего. За указанное время граната вернётся в действительную позицию.")]
	[field: SerializeField]
	[field: Range(0f, 5f)]
	public float SmoothingOfGrenadeSpawnPositionDuration { get; private set; }

	[field: SerializeField]
	public NoiseSettings NoiseSettings { get; private set; }

	[field: SerializeField]
	public Vector2 AngularSpeedRandomRange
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
	public float SmokeExtraTime { get; private set; }

	[field: SerializeField]
	public float MinIconAlpha { get; private set; }

	public PooledLoadedComponentContent<ParticleSystem> CollisionWithSurfaceVfx { get; private set; }

	public PooledLoadedComponentContent<GrenadePathView> TrajectoryVfx { get; private set; }

	public PooledLoadedComponentContent<Transform> TrajectoryGrenadePathVfx { get; private set; }

	public float GrenadeExplosionDistanceSqr { get; private set; }

	protected override void AfterDeserialize()
	{
	}
}
