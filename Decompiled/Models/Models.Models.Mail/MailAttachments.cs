using System.Collections.Generic;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Models.Mail;

public class MailAttachments
{
	public int CryptoCoinsAmount { get; }

	public int CoinsAmount { get; }

	public int CashAmount { get; }

	public HashSet<CharacterBodyDescription> Bodies { get; }

	public HashSet<CharacterFBodyDescription> FBodies { get; }

	public HashSet<CharacterBagDescription> Bags { get; }

	public HashSet<CharacterMaskDescription> Masks { get; }

	public HashSet<CharacterKeychainDescription> Keychains { get; }

	public HashSet<CarDescription> Cars { get; }

	public HashSet<HelicopterDescription> Helicopters { get; }

	public HashSet<WeaponSkinDescription> WeaponSkins { get; }

	public List<(InventoryItemDescription Item, int Amount)> Items { get; }

	public MailAttachments(int cryptoCoinsAmount, int coinsAmount, int cashAmount, HashSet<CharacterBodyDescription> bodies, HashSet<CharacterFBodyDescription> fBodies, HashSet<CharacterBagDescription> bags, HashSet<CharacterMaskDescription> masks, HashSet<CharacterKeychainDescription> keychains, HashSet<CarDescription> cars, HashSet<HelicopterDescription> helicopters, HashSet<WeaponSkinDescription> weaponSkins, List<(InventoryItemDescription Item, int Amount)> items)
	{
	}
}
