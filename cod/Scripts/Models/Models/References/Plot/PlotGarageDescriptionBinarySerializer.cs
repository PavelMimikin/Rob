using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Plot
{
	public static class PlotGarageDescriptionBinarySerializer
	{
		public static void WritePlotGarageDescription<T>(this IBinaryWriteStream stream0, PlotGarageDescription<T> value) where T : class, IEnumItem
		{
		}

		public static bool TryReadPlotGarageDescription<T>(this IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out PlotGarageDescription<T> value0) where T : class, IEnumItem
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy<T>(this IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> value0) where T : class, IEnumItem
		{
			value0 = null;
			return false;
		}
	}
}
