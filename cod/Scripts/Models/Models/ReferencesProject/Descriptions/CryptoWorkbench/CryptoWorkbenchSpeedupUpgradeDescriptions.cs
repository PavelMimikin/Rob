using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.CryptoFarm;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench
{
	public static class CryptoWorkbenchSpeedupUpgradeDescriptions
	{
		private static readonly Enum<CryptoWorkbenchSpeedupUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly CryptoWorkbenchSpeedupUpgradeDescription _003CSpeedupUpgrade1_003Ek__BackingField;

		public static ReadOnlyEnum<CryptoWorkbenchSpeedupUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static CryptoWorkbenchSpeedupUpgradeDescription SpeedupUpgrade1
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgrade1_003Ek__BackingField;
			}
		}

		private static CryptoWorkbenchSpeedupUpgradeDescription New(string id, float speedupModifier, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
