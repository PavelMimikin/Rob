using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Models.ReferencesProject.Descriptions.Roulette
{
	public static class RouletteChipDescriptions
	{
		private static readonly Enum<RouletteChipDescription> _enum;

		[CompilerGenerated]
		private static readonly RouletteChipDescription _003CChip1k_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RouletteChipDescription _003CChip5k_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RouletteChipDescription _003CChip25k_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RouletteChipDescription _003CChip50k_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RouletteChipDescription _003CChip100k_003Ek__BackingField;

		public static ReadOnlyEnum<RouletteChipDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static RouletteChipDescription Chip1k
		{
			[CompilerGenerated]
			get
			{
				return _003CChip1k_003Ek__BackingField;
			}
		}

		public static RouletteChipDescription Chip5k
		{
			[CompilerGenerated]
			get
			{
				return _003CChip5k_003Ek__BackingField;
			}
		}

		public static RouletteChipDescription Chip25k
		{
			[CompilerGenerated]
			get
			{
				return _003CChip25k_003Ek__BackingField;
			}
		}

		public static RouletteChipDescription Chip50k
		{
			[CompilerGenerated]
			get
			{
				return _003CChip50k_003Ek__BackingField;
			}
		}

		public static RouletteChipDescription Chip100k
		{
			[CompilerGenerated]
			get
			{
				return _003CChip100k_003Ek__BackingField;
			}
		}

		private static RouletteChipDescription New(string id, int denomination, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
