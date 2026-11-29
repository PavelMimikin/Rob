using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Models.ClanBattleBetProcess;

public class ClanBattleBetProcessModel<T>
{
	private readonly IPrimitiveData<bool> _isAdding;

	private readonly IPrimitiveData<T> _item;

	private readonly IPrimitiveData<int> _periodIndex;

	private readonly IPrimitiveData<int> _amount;

	private readonly IPrimitiveData<string> _memberName;

	private readonly IPrimitiveData<long> _memberPublicId;

	private readonly IPrimitiveData<ClanRankDescription> _memberClanRank;

	public bool IsActive => false;

	public bool IsAdding => false;

	public bool IsRemoving => false;

	public T Item => default;

	public int PeriodIndex => 0;

	public int Amount => 0;

	public string MemberName => null;

	public long MemberPublicId => 0L;

	public ClanRankDescription MemberClanRank => null;

	public bool IsRequesting { get; set; }

	public ClanBattleBetProcessModel(IPrimitiveData<bool> isAdding, IPrimitiveData<T> item, IPrimitiveData<int> periodIndex, IPrimitiveData<int> amount, IPrimitiveData<string> memberName, IPrimitiveData<long> memberPublicId, IPrimitiveData<ClanRankDescription> memberClanRank)
	{
	}

	public void SetAdding(T item, int periodIndex, int amount, string memberName, long memberPublicId, ClanRankDescription memberClanRank)
	{
	}

	public void SetRemoving(T item, string memberName, long memberPublicId, ClanRankDescription memberClanRank)
	{
	}

	public void Unset()
	{
	}

	private void Set(bool isAdding, T item, int periodIndex, int amount, string memberName, long memberPublicId, ClanRankDescription memberClanRank)
	{
	}
}
