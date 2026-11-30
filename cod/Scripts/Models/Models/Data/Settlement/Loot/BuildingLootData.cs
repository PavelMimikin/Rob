using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Loot
{
	public class BuildingLootData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CRemoveTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasCargo_003Ek__BackingField;

		public IPrimitiveData<long> RemoveTs
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public BuildingLootData(DatabaseBuilderLootData data)
		{
		}
	}
}
