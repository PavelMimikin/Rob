using Models.References.Weapon;

namespace Game.Battle.EntityModel.BattleCharacter.Reloading
{
	public class CharacterReloadingModel
	{
		public WeaponDescription Weapon { get; set; }

		public bool IsReloadingSelectedWeapon { get; set; }

		public bool IsBackgroundReloading { get; set; }

		public bool IsReloadingBySingleBullet { get; set; }

		public float Progress { get; set; }

		public int CastIndex { get; set; }
	}
}
