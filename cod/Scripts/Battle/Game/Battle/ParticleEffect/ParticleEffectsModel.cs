using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.ParticleEffect
{
	public class ParticleEffectsModel
	{
		private int _particleId;

		[TupleElementNames(new string[] { "description", "trs" })]
		private readonly Dictionary<int, ValueTuple<ParticleEffectDescription, Matrix4x4>> _particleEffects;

		private readonly List<int> _addedParticles;

		private readonly List<int> _removedParticles;

		[CompilerGenerated]
		private readonly ReadOnlyCollection<int> _003CAddedParticles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyCollection<int> _003CRemovedParticles_003Ek__BackingField;

		public ReadOnlyCollection<int> AddedParticles
		{
			[CompilerGenerated]
			get
			{
				return _003CAddedParticles_003Ek__BackingField;
			}
		}

		public ReadOnlyCollection<int> RemovedParticles
		{
			[CompilerGenerated]
			get
			{
				return _003CRemovedParticles_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "description", "trs" })]
		public ValueTuple<ParticleEffectDescription, Matrix4x4> this[int index]
		{
			get
			{
				return default(ValueTuple<ParticleEffectDescription, Matrix4x4>);
			}
		}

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
}
