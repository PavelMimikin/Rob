using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;
using References.Attributes;

namespace Models.References.Debt
{
	[BinarySerializable]
	public class DebtRewardItemDescription
	{
		[CompilerGenerated]
		private readonly int _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBodyDescription> _003CBodySkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFBodyDescription> _003CFBodySkinFunc_003Ek__BackingField;

		public int CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public bool IsCryptoCoins
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterBodyDescription> BodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterBodyDescription BodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsBodySkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterFBodyDescription> FBodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterFBodyDescription FBodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsFBodySkin
		{
			get
			{
				return false;
			}
		}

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
}
