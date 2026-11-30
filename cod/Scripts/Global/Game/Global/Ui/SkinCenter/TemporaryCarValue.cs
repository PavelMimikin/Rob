using System;
using Framework.Replication.Enum;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Models.References.Achievement;
using Models.References.Car;

namespace Game.Global.UI.SkinCenter
{
	public sealed class TemporaryCarValue : TemporaryEnumValue<CarDescription>
	{
		private readonly CarSlotDescription _slot;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly UnlockedSkinsCategoryPrefsModel<CarDescription> _unlockedSkinsPrefsModel;

		public override CarDescription OriginalValue
		{
			get
			{
				return null;
			}
		}

		public TemporaryCarValue(CarSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<CarDescription> unlockedSkinsPrefsModel)
			: base((ReadOnlyEnum<CarDescription>)null, (CarDescription)null)
		{
		}

		protected override int GetCryptoPriceToBuy(CarDescription selectedCar)
		{
			return 0;
		}

		protected override bool IsOwned(CarDescription selectedCar)
		{
			return false;
		}

		protected override ValueTuple<int, int> GetParts(CarDescription selectedCar)
		{
			return default(ValueTuple<int, int>);
		}

		protected override void SetValue(CarDescription value)
		{
		}

		protected override int GetImprisonmentYearsRequired(CarDescription value)
		{
			return 0;
		}

		protected override bool TryGetAchievementRequired(CarDescription value, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		protected override int GetNewlyUnlockedCountFor(CarDescription value)
		{
			return 0;
		}

		protected override void ClearNewlyUnlockedCountFor(CarDescription value)
		{
		}

		public override int GetNewlyUnlockedCount()
		{
			return 0;
		}
	}
}
