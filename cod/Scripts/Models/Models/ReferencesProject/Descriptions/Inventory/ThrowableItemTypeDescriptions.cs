using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class ThrowableItemTypeDescriptions
	{
		private static readonly Enum<ThrowableItemTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly ThrowableItemTypeDescription _003CGrenade_003Ek__BackingField;

		public static ReadOnlyEnum<ThrowableItemTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ThrowableItemTypeDescription Grenade
		{
			[CompilerGenerated]
			get
			{
				return _003CGrenade_003Ek__BackingField;
			}
		}

		private static ThrowableItemTypeDescription New(string id, long cooldown)
		{
			return null;
		}
	}
}
