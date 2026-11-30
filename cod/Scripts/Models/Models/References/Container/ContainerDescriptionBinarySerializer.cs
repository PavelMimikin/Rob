using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Inventory;

namespace Models.References.Container
{
	public static class ContainerDescriptionBinarySerializer
	{
		public static void WriteContainerDescription(this IBinaryWriteStream stream0, ContainerDescription value)
		{
		}

		public static bool TryReadContainerDescription(this IBinaryReadStream stream0, ReadOnlyEnum<ContainerDrillDescription> ContainerDrillDescriptionEnum, ReadOnlyEnum<ContainerTypeDescription> ContainerTypeDescriptionEnum, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, out ContainerDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, out Lazy<IReadOnlyDictionary<CumulativeItemTypeDescription, int>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
