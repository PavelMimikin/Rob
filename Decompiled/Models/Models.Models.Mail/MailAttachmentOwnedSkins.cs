using Models.Models.OwnedItemsModel;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.Models.Mail;

public class MailAttachmentOwnedSkins
{
	public IOwnedItemsModel<CharacterBodyDescription> Bodies { get; }

	public IOwnedItemsModel<CharacterFBodyDescription> FBodies { get; }

	public IOwnedItemsModel<CharacterBagDescription> Bags { get; }

	public IOwnedItemsModel<CharacterMaskDescription> Masks { get; }

	public IOwnedItemsModel<CharacterKeychainDescription> Keychains { get; }

	public IOwnedItemsModel<CarDescription> Cars { get; }

	public IOwnedItemsModel<HelicopterDescription> Helicopters { get; }

	public IOwnedItemsModel<WeaponSkinDescription> WeaponSkins { get; }

	public MailAttachmentOwnedSkins(IOwnedItemsModel<CharacterBodyDescription> bodies, IOwnedItemsModel<CharacterFBodyDescription> fBodies, IOwnedItemsModel<CharacterBagDescription> bags, IOwnedItemsModel<CharacterMaskDescription> masks, IOwnedItemsModel<CharacterKeychainDescription> keychains, IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, IOwnedItemsModel<WeaponSkinDescription> weaponSkins)
	{
	}
}
