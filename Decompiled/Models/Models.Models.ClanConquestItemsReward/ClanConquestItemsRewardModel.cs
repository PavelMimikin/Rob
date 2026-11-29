using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanConquestItemsReward;

public class ClanConquestItemsRewardModel
{
	private static readonly long _noValue;

	private readonly IPrimitiveData<long> _data;

	public bool IsActive => false;

	public long CooldownStartTs => 0L;

	public long CooldownEndTs => 0L;

	public ClanConquestItemsRewardModel(IPrimitiveData<long> data)
	{
	}

	public void SetCooldownStartTs(long startTs)
	{
	}

	public void Deactivate()
	{
	}
}
