using Game.Battle.Entities.Player.Recoil;
using UnityEngine;

namespace Game.Battle.Equipment.Weapon
{
	public class WeaponFireViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public SpriteRecoilViewDescription SpriteRecoilViewDescription { get; private set; }

		[field: SerializeField]
		public WeaponShotCameraViewDescription WeaponShotCameraViewDescription { get; private set; }

		[field: SerializeField]
		public WeaponSpreadViewDescription WeaponSpreadViewDescription { get; private set; }
	}
}
