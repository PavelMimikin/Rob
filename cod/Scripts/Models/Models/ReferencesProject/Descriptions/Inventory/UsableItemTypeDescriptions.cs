using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory
{
	public static class UsableItemTypeDescriptions
	{
		private static readonly Enum<UsableItemTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly UsableItemTypeDescription _003CPainkiller_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemTypeDescription _003CSyringe_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemTypeDescription _003CAfak_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly UsableItemTypeDescription _003CArmor_003Ek__BackingField;

		public static ReadOnlyEnum<UsableItemTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static UsableItemTypeDescription Painkiller
		{
			[CompilerGenerated]
			get
			{
				return _003CPainkiller_003Ek__BackingField;
			}
		}

		public static UsableItemTypeDescription Syringe
		{
			[CompilerGenerated]
			get
			{
				return _003CSyringe_003Ek__BackingField;
			}
		}

		public static UsableItemTypeDescription Afak
		{
			[CompilerGenerated]
			get
			{
				return _003CAfak_003Ek__BackingField;
			}
		}

		public static UsableItemTypeDescription Armor
		{
			[CompilerGenerated]
			get
			{
				return _003CArmor_003Ek__BackingField;
			}
		}

		private static UsableItemTypeDescription New(string id, long cooldown)
		{
			return null;
		}
	}
}
