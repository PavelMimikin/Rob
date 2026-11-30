using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.Doors;
using Models.References.Door;

namespace Models.Data.Settlement.Builder
{
	public class DatabaseCompoundWallData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockDatabaseData _003CDefenseBlock_003Ek__BackingField;

		public ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public DefenseBlockDatabaseData DefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlock_003Ek__BackingField;
			}
		}
	}
}
