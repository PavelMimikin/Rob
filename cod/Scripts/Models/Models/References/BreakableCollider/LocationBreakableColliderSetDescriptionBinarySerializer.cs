using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;
using Models.References.HideObject;

namespace Models.References.BreakableCollider
{
	public static class LocationBreakableColliderSetDescriptionBinarySerializer
	{
		public static void WriteLocationBreakableColliderSetDescription(this IBinaryWriteStream stream0, LocationBreakableColliderSetDescription value)
		{
		}

		public static bool TryReadLocationBreakableColliderSetDescription(this IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out LocationBreakableColliderSetDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList<LocationHideObjectDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
