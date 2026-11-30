using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Realm;

namespace Models.Data
{
	public class ClanConquestSectorsData : CompositeData
	{
		[CompilerGenerated]
		private readonly MigrationVersionData _003CMigrationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<SectorDescription, ClanConquestSectorData> _003CSectors_003Ek__BackingField;

		public MigrationVersionData MigrationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMigrationVersion_003Ek__BackingField;
			}
		}

		public ReferenceMapData<SectorDescription, ClanConquestSectorData> Sectors
		{
			[CompilerGenerated]
			get
			{
				return _003CSectors_003Ek__BackingField;
			}
		}
	}
}
