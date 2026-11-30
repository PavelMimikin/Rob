using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class LocationEventCargoSpawnPointDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CCargoDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreStaticBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractionPoint_003Ek__BackingField;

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

		public Vector3 Rotation { get; set; }

		public Func<CargoDescription> CargoDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoDescription CargoDescription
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

		public Vector3 InteractionPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractionPoint_003Ek__BackingField;
			}
		}

		public LocationEventCargoSpawnPointDescription(string id, int index, int entityId, Vector3 position, Vector3 rotation, Func<CargoDescription> cargoDescriptionFunc, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
			: base(null, 0)
		{
		}

		public static LocationEventCargoSpawnPointDescription New(string id, int index, int entityId, Vector3 position, Vector3 rotation, CargoDescription cargoDescription, Vector3 interactionPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
			return null;
		}
	}
}
