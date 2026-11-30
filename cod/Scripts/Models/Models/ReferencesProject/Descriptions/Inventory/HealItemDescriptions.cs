using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class HealItemDescriptions
	{
		private static readonly Enum<HealItemDescription> _enum;

		[CompilerGenerated]
		private static readonly HealItemDescription _003CPainkillerUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HealItemDescription _003CPainkillerEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HealItemDescription _003CAfakUncommon_003Ek__BackingField;

		public static ReadOnlyEnum<HealItemDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HealItemDescription PainkillerUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkillerUncommon_003Ek__BackingField;
			}
		}

		public static HealItemDescription PainkillerEpic
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkillerEpic_003Ek__BackingField;
			}
		}

		public static HealItemDescription AfakUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CAfakUncommon_003Ek__BackingField;
			}
		}

		private static HealItemDescription New(string id, int health)
		{
			return null;
		}
	}
}
