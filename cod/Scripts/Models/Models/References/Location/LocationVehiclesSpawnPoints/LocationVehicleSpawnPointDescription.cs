using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Location.LocationVehiclesSpawnPoints
{
	[BinarySerializable]
	public class LocationVehicleSpawnPointDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VehicleSpawnPointDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CSlots_003Ek__BackingField;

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

		public Func<VehicleSpawnPointDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public VehicleSpawnPointDescription Description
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

		public IReadOnlyList<OrientedPoint> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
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

		public LocationVehicleSpawnPointDescription(int entityId, Func<VehicleSpawnPointDescription> descriptionFunc, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
		}

		public static LocationVehicleSpawnPointDescription New(int entityId, VehicleSpawnPointDescription description, Vector3 position, Quaternion orientation, IReadOnlyList<OrientedPoint> slots, Vector3 interactPoint, InteractDescription interactDescription, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
			return null;
		}
	}
}
