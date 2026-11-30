using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.PoliceBadgeRepository
{
	[BinarySerializable]
	public class LocationPoliceBadgeRepositoryDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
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

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public LocationPoliceBadgeRepositoryDescription(Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreRigidBodies)
		{
		}
	}
}
