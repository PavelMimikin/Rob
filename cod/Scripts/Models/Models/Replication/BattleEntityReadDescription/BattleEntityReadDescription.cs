using System.Runtime.CompilerServices;
using Models.Replication.BattleEntitiesDescriptions;
using Models.Replication.BattleEntityDescription;
using Models.Replication.EntityDataBuilder;
using Models.Replication.EntityStreamReader;

namespace Models.Replication.BattleEntityReadDescription
{
	public class BattleEntityReadDescription
	{
		[CompilerGenerated]
		private readonly BattleEntityReplicationDescription _003CReplicationDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEntityStreamReader _003CEntityStreamReader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEntityDataBuilder _003CEntityDataBuilder_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EntityCacheType _003CEntityCacheType_003Ek__BackingField;

		public BattleEntityReplicationDescription ReplicationDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CReplicationDescription_003Ek__BackingField;
			}
		}

		public IEntityStreamReader EntityStreamReader
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityStreamReader_003Ek__BackingField;
			}
		}

		public IEntityDataBuilder EntityDataBuilder
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityDataBuilder_003Ek__BackingField;
			}
		}

		public EntityCacheType EntityCacheType
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityCacheType_003Ek__BackingField;
			}
		}

		public BattleEntityReadDescription(BattleEntityReplicationDescription replicationDescription, IEntityStreamReader entityStreamReader, IEntityDataBuilder entityDataBuilder, EntityCacheType entityCacheType)
		{
		}
	}
}
