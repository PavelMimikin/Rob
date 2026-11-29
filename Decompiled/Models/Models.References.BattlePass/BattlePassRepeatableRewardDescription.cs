using System;
using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassRepeatableRewardDescription
{
	public int Price { get; }

	public Func<BattlePassRandomItemDescription> RandomItemFunc { get; }

	public BattlePassRandomItemDescription RandomItem => null;

	public BattlePassRepeatableRewardDescription(int price, Func<BattlePassRandomItemDescription> randomItemFunc)
	{
	}

	public static BattlePassRepeatableRewardDescription New(int price, BattlePassRandomItemDescription randomItem)
	{
		return null;
	}
}
