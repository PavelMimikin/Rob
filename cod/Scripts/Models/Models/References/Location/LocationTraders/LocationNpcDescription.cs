using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;
using Models.References.Interact;
using Models.References.Trader;
using Models.References.VigilantNpc;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Location.LocationTraders
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class LocationNpcDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<NPCDescription> _003CNpcDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TraderInventoryDescription> _003CTraderInventoryFunc_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly LocationVigilantNpcDescription _003CVigilantNpcDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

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

		public Func<NPCDescription> NpcDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcDescriptionFunc_003Ek__BackingField;
			}
		}

		public NPCDescription NpcDescription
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

		public Func<TraderInventoryDescription> TraderInventoryFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderInventoryFunc_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public TraderInventoryDescription TraderInventory
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get
			{
				return null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public LocationVigilantNpcDescription VigilantNpcDescription
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CVigilantNpcDescription_003Ek__BackingField;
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

		public LocationNpcDescription(string id, int index, int entityId, Func<NPCDescription> npcDescriptionFunc, Vector3 position, Quaternion orientation, Func<TraderInventoryDescription> traderInventoryFunc, [System.Runtime.CompilerServices.Nullable(2)] LocationVigilantNpcDescription vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
			: base(null, 0)
		{
		}

		public static LocationNpcDescription New(string id, int index, int entityId, NPCDescription npcDescription, Vector3 position, Quaternion orientation, TraderInventoryDescription traderInventory, [System.Runtime.CompilerServices.Nullable(2)] LocationVigilantNpcDescription vigilantNpcDescription, InteractDescription interactDescription, Vector3 interactPoint, HashSet<PhysicsBodyId> interactIgnoreStaticBodies)
		{
			return null;
		}
	}
}
