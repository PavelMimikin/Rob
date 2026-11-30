using Models.Models.Realm;

namespace Models.References.Realm
{
	public class RealmMapComputedConfig
	{
		private readonly RealmVersionedValues<RealmVersionedValue<RealmMapVersionComputedConfig>> _versionConfigs;

		public RealmMapComputedConfig(RealmVersionedDescriptionValues realmVersions)
		{
		}

		public RealmMapVersionComputedConfig GetVersionConfig(RealmVersion realmVersion)
		{
			return null;
		}
	}
}
