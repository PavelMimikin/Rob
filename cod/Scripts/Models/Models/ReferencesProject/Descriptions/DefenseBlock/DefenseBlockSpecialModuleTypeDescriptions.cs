using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.DefenseBlock;

namespace Models.ReferencesProject.Descriptions.DefenseBlock
{
	public static class DefenseBlockSpecialModuleTypeDescriptions
	{
		private static readonly Enum<DefenseBlockSpecialModuleTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleTypeDescription _003CPersonalAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleTypeDescription _003CLocationAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DefenseBlockSpecialModuleTypeDescription _003CClanAlarm_003Ek__BackingField;

		public static ReadOnlyEnum<DefenseBlockSpecialModuleTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DefenseBlockSpecialModuleTypeDescription PersonalAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CPersonalAlarm_003Ek__BackingField;
			}
		}

		public static DefenseBlockSpecialModuleTypeDescription LocationAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationAlarm_003Ek__BackingField;
			}
		}

		public static DefenseBlockSpecialModuleTypeDescription ClanAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CClanAlarm_003Ek__BackingField;
			}
		}

		private static DefenseBlockSpecialModuleTypeDescription New(string id)
		{
			return null;
		}
	}
}
