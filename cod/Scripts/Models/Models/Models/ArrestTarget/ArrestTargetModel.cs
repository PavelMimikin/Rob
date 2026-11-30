using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.Arrest;
using Models.References.Arrest;
using Models.Utils.Collections.EventsSet;
using Models.Utils.LinkedQueue;

namespace Models.Models.ArrestTarget
{
	public class ArrestTargetModel
	{
		private readonly IPrimitiveData<ArrestStateDescription> _arrestState;

		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<long> _interruptArrestingEndTs;

		private int _copEntityId;

		private string _copName;

		private string _copClanTag;

		private readonly Dictionary<int, long> _handcuffEndTsByCop;

		private readonly ILinkedQueue<int> _handcuffingCops;

		private readonly Dictionary<int, long> _interruptArrestingEndTsByRobber;

		private readonly ILinkedQueue<int> _interruptArrestingRobbers;

		[CompilerGenerated]
		private readonly IEventsSet<FoundCopData> _003CCops_003Ek__BackingField;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public bool IsHandcuffActive
		{
			get
			{
				return false;
			}
		}

		public bool IsArrestingActive
		{
			get
			{
				return false;
			}
		}

		public bool IsArrestingFromKnockout
		{
			get
			{
				return false;
			}
		}

		public bool IsGettingUpActive
		{
			get
			{
				return false;
			}
		}

		public bool IsArrested
		{
			get
			{
				return false;
			}
		}

		public bool IsBribed
		{
			get
			{
				return false;
			}
		}

		public bool IsArrestFinished
		{
			get
			{
				return false;
			}
		}

		public ArrestStateDescription ArrestState
		{
			get
			{
				return null;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInterruptArrestingActive
		{
			get
			{
				return false;
			}
		}

		public long InterruptArrestingEndTs
		{
			get
			{
				return 0L;
			}
		}

		public int CopEntityId
		{
			get
			{
				return 0;
			}
		}

		public string CopName
		{
			get
			{
				return null;
			}
		}

		public string CopClanTag
		{
			get
			{
				return null;
			}
		}

		public IEventsSet<FoundCopData> Cops
		{
			[CompilerGenerated]
			get
			{
				return _003CCops_003Ek__BackingField;
			}
		}

		public ArrestTargetModel(IPrimitiveData<ArrestStateDescription> arrestState, IPrimitiveData<long> endTs, IPrimitiveData<long> interruptArrestingEndTs)
		{
		}

		public void StartHandcuff(long now, int copEntityId)
		{
		}

		public void InterruptHandcuff(int copEntityId)
		{
		}

		public void FinishHandcuff(long now, int copEntityId, string copName, string copClanTag, bool isFromKnockout)
		{
		}

		public void FinishArresting(long now)
		{
		}

		public void FinishArrestingByBribe(long now)
		{
		}

		private void FinishArrest(long endTs, ArrestStateDescription arrestState)
		{
		}

		public void StartInterruptArresting(long now, int robberEntityId)
		{
		}

		public void StopInterruptArresting(int robberEntityId)
		{
		}

		public void FinishInterruptArresting(long now, int robberEntityId)
		{
		}

		private void ClearCopsInfo()
		{
		}

		public void FinishGettingUp()
		{
		}

		public void StopArresting()
		{
		}
	}
}
