using System;
using Models.Models.BattlePass;

namespace Game.Global.BattlePass;

public readonly struct BattlePassRewardId(BattlePassRewardType type, int index) : IEquatable<BattlePassRewardId>
{
	public BattlePassRewardType Type { get; } = BattlePassRewardType.Free;

	public int Index { get; } = 0;

	public bool Equals(BattlePassRewardId other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(BattlePassRewardId left, BattlePassRewardId right)
	{
		return false;
	}

	public static bool operator !=(BattlePassRewardId left, BattlePassRewardId right)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
