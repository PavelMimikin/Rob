using Framework.Core.BinaryStream;

namespace Models.References.Building
{
	public static class BuildingTypeDescriptionBinarySerializer
	{
		public static void WriteBuildingTypeDescription(this IBinaryWriteStream stream0, BuildingTypeDescription value)
		{
		}

		public static bool TryReadBuildingTypeDescription(this IBinaryReadStream stream0, out BuildingTypeDescription value0)
		{
			value0 = null;
			return false;
		}
	}
}
