using System;
using Framework.Replication.Enum;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Models.References.Achievement;
using Models.References.Helicopter;

namespace Game.Global.UI.SkinCenter
{
	public sealed class TemporaryHelicopterValue : TemporaryEnumValue<HelicopterDescription>
	{
		private readonly HelicopterSlotDescription _slot;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly UnlockedSkinsCategoryPrefsModel<HelicopterDescription> _unlockedSkinsPrefsModel;

		public override HelicopterDescription OriginalValue
		{
			get
			{
				return null;
			}
		}

		public TemporaryHelicopterValue(HelicopterSlotDescription slot, SkinCenterModel skinCenterModel, UnlockedSkinsCategoryPrefsModel<HelicopterDescription> unlockedSkinsPrefsModel)
			: base((ReadOnlyEnum<HelicopterDescription>)null, (HelicopterDescription)null)
		{
		}

		protected override int GetCryptoPriceToBuy(HelicopterDescription selectedHelicopter)
		{
			return 0;
		}

		protected override bool IsOwned(HelicopterDescription selectedHelicopter)
		{
			return false;
		}

		protected override ValueTuple<int, int> GetParts(HelicopterDescription selectedHelicopter)
		{
			return default(ValueTuple<int, int>);
		}

		protected override void SetValue(HelicopterDescription value)
		{
		}

		protected override int GetImprisonmentYearsRequired(HelicopterDescription value)
		{
			return 0;
		}

		protected override bool TryGetAchievementRequired(HelicopterDescription value, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		protected override int GetNewlyUnlockedCountFor(HelicopterDescription value)
		{
			return 0;
		}

		protected override void ClearNewlyUnlockedCountFor(HelicopterDescription value)
		{
		}

		public override int GetNewlyUnlockedCount()
		{
			return 0;
		}
	}
}
