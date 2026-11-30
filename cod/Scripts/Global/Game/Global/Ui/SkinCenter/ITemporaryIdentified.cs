using System;
using Framework.Core.Identified;
using Framework.Replication.EnumItem;
using Models.References.Achievement;

namespace Game.Global.UI.SkinCenter
{
	public interface ITemporaryIdentified : IIdentified
	{
		new string Id { get; set; }

		string OriginalId { get; }

		string LastCanApplyId { get; set; }

		bool HasChanges { get; }

		int GetCryptoPriceToBuy();

		bool IsOwned(string id);

		bool TryGetItem(string id, out IEnumItem item);

		ValueTuple<int, int> GetParts(string id);

		int GetImprisonmentYearsRequired(string id);

		bool TryGetAchievementRequired(string id, out AchievementDescription achievementDescription);

		int GetNewlyUnlockedCountFor(string id);

		void ClearNewlyUnlockedFor(string id);

		int GetNewlyUnlockedCount();
	}
}
