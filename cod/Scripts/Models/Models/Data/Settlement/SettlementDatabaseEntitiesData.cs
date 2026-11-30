using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Dictionary;
using Models.Data.DefenseBlock;
using Models.Data.Settlement.Doors;

namespace Models.Data.Settlement
{
	public class SettlementDatabaseEntitiesData : CompositeData
	{
		[CompilerGenerated]
		private readonly DictionaryData<string, DatabaseKinematicObjectsControllerData> _003CKinematicObjectsControllers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DictionaryData<string, DefenseBlockDatabaseData> _003CDefenseBlocks_003Ek__BackingField;

		public DictionaryData<string, DatabaseKinematicObjectsControllerData> KinematicObjectsControllers
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllers_003Ek__BackingField;
			}
		}

		public DictionaryData<string, DefenseBlockDatabaseData> DefenseBlocks
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocks_003Ek__BackingField;
			}
		}
	}
}
