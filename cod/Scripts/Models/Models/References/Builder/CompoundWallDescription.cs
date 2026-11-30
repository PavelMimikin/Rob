using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.Colliders;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class CompoundWallDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoxColliderDescription[] _003CBlockingColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotDefenseBlockDescription _003CDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DamageZoneDescription> _003CDamageZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> _003CDoorsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> _003CKinematicObjectsControllersCollection_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
			}
		}

		public BoxColliderDescription[] BlockingColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> Doors
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public PlotDefenseBlockDescription DefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlock_003Ek__BackingField;
			}
		}

		public PlotBuildingDefenseSettingsDescription DefenseSettings
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<DamageZoneDescription> DamageZones
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZones_003Ek__BackingField;
			}
		}

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> DoorsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllersCollection_003Ek__BackingField;
			}
		}

		public CompoundWallDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Lazy<IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyList<DamageZoneDescription> damageZones)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
