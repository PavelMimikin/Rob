using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.Battle;

namespace Models.References.PointOfInterest
{
	public static class LocationPointOfInterestDescriptionBinarySerializer
	{
		public static void WriteLocationPointOfInterestDescription(this IBinaryWriteStream stream0, LocationPointOfInterestDescription value)
		{
		}

		public static bool TryReadLocationPointOfInterestDescription(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, ReadOnlyEnum<PointOfInterestDescription> PointOfInterestDescriptionEnum, out LocationPointOfInterestDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<HashSet<PlayerRoleDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
