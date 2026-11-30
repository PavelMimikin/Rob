using System;
using System.Runtime.CompilerServices;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterSlotDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<HelicopterDescription> _003CDefaultHelicopterFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterTrunkDescription> _003CTrunkFunc_003Ek__BackingField;

		public Func<HelicopterDescription> DefaultHelicopterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultHelicopterFunc_003Ek__BackingField;
			}
		}

		public HelicopterDescription DefaultHelicopter
		{
			get
			{
				return null;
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

		public InventoryItemDescription InventoryItem
		{
			get
			{
				return null;
			}
		}

		public Func<HelicopterTrunkDescription> TrunkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkFunc_003Ek__BackingField;
			}
		}

		public HelicopterTrunkDescription Trunk
		{
			get
			{
				return null;
			}
		}

		public bool HasTrunk
		{
			get
			{
				return false;
			}
		}

		public HelicopterSlotDescription(string id, int index, Func<HelicopterDescription> defaultHelicopterFunc, Func<InventoryItemDescription> inventoryItemFunc, Func<HelicopterTrunkDescription> trunkFunc)
			: base(null, 0)
		{
		}
	}
}
