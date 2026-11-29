using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Game.Battle.ParticleEffect;

public class ParticleEffectsModel
{
	private int _particleId;

	private readonly Dictionary<int, (ParticleEffectDescription description, Matrix4x4 trs)> _particleEffects;

	private readonly List<int> _addedParticles;

	private readonly List<int> _removedParticles;

	public ReadOnlyCollection<int> AddedParticles { get; }

	public ReadOnlyCollection<int> RemovedParticles { get; }

	public (ParticleEffectDescription description, Matrix4x4 trs) this[int index] => default;

	public int AddParticle(ParticleEffectDescription description, Matrix4x4 trs)
	{
		return 0;
	}

	public void RemoveParticle(int id)
	{
	}

	public void ClearAdded()
	{
	}

	public void ClearRemoved()
	{
	}
}
