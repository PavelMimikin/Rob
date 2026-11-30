using System.Collections.Generic;
using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.References.Weapon;

namespace Game.Battle.LocationEffects
{
	public class LocationHitsModel
	{
		private readonly List<LocationHit> _added;

		public List<LocationHit> Added
		{
			get
			{
				return null;
			}
		}

		public void AddHit(PhysicsBodyId hitBodyId, Vector3 hitPosition, Vector3 hitNormal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isFirstShot)
		{
		}

		public void AddPlayerHit(PhysicsBodyId hitBodyId, Vector3 hitPosition, Vector3 hitNormal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isHeadshot, bool isFirstShot)
		{
		}

		public void Clear()
		{
		}
	}
}
