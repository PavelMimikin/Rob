using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Battle.Cars;
using Game.Battle.LocationEffects;
using UnityEngine;

namespace Game.Battle.ContactType;

public class SurfaceTypeViewDescriptions : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<SurfaceTypeViewDescription> _descriptions;

	[SerializeField]
	private float _maxHitPlayerVfxDistance;

	[SerializeField]
	private float _maxHitCharacterVfxDistance;

	private readonly Dictionary<byte, SurfaceTypeViewDescription> _dictionary;

	private readonly List<PooledLoadedComponentContent<LocationHitParticleView>> _hitVfxes;

	private readonly List<PooledLoadedComponentContent<LocationHitParticleView>> _simplifiedHitVfxes;

	private readonly List<ILoadedContent> _burnoutVfxes;

	private readonly List<ILoadedContent> _dustVfxes;

	private readonly List<PooledLoadedComponentContent<SkidTrail>> _skidTrailVfxes;

	private readonly List<PooledLoadedComponentContent<ParticleSystem>> _vehicleContactVfxes;

	private readonly List<PooledLoadedComponentContent<ParticleSystem>> _helicopterBladesVfx;

	[field: Space]
	[field: SerializeField]
	public long SoundScratchDuration { get; private set; }

	[field: SerializeField]
	public long VfxScratchDuration { get; private set; }

	[field: SerializeField]
	[field: Min(0f)]
	public float DustVelocityThreshold { get; private set; }

	public SurfaceTypeViewDescription this[byte surfaceType] => null;

	public IReadOnlyList<PooledLoadedComponentContent<LocationHitParticleView>> HitVfxes => null;

	public IReadOnlyList<PooledLoadedComponentContent<LocationHitParticleView>> SimplifiedHitVfxes => null;

	public IReadOnlyList<ILoadedContent> BurnoutVfxes => null;

	public IReadOnlyList<ILoadedContent> DustVfxes => null;

	public IReadOnlyList<PooledLoadedComponentContent<SkidTrail>> SkidTrailVfxes => null;

	public IEnumerable<PooledLoadedComponentContent<ParticleSystem>> VehicleContactVfxes => null;

	public IEnumerable<PooledLoadedComponentContent<ParticleSystem>> HelicopterBladesVfx => null;

	public float MaxHitPlayerVfxDistanceSqr { get; private set; }

	public float MaxHitCharacterVfxDistanceSqr { get; private set; }

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
