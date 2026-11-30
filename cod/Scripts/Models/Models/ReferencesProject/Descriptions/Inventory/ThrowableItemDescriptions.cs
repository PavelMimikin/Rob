using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Grenade;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class ThrowableItemDescriptions
	{
		private static readonly Enum<ThrowableItemDescription> _enum;

		[CompilerGenerated]
		private static readonly ThrowableItemDescription _003CFragGrenadeUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ThrowableItemDescription _003CFlashGrenadeUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ThrowableItemDescription _003CSmokeGrenadeUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ThrowableItemDescription _003CGasGrenadeUncommon_003Ek__BackingField;

		public static ReadOnlyEnum<ThrowableItemDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ThrowableItemDescription FragGrenadeUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CFragGrenadeUncommon_003Ek__BackingField;
			}
		}

		public static ThrowableItemDescription FlashGrenadeUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CFlashGrenadeUncommon_003Ek__BackingField;
			}
		}

		public static ThrowableItemDescription SmokeGrenadeUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CSmokeGrenadeUncommon_003Ek__BackingField;
			}
		}

		public static ThrowableItemDescription GasGrenadeUncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CGasGrenadeUncommon_003Ek__BackingField;
			}
		}

		private static ThrowableItemDescription New(string id, ThrowableItemTypeDescription type, long takeInTime, long castTime, long postCastTime, GrenadeDescription grenade)
		{
			return null;
		}
	}
}
