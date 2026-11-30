using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.CargoInventory;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Shelving
{
	[BinarySerializable]
	public class ShelvingDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoInventoryDescription _003CCargoInventoryDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsProtected_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CBreachTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLootSpawnPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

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

		public CargoInventoryDescription CargoInventoryDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoInventoryDescription_003Ek__BackingField;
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

		public bool IsProtected
		{
			[CompilerGenerated]
			get
			{
				return _003CIsProtected_003Ek__BackingField;
			}
		}

		public long BreachTime
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachTime_003Ek__BackingField;
			}
		}

		public Vector3 LootSpawnPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CLootSpawnPoint_003Ek__BackingField;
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

		public ShelvingDescription(string id, int index, CollidersDescription colliders, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, CargoInventoryDescription cargoInventoryDescription, Vector3 interactPoint, InteractDescription interactDescription, bool isProtected, long breachTime, Vector3 lootSpawnPoint)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
