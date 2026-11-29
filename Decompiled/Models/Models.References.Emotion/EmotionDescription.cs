using System;
using Models.References.Character;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Emotion;

[BinarySerializable]
public class EmotionDescription : MyEnumItem
{
	public bool IsAvailable { get; }

	public int CryptoCoinsPrice { get; }

	public int CompensationCryptoCoins { get; }

	public int ImprisonmentYearsRequired { get; }

	public bool IsHidden { get; }

	public bool HasPrice => false;

	public (int cryptoCoinsPrice, int imprisonmentYearsRequired) BuyParams => default;

	public Func<EmotionBlendTreeDescription> MalePreCastAnimationFunc { get; }

	public EmotionBlendTreeDescription MalePreCastAnimation => null;

	public Func<EmotionBlendTreeDescription> MaleCastAnimationFunc { get; }

	public EmotionBlendTreeDescription MaleCastAnimation => null;

	public Func<EmotionBlendTreeDescription> FemalePreCastAnimationFunc { get; }

	public EmotionBlendTreeDescription FemalePreCastAnimation => null;

	public Func<EmotionBlendTreeDescription> FemaleCastAnimationFunc { get; }

	public EmotionBlendTreeDescription FemaleCastAnimation => null;

	public EmotionDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, Func<EmotionBlendTreeDescription> malePreCastAnimationFunc, Func<EmotionBlendTreeDescription> maleCastAnimationFunc, Func<EmotionBlendTreeDescription> femalePreCastAnimationFunc, Func<EmotionBlendTreeDescription> femaleCastAnimationFunc, int compensationCryptoCoins = 0)
		: base(null, 0)
	{
	}
}
