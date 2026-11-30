using System;
using Content.Disposable;
using UnityEngine;

namespace Game.Battle.LocationEffects
{
	public class LocationHitDisposable : IDisposableContent<ParticleSystem>, IDisposable
	{
		private readonly IDisposableContent<LocationHitParticleView> _content;

		public ParticleSystem Value
		{
			get
			{
				return null;
			}
		}

		public LocationHitDisposable(IDisposableContent<LocationHitParticleView> content)
		{
		}

		public void Dispose()
		{
		}
	}
}
