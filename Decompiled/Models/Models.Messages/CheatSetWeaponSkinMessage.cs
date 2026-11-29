using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Weapon;

namespace Models.Messages;

public class CheatSetWeaponSkinMessage : Message
{
	private readonly IPrimitiveData<WeaponSkinDescription> _weaponSkin;

	public WeaponSkinDescription WeaponSkin => null;

	public override string Type => null;

	public CheatSetWeaponSkinMessage(WeaponSkinDescription weaponSkin)
	{
	}

	public CheatSetWeaponSkinMessage()
	{
	}
}
