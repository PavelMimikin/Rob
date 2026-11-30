using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.BuilderLoot;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.BuilderLoot
{
	public static class BuilderLootDescriptions
	{
		private static readonly Enum<BuilderLootDescription> _enum;

		[CompilerGenerated]
		private static readonly BuilderLootDescription _003CBuildingLoot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BuilderLootDescription _003CPlotLoot_003Ek__BackingField;

		public static ReadOnlyEnum<BuilderLootDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BuilderLootDescription BuildingLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingLoot_003Ek__BackingField;
			}
		}

		public static BuilderLootDescription PlotLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotLoot_003Ek__BackingField;
			}
		}

		private static BuilderLootDescription New(string id, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription)
		{
			return null;
		}
	}
}
