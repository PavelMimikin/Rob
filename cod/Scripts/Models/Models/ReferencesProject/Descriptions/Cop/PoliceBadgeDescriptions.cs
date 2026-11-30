using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Cop;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cop
{
	public static class PoliceBadgeDescriptions
	{
		private static readonly Enum<PoliceBadgeDescription> _enum;

		[CompilerGenerated]
		private static readonly PoliceBadgeDescription _003CTier1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PoliceBadgeDescription _003CTier2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PoliceBadgeDescription _003CTier3_003Ek__BackingField;

		public static ReadOnlyEnum<PoliceBadgeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PoliceBadgeDescription Tier1
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1_003Ek__BackingField;
			}
		}

		public static PoliceBadgeDescription Tier2
		{
			[CompilerGenerated]
			get
			{
				return _003CTier2_003Ek__BackingField;
			}
		}

		public static PoliceBadgeDescription Tier3
		{
			[CompilerGenerated]
			get
			{
				return _003CTier3_003Ek__BackingField;
			}
		}

		private static PoliceBadgeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc)
		{
			return null;
		}
	}
}
