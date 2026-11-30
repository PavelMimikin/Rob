using System;
using System.Collections.Generic;
using Content.Disposable;
using Game.Battle.Equipment.Weapon;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle
{
	public class ParticleCollection : IDisposable
	{
		private readonly Dictionary<WeaponDescription, IDisposableContent<ParticleSystem>> _shotSmoke;

		public void AddParticles(WeaponDescription weaponDescription, WeaponViewDescription weaponViewDescription)
		{
		}

		public ParticleSystem GetShotSmoke(WeaponDescription weaponDescription)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}
}
