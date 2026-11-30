using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Vehicle.Trunk;

namespace Models.ReferencesProject.Descriptions.Helicopter
{
	public static class HelicopterSlotDescriptions
	{
		private static readonly Enum<HelicopterSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly HelicopterSlotDescription _003CRomanovR8_003Ek__BackingField;

		public static ReadOnlyEnum<HelicopterSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HelicopterSlotDescription RomanovR8
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR8_003Ek__BackingField;
			}
		}

		private static HelicopterSlotDescription New(string id, Func<HelicopterDescription> defaultHelicopterFunc, Func<InventoryItemDescription> inventoryItemFunc, HelicopterTrunkDescription trunk)
		{
			return null;
		}
	}
}
