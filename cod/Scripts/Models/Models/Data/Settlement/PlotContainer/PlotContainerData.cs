using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement.PlotContainer
{
	public class PlotContainerData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsOpened_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreachEntityData _003CBreachEntityData_003Ek__BackingField;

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

		public BreachEntityData BreachEntityData
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachEntityData_003Ek__BackingField;
			}
		}

		public PlotContainerData(BreachEntityData breachEntityData)
		{
		}
	}
}
