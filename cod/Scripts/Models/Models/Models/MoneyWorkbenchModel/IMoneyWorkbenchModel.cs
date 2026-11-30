using Models.Models.DescriptionModel;
using Models.Models.MoneyWorkbenchDestroy;
using Models.Models.MoneyWorkbenchInitialize;
using Models.Models.MoneyWorkbenchUpgrades;
using Models.References.MoneyWorkbench;

namespace Models.Models.MoneyWorkbenchModel
{
	public interface IMoneyWorkbenchModel
	{
		DescriptionModel<LocationMoneyWorkbenchDescription> DescriptionModel { get; }

		MoneyWorkbenchDestroyModel DestroyModel { get; }

		MoneyWorkbenchInitializeModel InitializeModel { get; }

		MoneyWorkbenchUpgradesModel UpgradesModel { get; }

		int DirtyAmount { get; }

		int CleanAmount { get; }

		long LastTickTs { get; }

		bool IsLaunderingActive { get; }

		int PoopPileCount { get; }

		bool HasPoopPile { get; }

		bool IsLaunderingCableBroken { get; }

		void Set(int dirtyAmount, int cleanAmount, long lastTickTs);

		void Clear();

		bool CheckTakeDirty();

		void TakeDirty(int amount);

		void StartLaundering(long now);

		void StopLaundering(int dirtyAmount, int cleanAmount, long lastTickTs);

		bool HasPooped(long publicId);

		void Poop(long publicId);

		void ClearPoopPile();
	}
}
