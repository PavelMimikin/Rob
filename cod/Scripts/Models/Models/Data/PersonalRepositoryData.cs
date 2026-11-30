using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class PersonalRepositoryData : CompositeData
	{
		[CompilerGenerated]
		private readonly InventoryData _003CInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CLineCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CTakeOnlyLinesCount_003Ek__BackingField;

		public InventoryData Inventory
		{
			[CompilerGenerated]
			get
			{
				return _003CInventory_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> LineCount
		{
			[CompilerGenerated]
			get
			{
				return _003CLineCount_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> TakeOnlyLinesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeOnlyLinesCount_003Ek__BackingField;
			}
		}
	}
}
