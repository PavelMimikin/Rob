using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.BuilderLoot;

namespace Models.References.PlotLoot
{
	public static class PlotLootConfigBinarySerializer
	{
		public static void WritePlotLootConfig(this IBinaryWriteStream stream0, PlotLootConfig value)
		{
		}

		public static bool TryReadPlotLootConfig(this IBinaryReadStream stream0, ReadOnlyEnum<BuilderLootDescription> BuilderLootDescriptionEnum, out PlotLootConfig value0)
		{
			value0 = null;
			return false;
		}
	}
}
