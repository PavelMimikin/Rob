using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Roulette
{
	public static class RouletteConfigBinarySerializer
	{
		public static void WriteRouletteConfig(this IBinaryWriteStream stream0, RouletteConfig value)
		{
		}

		public static bool TryReadRouletteConfig(this IBinaryReadStream stream0, ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptionEnum, ReadOnlyEnum<RoulettePhaseDescription> RoulettePhaseDescriptionEnum, out RouletteConfig value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptionEnum, out Lazy<IReadOnlyList<RouletteChipDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
