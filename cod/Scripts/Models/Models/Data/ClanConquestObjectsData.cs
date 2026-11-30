using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.References.ClanBattle;

namespace Models.Data
{
	public class ClanConquestObjectsData : CompositeData
	{
		[CompilerGenerated]
		private readonly MigrationVersionData _003CMigrationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> _003CObjects_003Ek__BackingField;

		public MigrationVersionData MigrationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CMigrationVersion_003Ek__BackingField;
			}
		}

		public ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> Objects
		{
			[CompilerGenerated]
			get
			{
				return _003CObjects_003Ek__BackingField;
			}
		}
	}
}
