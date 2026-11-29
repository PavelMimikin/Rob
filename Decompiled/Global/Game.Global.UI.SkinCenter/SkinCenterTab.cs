using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.ShopPack;
using Models.References.Weapon;

namespace Game.Global.UI.SkinCenter;

public abstract record SkinCenterTab
{
	public record Navigation(SkinCenterNavigationTabs Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public SkinCenterNavigationTabs Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Navigation? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Navigation(Navigation original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out SkinCenterNavigationTabs Value)
		{
			Value = default;
		}
	}

	public record Character(CharacterTabDescription Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public CharacterTabDescription Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Character? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Character(Character original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterTabDescription Value)
		{
			Value = null;
		}
	}

	public record CharacterWithColor(CharacterTabDescription Tab, CharacterColorType Type) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public CharacterTabDescription Tab { get; set; }

		public CharacterColorType Type { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CharacterWithColor? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CharacterWithColor(CharacterWithColor original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterTabDescription Tab, out CharacterColorType Type)
		{
			Tab = null;
			Type = default;
		}
	}

	public record CharacterWithTattoo(CharacterTabDescription Value) : Character((CharacterTabDescription)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CharacterWithTattoo? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CharacterWithTattoo(CharacterWithTattoo original)
			: base((CharacterTabDescription)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out CharacterTabDescription Value)
		{
			Value = null;
		}
	}

	public record Emotion(EmotionSlotDescription Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public EmotionSlotDescription Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Emotion? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Emotion(Emotion original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out EmotionSlotDescription Value)
		{
			Value = null;
		}
	}

	public record Car(CarSlotDescription Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public CarSlotDescription Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Car? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Car(Car original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CarSlotDescription Value)
		{
			Value = null;
		}
	}

	public record Helicopter(HelicopterSlotDescription Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public HelicopterSlotDescription Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Helicopter? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Helicopter(Helicopter original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out HelicopterSlotDescription Value)
		{
			Value = null;
		}
	}

	public record Weapon(WeaponBaseDescription Value, int Index) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public WeaponBaseDescription Value { get; set; }

		public int Index { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Weapon? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Weapon(Weapon original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out WeaponBaseDescription Value, out int Index)
		{
			Value = null;
			Index = default;
		}
	}

	public record CryptoCoins(int Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CryptoCoins? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CryptoCoins(CryptoCoins original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Value)
		{
			Value = default;
		}
	}

	public record InventoryItem() : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(InventoryItem? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected InventoryItem(InventoryItem original)
			: base(null)
		{
		}
	}

	public record Pack(ShopPackDescription Value) : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public ShopPackDescription Value { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Pack? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Pack(Pack original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ShopPackDescription Value)
		{
			Value = null;
		}
	}

	public record BattlePassRewards() : SkinCenterTab(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(BattlePassRewards? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BattlePassRewards(BattlePassRewards original)
			: base(null)
		{
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(SkinCenterTab? other)
	{
		return false;
	}
}
