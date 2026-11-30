using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.ShopPack;
using Models.References.Weapon;

namespace Game.Global.UI.SkinCenter
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class SkinCenterTab : IEquatable<SkinCenterTab>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Navigation : SkinCenterTab, IEquatable<Navigation>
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

			public Navigation(SkinCenterNavigationTabs Value)
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Navigation left, Navigation right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Navigation left, Navigation right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Navigation other)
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
				Value = default(SkinCenterNavigationTabs);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Character : SkinCenterTab, IEquatable<Character>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public CharacterTabDescription Value { get; set; }

			public Character(CharacterTabDescription Value)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Character left, Character right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Character left, Character right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Character other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Character([System.Runtime.CompilerServices.Nullable(1)] Character original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CharacterTabDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class CharacterWithColor : SkinCenterTab, IEquatable<CharacterWithColor>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public CharacterTabDescription Tab { get; set; }

			public CharacterColorType Type { get; set; }

			public CharacterWithColor(CharacterTabDescription Tab, CharacterColorType Type)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CharacterWithColor left, CharacterWithColor right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CharacterWithColor left, CharacterWithColor right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CharacterWithColor other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CharacterWithColor([System.Runtime.CompilerServices.Nullable(1)] CharacterWithColor original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CharacterTabDescription Tab, out CharacterColorType Type)
			{
				Tab = null;
				Type = default(CharacterColorType);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class CharacterWithTattoo : Character, IEquatable<CharacterWithTattoo>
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

			[System.Runtime.CompilerServices.NullableContext(0)]
			public CharacterWithTattoo(CharacterTabDescription Value)
				: base((CharacterTabDescription)null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CharacterWithTattoo left, CharacterWithTattoo right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CharacterWithTattoo left, CharacterWithTattoo right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Character other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CharacterWithTattoo other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CharacterWithTattoo(CharacterWithTattoo original)
				: base((CharacterTabDescription)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out CharacterTabDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Emotion : SkinCenterTab, IEquatable<Emotion>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public EmotionSlotDescription Value { get; set; }

			public Emotion(EmotionSlotDescription Value)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Emotion left, Emotion right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Emotion left, Emotion right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Emotion other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Emotion([System.Runtime.CompilerServices.Nullable(1)] Emotion original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out EmotionSlotDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Car : SkinCenterTab, IEquatable<Car>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public CarSlotDescription Value { get; set; }

			public Car(CarSlotDescription Value)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Car left, Car right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Car left, Car right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Car other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Car([System.Runtime.CompilerServices.Nullable(1)] Car original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out CarSlotDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Helicopter : SkinCenterTab, IEquatable<Helicopter>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public HelicopterSlotDescription Value { get; set; }

			public Helicopter(HelicopterSlotDescription Value)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Helicopter left, Helicopter right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Helicopter left, Helicopter right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Helicopter other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Helicopter([System.Runtime.CompilerServices.Nullable(1)] Helicopter original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out HelicopterSlotDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Weapon : SkinCenterTab, IEquatable<Weapon>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public WeaponBaseDescription Value { get; set; }

			public int Index { get; set; }

			public Weapon(WeaponBaseDescription Value, int Index)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Weapon left, Weapon right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Weapon left, Weapon right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Weapon other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Weapon([System.Runtime.CompilerServices.Nullable(1)] Weapon original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out WeaponBaseDescription Value, out int Index)
			{
				Value = null;
				Index = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class CryptoCoins : SkinCenterTab, IEquatable<CryptoCoins>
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

			public CryptoCoins(int Value)
				: base(null)
			{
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CryptoCoins left, CryptoCoins right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CryptoCoins left, CryptoCoins right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CryptoCoins other)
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
				Value = default(int);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class InventoryItem : SkinCenterTab, IEquatable<InventoryItem>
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(InventoryItem left, InventoryItem right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(InventoryItem left, InventoryItem right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(InventoryItem other)
			{
				return false;
			}

			[CompilerGenerated]
			protected InventoryItem(InventoryItem original)
				: base(null)
			{
			}

			public InventoryItem()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Pack : SkinCenterTab, IEquatable<Pack>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public ShopPackDescription Value { get; set; }

			public Pack(ShopPackDescription Value)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Pack left, Pack right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Pack left, Pack right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Pack other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Pack([System.Runtime.CompilerServices.Nullable(1)] Pack original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ShopPackDescription Value)
			{
				Value = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class BattlePassRewards : SkinCenterTab, IEquatable<BattlePassRewards>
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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(BattlePassRewards left, BattlePassRewards right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BattlePassRewards left, BattlePassRewards right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(SkinCenterTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BattlePassRewards other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BattlePassRewards(BattlePassRewards original)
				: base(null)
			{
			}

			public BattlePassRewards()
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(SkinCenterTab left, SkinCenterTab right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(SkinCenterTab left, SkinCenterTab right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(SkinCenterTab other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SkinCenterTab(SkinCenterTab original)
		{
		}

		protected SkinCenterTab()
		{
		}
	}
}
