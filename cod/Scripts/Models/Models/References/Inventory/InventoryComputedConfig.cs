using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.Models;

namespace Models.References.Inventory
{
	public class InventoryComputedConfig
	{
		[CompilerGenerated]
		private readonly ReadOnlyEnum<InventorySlotDescription> _003CServerLargestInventorySlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxInventoryLineCount_003Ek__BackingField;

		public ReadOnlyEnum<InventorySlotDescription> ServerLargestInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CServerLargestInventorySlots_003Ek__BackingField;
			}
		}

		public int MaxInventoryLineCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxInventoryLineCount_003Ek__BackingField;
			}
		}

		public InventoryComputedConfig(global::Models.Models.References references)
		{
		}
	}
}
