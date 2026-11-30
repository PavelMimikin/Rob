using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Door;

namespace Models.References.WindowBlinds
{
	public static class MainBuildingWindowBlindsAffectionDescriptionBinarySerializer
	{
		public static void WriteMainBuildingWindowBlindsAffectionDescription(this IBinaryWriteStream stream0, MainBuildingWindowBlindsAffectionDescription value)
		{
		}

		public static bool TryReadMainBuildingWindowBlindsAffectionDescription(this IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, out MainBuildingWindowBlindsAffectionDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, out Lazy<IReadOnlyList<MainBuildingDoorSlotDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
