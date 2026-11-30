using System;
using System.Runtime.CompilerServices;
using Models.References.Character;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Emotion
{
	[BinarySerializable]
	public class EmotionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompensationCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CImprisonmentYearsRequired_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionBlendTreeDescription> _003CMalePreCastAnimationFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionBlendTreeDescription> _003CMaleCastAnimationFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionBlendTreeDescription> _003CFemalePreCastAnimationFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionBlendTreeDescription> _003CFemaleCastAnimationFunc_003Ek__BackingField;

		public bool IsAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailable_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public int CompensationCryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCompensationCryptoCoins_003Ek__BackingField;
			}
		}

		public int ImprisonmentYearsRequired
		{
			[CompilerGenerated]
			get
			{
				return _003CImprisonmentYearsRequired_003Ek__BackingField;
			}
		}

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool HasPrice
		{
			get
			{
				return false;
			}
		}

		[TupleElementNames(new string[] { "cryptoCoinsPrice", "imprisonmentYearsRequired" })]
		public ValueTuple<int, int> BuyParams
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		public Func<EmotionBlendTreeDescription> MalePreCastAnimationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMalePreCastAnimationFunc_003Ek__BackingField;
			}
		}

		public EmotionBlendTreeDescription MalePreCastAnimation
		{
			get
			{
				return null;
			}
		}

		public Func<EmotionBlendTreeDescription> MaleCastAnimationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMaleCastAnimationFunc_003Ek__BackingField;
			}
		}

		public EmotionBlendTreeDescription MaleCastAnimation
		{
			get
			{
				return null;
			}
		}

		public Func<EmotionBlendTreeDescription> FemalePreCastAnimationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFemalePreCastAnimationFunc_003Ek__BackingField;
			}
		}

		public EmotionBlendTreeDescription FemalePreCastAnimation
		{
			get
			{
				return null;
			}
		}

		public Func<EmotionBlendTreeDescription> FemaleCastAnimationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFemaleCastAnimationFunc_003Ek__BackingField;
			}
		}

		public EmotionBlendTreeDescription FemaleCastAnimation
		{
			get
			{
				return null;
			}
		}

		public EmotionDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, Func<EmotionBlendTreeDescription> malePreCastAnimationFunc, Func<EmotionBlendTreeDescription> maleCastAnimationFunc, Func<EmotionBlendTreeDescription> femalePreCastAnimationFunc, Func<EmotionBlendTreeDescription> femaleCastAnimationFunc, int compensationCryptoCoins = 0)
			: base(null, 0)
		{
		}
	}
}
