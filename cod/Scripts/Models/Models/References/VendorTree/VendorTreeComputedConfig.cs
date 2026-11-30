using Framework.Replication.Enum;
using Models.Models.Realm;
using Models.References.Realm;

namespace Models.References.VendorTree
{
	public class VendorTreeComputedConfig
	{
		private readonly RealmVersionedValues<RealmVersionedValue<VendorTreeVersionComputedConfig>> _versionConfigs;

		public VendorTreeComputedConfig(ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, VendorTreeConfig vendorTreeConfig, RealmVersionedDescriptionValues realmVersions)
		{
		}

		public VendorTreeVersionComputedConfig GetVersionConfig(RealmVersion realmVersion)
		{
			return null;
		}

		private static RealmVersionedValues<RealmVersionedValue<VendorTreeVersionComputedConfig>> BuildVersionConfigs(ReadOnlyEnum<VendorTreeNodeDescription> vendorTreeNodes, VendorTreeConfig vendorTreeConfig, RealmVersionedDescriptionValues realmVersions)
		{
			return null;
		}
	}
}
