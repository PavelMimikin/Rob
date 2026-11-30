using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.DefenseBlock
{
	public static class DefenseBlockSpecialModuleDescriptions
	{
		private static readonly Enum<DefenseBlockSpecialModuleDescription> _enum;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleDescription _003CPersonalAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleDescription _003CLocationAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleDescription _003CClanAlarm_003Ek__BackingField;

		public static ReadOnlyEnum<DefenseBlockSpecialModuleDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DefenseBlockSpecialModuleDescription PersonalAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalAlarm_003Ek__BackingField;
			}
		}

		public static DefenseBlockSpecialModuleDescription LocationAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationAlarm_003Ek__BackingField;
			}
		}

		public static DefenseBlockSpecialModuleDescription ClanAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CClanAlarm_003Ek__BackingField;
			}
		}

		private static DefenseBlockSpecialModuleDescription New(string id, Func<InventoryItemDescription> itemFunc, DefenseBlockSpecialModuleTypeDescription type)
		{
			return null;
		}
	}
}
