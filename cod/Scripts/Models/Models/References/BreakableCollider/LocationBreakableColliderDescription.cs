using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.BreakableCollider
{
	[BinarySerializable]
	public class LocationBreakableColliderDescription : EnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BreakableColliderDescription> _003CBreakableColliderDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableByRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CWindowIndex_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<BreakableColliderDescription> BreakableColliderDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakableColliderDescriptionFunc_003Ek__BackingField;
			}
		}

		public BreakableColliderDescription BreakableColliderDescription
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

		public Vector3 Size
		{
			[CompilerGenerated]
			get
			{
				return _003CSize_003Ek__BackingField;
			}
		}

		public bool IsBreakableByRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableByRequest_003Ek__BackingField;
			}
		}

		public int WindowIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowIndex_003Ek__BackingField;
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

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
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

		public LocationBreakableColliderDescription(string id, int index, int entityId, Func<BreakableColliderDescription> breakableColliderDescriptionFunc, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
			: base(null, 0)
		{
		}

		public static LocationBreakableColliderDescription New(string id, int index, int entityId, BreakableColliderDescription breakableColliderDescription, Vector3 position, Quaternion orientation, Vector3 size, bool isBreakableByRequest, int windowIndex, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
			return null;
		}
	}
}
