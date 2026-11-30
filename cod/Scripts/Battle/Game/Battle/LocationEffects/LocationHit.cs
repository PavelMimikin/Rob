using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Weapon;

namespace Game.Battle.LocationEffects
{
	[IsReadOnly]
	public struct LocationHit
	{
		[CompilerGenerated]
		private readonly PhysicsBodyId _003CBodyId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CNormal_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponDescription _003CWeapon_003Ek__BackingField;

		[CompilerGenerated]
		private readonly byte _003CSurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPlayerOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CEnableImpactPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHitToPlayer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHeadshot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsFirstShotInBurst_003Ek__BackingField;

		public PhysicsBodyId BodyId
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyId_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 Normal
		{
			[CompilerGenerated]
			get
			{
				return _003CNormal_003Ek__BackingField;
			}
		}

		public WeaponDescription Weapon
		{
			[CompilerGenerated]
			get
			{
				return _003CWeapon_003Ek__BackingField;
			}
		}

		public byte SurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CSurfaceType_003Ek__BackingField;
			}
		}

		public bool IsPlayerOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPlayerOwner_003Ek__BackingField;
			}
		}

		public bool EnableImpactPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CEnableImpactPoint_003Ek__BackingField;
			}
		}

		public bool IsHitToPlayer
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHitToPlayer_003Ek__BackingField;
			}
		}

		public bool IsHeadshot
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHeadshot_003Ek__BackingField;
			}
		}

		public bool IsFirstShotInBurst
		{
			[CompilerGenerated]
			get
			{
				return _003CIsFirstShotInBurst_003Ek__BackingField;
			}
		}

		public LocationHit(PhysicsBodyId bodyId, Vector3 position, Vector3 normal, WeaponDescription weapon, byte surfaceType, bool isPlayerOwner, bool enableImpactPoint, bool isHitToPlayer, bool isHeadshot, bool isFirstShotInBurst)
		{
			_003CBodyId_003Ek__BackingField = default(PhysicsBodyId);
			_003CPosition_003Ek__BackingField = default(Vector3);
			_003CNormal_003Ek__BackingField = default(Vector3);
			_003CWeapon_003Ek__BackingField = null;
			_003CSurfaceType_003Ek__BackingField = 0;
			_003CIsPlayerOwner_003Ek__BackingField = false;
			_003CEnableImpactPoint_003Ek__BackingField = false;
			_003CIsHitToPlayer_003Ek__BackingField = false;
			_003CIsHeadshot_003Ek__BackingField = false;
			_003CIsFirstShotInBurst_003Ek__BackingField = false;
		}
	}
}
