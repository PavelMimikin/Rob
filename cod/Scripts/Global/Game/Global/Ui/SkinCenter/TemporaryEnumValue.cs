using System;
using Framework.Core.Identified;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Achievement;

namespace Game.Global.UI.SkinCenter
{
	public abstract class TemporaryEnumValue<T> : ITemporaryIdentified, IIdentified where T : class, IEnumItem
	{
		private readonly ReadOnlyEnum<T> _enum;

		protected T _value;

		public T Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int Version { get; private set; }

		public abstract T OriginalValue { get; }

		public T LastCanApplyValue { get; set; }

		public bool HasChanges
		{
			get
			{
				return false;
			}
		}

		public bool HasLastCanApplyChanges
		{
			get
			{
				return false;
			}
		}

		public string OriginalId
		{
			get
			{
				return null;
			}
		}

		public string Id
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string LastCanApplyId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected TemporaryEnumValue(ReadOnlyEnum<T> @enum, T value)
		{
		}

		public int GetCryptoPriceToBuy()
		{
			return 0;
		}

		public bool IsOwned(string id)
		{
			return false;
		}

		public bool TryGetItem(string id, out IEnumItem item)
		{
			item = null;
			return false;
		}

		public ValueTuple<int, int> GetParts(string id)
		{
			return default(ValueTuple<int, int>);
		}

		public int GetImprisonmentYearsRequired(string id)
		{
			return 0;
		}

		public bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription)
		{
			achievementDescription = null;
			return false;
		}

		public int GetNewlyUnlockedCountFor(string id)
		{
			return 0;
		}

		public void ClearNewlyUnlockedFor(string id)
		{
		}

		protected abstract int GetCryptoPriceToBuy(T value);

		protected abstract bool IsOwned(T value);

		protected abstract ValueTuple<int, int> GetParts(T value);

		protected abstract void SetValue(T value);

		protected abstract int GetImprisonmentYearsRequired(T value);

		protected abstract bool TryGetAchievementRequired(T value, out AchievementDescription achievementDescription);

		protected abstract int GetNewlyUnlockedCountFor(T value);

		protected abstract void ClearNewlyUnlockedCountFor(T value);

		public abstract int GetNewlyUnlockedCount();
	}
}
