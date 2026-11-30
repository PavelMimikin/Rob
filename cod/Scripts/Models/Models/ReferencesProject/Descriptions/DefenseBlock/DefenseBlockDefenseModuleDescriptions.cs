using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.DefenseBlock
{
	public static class DefenseBlockDefenseModuleDescriptions
	{
		private static readonly Enum<DefenseBlockDefenseModuleDescription> _enum;

		[CompilerGenerated]
		private static readonly DefenseBlockDefenseModuleDescription _003CUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockDefenseModuleDescription _003CEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockDefenseModuleDescription _003CLegendary_003Ek__BackingField;

		public static ReadOnlyEnum<DefenseBlockDefenseModuleDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static int MaxDefensePoints { get; private set; }

		public static DefenseBlockDefenseModuleDescription Uncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CUncommon_003Ek__BackingField;
			}
		}

		public static DefenseBlockDefenseModuleDescription Epic
		{
			[CompilerGenerated]
			get
			{
				return _003CEpic_003Ek__BackingField;
			}
		}

		public static DefenseBlockDefenseModuleDescription Legendary
		{
			[CompilerGenerated]
			get
			{
				return _003CLegendary_003Ek__BackingField;
			}
		}

		private static DefenseBlockDefenseModuleDescription New(string id, int defensePoints, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
