using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Models.Models.Arrest;
using Models.References.Arrest;
using Models.Utils.Collections.EventsSet;
using Models.Utils.LinkedQueue;

namespace Models.Models.ArrestTarget;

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

	public bool IsActive => false;

	public bool IsHandcuffActive => false;

	public bool IsArrestingActive => false;

	public bool IsArrestingFromKnockout => false;

	public bool IsGettingUpActive => false;

	public bool IsArrested => false;

	public bool IsBribed => false;

	public bool IsArrestFinished => false;

	public ArrestStateDescription ArrestState => null;

	public long EndTs => 0L;

	public bool IsInterruptArrestingActive => false;

	public long InterruptArrestingEndTs => 0L;

	public int CopEntityId => 0;

	public string CopName => null;

	public string CopClanTag => null;

	public IEventsSet<FoundCopData> Cops { get; }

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
