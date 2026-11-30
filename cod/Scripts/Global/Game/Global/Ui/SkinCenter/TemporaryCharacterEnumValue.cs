using System;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Game.Global.PlayerPrefsFile;
using Models.Models.CustomizationVersionModel;
using Models.References.Achievement;

namespace Game.Global.UI.SkinCenter
{
	public sealed class TemporaryCharacterEnumValue<T> : TemporaryEnumValue<T> where T : EnumItem
	{
		private readonly ICustomizationVersionModel _versionModel;

		private readonly Func<T> _originalValue;

		private readonly Func<T, int> _cryptoPriceValue;

		private readonly Func<T, bool> _isOwnedValue;

		private readonly Func<T, ValueTuple<int, int>> _partsValue;

		private readonly Func<T, int> _imprisonmentYearsRequired;

		private readonly UnlockedSkinsCategoryPrefsModel<T> _unlockedSkinsCategoryPrefsModel;

		public override T OriginalValue
		{
			get
			{
				return null;
			}
		}

		public TemporaryCharacterEnumValue(ReadOnlyEnum<T> @enum, ICustomizationVersionModel versionModel, Func<T> originalValue, Func<T, int> cryptoPriceValue, Func<T, bool> isOwnedValue, Func<T, ValueTuple<int, int>> partsValue, Func<T, int> imprisonmentYearsRequired, UnlockedSkinsCategoryPrefsModel<T> unlockedSkinsCategoryPrefsModel = null)
			: base((ReadOnlyEnum<T>)null, (T)null)
		{
		}

		protected override int GetCryptoPriceToBuy(T value)
		{
			return 0;
		}

		protected override bool IsOwned(T value)
		{
			return false;
		}

		protected override ValueTuple<int, int> GetParts(T value)
		{
			return default(ValueTuple<int, int>);
		}

		protected override void SetValue(T value)
		{
		}

		protected override int GetImprisonmentYearsRequired(T value)
		{
			return 0;
		}

		protected override bool TryGetAchievementRequired(T value, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		protected override int GetNewlyUnlockedCountFor(T value)
		{
			return 0;
		}

		protected override void ClearNewlyUnlockedCountFor(T value)
		{
		}

		public override int GetNewlyUnlockedCount()
		{
			return 0;
		}
	}
}
