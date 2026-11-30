using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Access;
using Models.References.GrandHeist;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Access
{
	public static class AccessEntityDescriptions
	{
		private static readonly Enum<AccessEntityDescription> _enum;

		[CompilerGenerated]
		private static readonly AccessEntityDescription _003CTest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AccessEntityDescription _003CBuletti_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AccessEntityDescription _003CFabergeEgg_003Ek__BackingField;

		public static ReadOnlyEnum<AccessEntityDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static AccessEntityDescription Test
		{
			[CompilerGenerated]
			get
			{
				return _003CTest_003Ek__BackingField;
			}
		}

		public static AccessEntityDescription Buletti
		{
			[CompilerGenerated]
			get
			{
				return _003CBuletti_003Ek__BackingField;
			}
		}

		public static AccessEntityDescription FabergeEgg
		{
			[CompilerGenerated]
			get
			{
				return _003CFabergeEgg_003Ek__BackingField;
			}
		}

		private static AccessEntityDescription New(string id, long castTime, long accessGettingDuration, long accessResetDuration, int accessResetCopSalaryReward, InventoryItemDescription accessItem, GrandHeistDescription grandHeistDescription)
		{
			return null;
		}
	}
}
