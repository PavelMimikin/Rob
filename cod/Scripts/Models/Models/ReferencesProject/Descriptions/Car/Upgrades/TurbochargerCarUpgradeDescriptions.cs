using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Car.Upgrades;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Car.Upgrades
{
	public static class TurbochargerCarUpgradeDescriptions
	{
		private static readonly Enum<TurbochargerCarUpgradeDescription> _enum;

		[CompilerGenerated]
		private static readonly TurbochargerCarUpgradeDescription _003CTurbocharger1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TurbochargerCarUpgradeDescription _003CTurbocharger2_003Ek__BackingField;

		public static ReadOnlyEnum<TurbochargerCarUpgradeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TurbochargerCarUpgradeDescription Turbocharger1
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbocharger1_003Ek__BackingField;
			}
		}

		public static TurbochargerCarUpgradeDescription Turbocharger2
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbocharger2_003Ek__BackingField;
			}
		}

		private static TurbochargerCarUpgradeDescription New(string id, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
