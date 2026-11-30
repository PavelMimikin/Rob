using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Container;

namespace Models.Data
{
	public class ContainerData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationContainerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CDrillEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CCashWithdrawalEventToggle_003Ek__BackingField;

		public LocationContainerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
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

		public IPrimitiveData<long> DrillEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> CashWithdrawalEventToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CCashWithdrawalEventToggle_003Ek__BackingField;
			}
		}

		public ContainerData(LocationContainerDescription description)
		{
		}
	}
}
