using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.CashWithdrawal;
using Models.Models.PositionModel;
using Models.Models.PrimitiveModel;
using Models.References.Container;

namespace Models.Models.Container
{
	public class ContainerModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationContainerDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CInteractPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<UnlockStateDescription> _003CUnlockState_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CIsEmpty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CDrillEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CashWithdrawalEventModel _003CCashWithdrawalEventToggle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NoReplicationPrimitiveModel<int> _003CDrillInitiatorEntityId_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public LocationContainerDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPositionModel InteractPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPositionModel_003Ek__BackingField;
			}
		}

		public IPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<UnlockStateDescription> UnlockState
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockState_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> IsEmpty
		{
			[CompilerGenerated]
			get
			{
				return _003CIsEmpty_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> DrillEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillEndTs_003Ek__BackingField;
			}
		}

		public CashWithdrawalEventModel CashWithdrawalEventToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CCashWithdrawalEventToggle_003Ek__BackingField;
			}
		}

		public NoReplicationPrimitiveModel<int> DrillInitiatorEntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CDrillInitiatorEntityId_003Ek__BackingField;
			}
		}

		public bool HasDrill
		{
			get
			{
				return false;
			}
		}

		public ContainerModel(int id, ContainerData data)
		{
		}

		public bool IsBeingDrilled(long now)
		{
			return false;
		}

		public void FinishDrill()
		{
		}

		public void RemoveDrill()
		{
		}

		public void StartDrill(long endTs, int initiatorEntityId)
		{
		}
	}
}
