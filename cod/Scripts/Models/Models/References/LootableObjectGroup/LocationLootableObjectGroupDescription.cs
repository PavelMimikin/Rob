using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.HideObject;
using Models.References.LootNode;
using Models.References.LootObject;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.LootableObjectGroup
{
	[BinarySerializable]
	public class LocationLootableObjectGroupDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AABB _003CResetZoneAabb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationHideObjectDescription>> _003CHideObjectsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<LocationLootNodeDescription>> _003CLootNodesLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<StaticLootObjectDescription>> _003CStaticLootObjectsLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<RandomLootObjectDescription>> _003CRandomLootObjectsLazy_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public AABB ResetZoneAabb
		{
			[CompilerGenerated]
			get
			{
				return _003CResetZoneAabb_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<LocationHideObjectDescription>> HideObjectsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CHideObjectsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationHideObjectDescription> HideObjects
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<LocationLootNodeDescription>> LootNodesLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodesLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<LocationLootNodeDescription> LootNodes
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<StaticLootObjectDescription>> StaticLootObjectsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjectsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<StaticLootObjectDescription> StaticLootObjects
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<RandomLootObjectDescription>> RandomLootObjectsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjectsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<RandomLootObjectDescription> RandomLootObjects
		{
			get
			{
				return null;
			}
		}

		public LocationLootableObjectGroupDescription(string id, int index, int entityId, AABB resetZoneAabb, Lazy<IReadOnlyList<LocationHideObjectDescription>> hideObjectsLazy, Lazy<IReadOnlyList<LocationLootNodeDescription>> lootNodesLazy, Lazy<IReadOnlyList<StaticLootObjectDescription>> staticLootObjectsLazy, Lazy<IReadOnlyList<RandomLootObjectDescription>> randomLootObjectsLazy)
			: base(null, 0)
		{
		}

		public static LocationLootableObjectGroupDescription New(string id, int index, int entityId, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects, IReadOnlyList<LocationLootNodeDescription> lootNodes, IReadOnlyList<StaticLootObjectDescription> staticLootObjects, IReadOnlyList<RandomLootObjectDescription> randomLootObjects)
		{
			return null;
		}
	}
}
