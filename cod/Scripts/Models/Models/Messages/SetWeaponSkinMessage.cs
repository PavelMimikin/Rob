using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Weapon;

namespace Models.Messages
{
	public class SetWeaponSkinMessage : Message
	{
		private readonly IPrimitiveData<WeaponSkinDescription> _weaponSkin;

		public WeaponSkinDescription WeaponSkin
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public SetWeaponSkinMessage(WeaponSkinDescription weaponSkin)
		{
		}

		public SetWeaponSkinMessage()
		{
		}
	}
}
