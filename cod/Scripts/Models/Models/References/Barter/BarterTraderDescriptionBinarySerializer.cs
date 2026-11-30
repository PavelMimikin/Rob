using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Barter
{
	public static class BarterTraderDescriptionBinarySerializer
	{
		public static void WriteBarterTraderDescription(this IBinaryWriteStream stream0, BarterTraderDescription value)
		{
		}

		public static bool TryReadBarterTraderDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BarterRecipeDescription> BarterRecipeDescriptionEnum, out BarterTraderDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<BarterRecipeDescription> BarterRecipeDescriptionEnum, out Lazy<IReadOnlyList<BarterRecipeDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
