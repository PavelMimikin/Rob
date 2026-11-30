using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Builder;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.PlotBuilding
{
	public static class PlotBuildingDecoderDescriptions
	{
		private static readonly Enum<PlotBuildingDecoderDescription> _enum;

		[CompilerGenerated]
		private static readonly PlotBuildingDecoderDescription _003CUncommon_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlotBuildingDecoderDescription _003CEpic_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlotBuildingDecoderDescription _003CLegendary_003Ek__BackingField;

		public static ReadOnlyEnum<PlotBuildingDecoderDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PlotBuildingDecoderDescription Uncommon
		{
			[CompilerGenerated]
			get
			{
				return _003CUncommon_003Ek__BackingField;
			}
		}

		public static PlotBuildingDecoderDescription Epic
		{
			[CompilerGenerated]
			get
			{
				return _003CEpic_003Ek__BackingField;
			}
		}

		public static PlotBuildingDecoderDescription Legendary
		{
			[CompilerGenerated]
			get
			{
				return _003CLegendary_003Ek__BackingField;
			}
		}

		private static PlotBuildingDecoderDescription New(string id, int defensePoints, long castDuration, Func<InventoryItemDescription> itemFunc)
		{
			return null;
		}
	}
}
