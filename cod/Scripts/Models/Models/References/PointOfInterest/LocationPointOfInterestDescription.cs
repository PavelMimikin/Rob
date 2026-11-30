using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Battle;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.PointOfInterest
{
	[BinarySerializable]
	public class LocationPointOfInterestDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PointOfInterestDescription> _003CPointOfInterestDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<PlayerRoleDescription>> _003CAvailableForUseRolesLazy_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<PointOfInterestDescription> PointOfInterestDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPointOfInterestDescriptionFunc_003Ek__BackingField;
			}
		}

		public PointOfInterestDescription PointOfInterestDescription
		{
			get
			{
				return null;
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

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public Lazy<HashSet<PlayerRoleDescription>> AvailableForUseRolesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CAvailableForUseRolesLazy_003Ek__BackingField;
			}
		}

		public HashSet<PlayerRoleDescription> AvailableForUseRoles
		{
			get
			{
				return null;
			}
		}

		public LocationPointOfInterestDescription(string id, int index, int entityId, Func<PointOfInterestDescription> pointOfInterestDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, Lazy<HashSet<PlayerRoleDescription>> availableForUseRolesLazy)
			: base(null, 0)
		{
		}

		public static LocationPointOfInterestDescription New(string id, int index, int entityId, PointOfInterestDescription pointOfInterestDescription, Vector3 position, Quaternion orientation, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, InteractDescription interactDescription, HashSet<PlayerRoleDescription> availableForUseRoles)
		{
			return null;
		}
	}
}
