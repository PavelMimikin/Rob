using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Access
{
	[BinarySerializable]
	public class LocationAccessEntityDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<AccessEntityDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CAccessGrantedIgnoreStaticBodies_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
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

		public Func<AccessEntityDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public AccessEntityDescription Description
		{
			get
			{
				return null;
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

		public HashSet<PhysicsBodyId> AccessGrantedIgnoreStaticBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessGrantedIgnoreStaticBodies_003Ek__BackingField;
			}
		}

		public LocationAccessEntityDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, Func<AccessEntityDescription> descriptionFunc, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies)
			: base(null, 0)
		{
		}

		public static LocationAccessEntityDescription New(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, AccessEntityDescription description, HashSet<PhysicsBodyId> interactIgnoreStaticBodies, HashSet<PhysicsBodyId> accessGrantedIgnoreStaticBodies)
		{
			return null;
		}
	}
}
