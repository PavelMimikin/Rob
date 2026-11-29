using System;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;
using References.Attributes;

namespace Models.References.Debt;

[BinarySerializable]
public class DebtRewardItemDescription
{
	public int CryptoCoins { get; }

	public bool IsCryptoCoins => false;

	public Func<CharacterBodyDescription> BodySkinFunc { get; }

	public CharacterBodyDescription BodySkin => null;

	public bool IsBodySkin => false;

	public Func<CharacterFBodyDescription> FBodySkinFunc { get; }

	public CharacterFBodyDescription FBodySkin => null;

	public bool IsFBodySkin => false;

	public DebtRewardItemDescription(int cryptoCoins, Func<CharacterBodyDescription> bodySkinFunc, Func<CharacterFBodyDescription> fBodySkinFunc)
	{
	}

	public IEnumItem GetSkin()
	{
		return null;
	}

	public static DebtRewardItemDescription New<TItem>(TItem item)
	{
		return null;
	}
}
