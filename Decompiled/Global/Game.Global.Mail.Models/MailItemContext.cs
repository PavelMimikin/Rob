using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.Mail;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Game.Global.Mail.Models;

public abstract record MailItemContext
{
	public record Cash : MailItemContext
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

		public int Amount => 0;

		public int ClaimedAmount => 0;

		private readonly MailModel _mailModel;

		public Cash(MailModel mailModel)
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

		[CompilerGenerated]
		public virtual bool Equals(Cash? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Cash(Cash original)
			: base(null)
		{
		}
	}

	public record Coins : MailItemContext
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

		public int Amount => 0;

		public bool IsClaimed => false;

		private readonly MailModel _mailModel;

		public Coins(MailModel mailModel)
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

		[CompilerGenerated]
		public virtual bool Equals(Coins? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Coins(Coins original)
			: base(null)
		{
		}
	}

	public record Crypto : MailItemContext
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

		public int Amount => 0;

		public bool IsClaimed => false;

		private readonly MailModel _mailModel;

		public Crypto(MailModel mailModel)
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

		[CompilerGenerated]
		public virtual bool Equals(Crypto? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Crypto(Crypto original)
			: base(null)
		{
		}
	}

	public record Item : MailItemContext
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

		public InventoryItemDescription Description => null;

		public int Amount => 0;

		public int ClaimedAmount => 0;

		private readonly MailAttachmentItemsModel _itemsModel;

		private readonly int _index;

		public Item(MailAttachmentItemsModel itemsModel, int index)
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

		[CompilerGenerated]
		public virtual bool Equals(Item? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Item(Item original)
			: base(null)
		{
		}
	}

	public record BodySkin(CharacterBodyDescription Description) : MailItemContext(null)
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

		public CharacterBodyDescription Description { get; set; }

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
		public virtual bool Equals(BodySkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BodySkin(BodySkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterBodyDescription Description)
		{
			Description = null;
		}
	}

	public record FBodySkin(CharacterFBodyDescription Description) : MailItemContext(null)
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

		public CharacterFBodyDescription Description { get; set; }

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
		public virtual bool Equals(FBodySkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected FBodySkin(FBodySkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterFBodyDescription Description)
		{
			Description = null;
		}
	}

	public record BagSkin(CharacterBagDescription Description) : MailItemContext(null)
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

		public CharacterBagDescription Description { get; set; }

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
		public virtual bool Equals(BagSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BagSkin(BagSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterBagDescription Description)
		{
			Description = null;
		}
	}

	public record MaskSkin(CharacterMaskDescription Description) : MailItemContext(null)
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

		public CharacterMaskDescription Description { get; set; }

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
		public virtual bool Equals(MaskSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MaskSkin(MaskSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterMaskDescription Description)
		{
			Description = null;
		}
	}

	public record KeychainSkin(CharacterKeychainDescription Description) : MailItemContext(null)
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

		public CharacterKeychainDescription Description { get; set; }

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
		public virtual bool Equals(KeychainSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KeychainSkin(KeychainSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CharacterKeychainDescription Description)
		{
			Description = null;
		}
	}

	public record CarSkin(CarDescription Description) : MailItemContext(null)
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

		public CarDescription Description { get; set; }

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
		public virtual bool Equals(CarSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CarSkin(CarSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CarDescription Description)
		{
			Description = null;
		}
	}

	public record HelicopterSkin(HelicopterDescription Description) : MailItemContext(null)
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

		public HelicopterDescription Description { get; set; }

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
		public virtual bool Equals(HelicopterSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HelicopterSkin(HelicopterSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out HelicopterDescription Description)
		{
			Description = null;
		}
	}

	public record WeaponSkin(WeaponSkinDescription Description) : MailItemContext(null)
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

		public WeaponSkinDescription Description { get; set; }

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
		public virtual bool Equals(WeaponSkin? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected WeaponSkin(WeaponSkin original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out WeaponSkinDescription Description)
		{
			Description = null;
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
	public virtual bool Equals(MailItemContext? other)
	{
		return false;
	}
}
