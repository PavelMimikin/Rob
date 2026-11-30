using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.Storage
{
	public class StorageBoxData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CBreachData_003Ek__BackingField;

		public IPrimitiveData<bool> IsOpened
		{
			[CompilerGenerated]
			get
			{
				return _003CIsOpened_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEmpty_003Ek__BackingField;
			}
		}

		public BreachEntityData BreachData
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachData_003Ek__BackingField;
			}
		}

		public StorageBoxData(BreachEntityData breachEntityData)
		{
		}
	}
}
