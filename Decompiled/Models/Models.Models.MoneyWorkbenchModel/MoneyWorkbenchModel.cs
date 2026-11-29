using Framework.Replication.Data.Primitive;
using Models.Data.Settlement.MoneyWorkbench;
using Models.Models.DescriptionModel;
using Models.Models.MoneyWorkbenchDestroy;
using Models.Models.MoneyWorkbenchInitialize;
using Models.Models.MoneyWorkbenchUpgrades;
using Models.References.MoneyWorkbench;

namespace Models.Models.MoneyWorkbenchModel;

public class MoneyWorkbenchModel : IMoneyWorkbenchModel
{
	private readonly MoneyWorkbenchData _data;

	private readonly IPrimitiveData<bool> _isLaunderingCableBroken;

	public DescriptionModel<LocationMoneyWorkbenchDescription> DescriptionModel { get; }

	public MoneyWorkbenchDestroyModel DestroyModel { get; }

	public MoneyWorkbenchInitializeModel InitializeModel { get; }

	public MoneyWorkbenchUpgradesModel UpgradesModel { get; }

	public int DirtyAmount => 0;

	public int CleanAmount => 0;

	public long LastTickTs => 0L;

	public bool IsLaunderingActive => false;

	public int PoopPileCount => 0;

	public bool HasPoopPile => false;

	public bool IsLaunderingCableBroken => false;

	public MoneyWorkbenchModel(MoneyWorkbenchData data, IPrimitiveData<bool> isLaunderingCableBroken)
	{
	}

	public void Set(int dirtyAmount, int cleanAmount, long lastTickTs)
	{
	}

	public void Clear()
	{
	}

	public bool CheckTakeDirty()
	{
		return false;
	}

	public void TakeDirty(int amount)
	{
	}

	public void StartLaundering(long now)
	{
	}

	public void StopLaundering(int dirtyAmount, int cleanAmount, long lastTickTs)
	{
	}

	public bool HasPooped(long publicId)
	{
		return false;
	}

	public void Poop(long publicId)
	{
	}

	public void ClearPoopPile()
	{
	}
}
