using System;
using Framework.Replication.Enum;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Models.References.Achievement;
using Models.References.Weapon;

namespace Game.Global.UI.SkinCenter
{
	public class TemporaryWeaponValue : TemporaryEnumValue<WeaponSkinDescription>
	{
		private readonly WeaponBaseDescription _slot;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly UnlockedSkinsCategoryPrefsModel<WeaponSkinDescription> _unlockedSkinsCategoryPrefsModel;

		public override WeaponSkinDescription OriginalValue
		{
			get
			{
				return null;
			}
		}

		public TemporaryWeaponValue(WeaponBaseDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<WeaponSkinDescription> unlockedSkinsCategoryPrefsModel)
			: base((ReadOnlyEnum<WeaponSkinDescription>)null, (WeaponSkinDescription)null)
		{
		}

		protected override int GetCryptoPriceToBuy(WeaponSkinDescription selectedWeapon)
		{
			return 0;
		}

		protected override bool IsOwned(WeaponSkinDescription selectedWeapon)
		{
			return false;
		}

		protected override ValueTuple<int, int> GetParts(WeaponSkinDescription selectedWeapon)
		{
			return default(ValueTuple<int, int>);
		}

		protected override void SetValue(WeaponSkinDescription value)
		{
		}

		protected override int GetImprisonmentYearsRequired(WeaponSkinDescription value)
		{
			return 0;
		}

		protected override bool TryGetAchievementRequired(WeaponSkinDescription value, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		protected override int GetNewlyUnlockedCountFor(WeaponSkinDescription value)
		{
			return 0;
		}

		protected override void ClearNewlyUnlockedCountFor(WeaponSkinDescription value)
		{
		}

		public override int GetNewlyUnlockedCount()
		{
			return 0;
		}
	}
}
