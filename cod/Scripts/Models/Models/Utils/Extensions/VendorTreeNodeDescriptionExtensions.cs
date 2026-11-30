using Models.Models.Realm;
using Models.References.VendorTree;

namespace Models.Utils.Extensions
{
	public static class VendorTreeNodeDescriptionExtensions
	{
		public static bool TryGetParams(this VendorTreeNodeDescription node, RealmVersion realmVersion, out VendorTreeNodeParams nodeParams)
		{
			nodeParams = null;
			return false;
		}

		public static VendorTreeNodeParams GetParams(this VendorTreeNodeDescription node, RealmVersion realmVersion)
		{
			return null;
		}

		public static bool TryGetEnabledParams(this VendorTreeNodeDescription node, RealmVersion realmVersion, out VendorTreeNodeParams nodeParams)
		{
			nodeParams = null;
			return false;
		}

		public static bool IsEnabled(this VendorTreeNodeDescription node, RealmVersion realmVersion)
		{
			return false;
		}
	}
}
