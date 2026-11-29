using Models.Data;
using Models.Utils.RealmAssetsValues;

namespace Models.Models.RealmAssetsValues;

public class RealmAssetsValuesModel
{
	private readonly RealmAssetsValuesData _realmAssetsValues;

	public int ClearCash => 0;

	public int ThingsValue => 0;

	public int VehiclesValue => 0;

	public int ImmovableValue => 0;

	public int VendorTreeValue => 0;

	public int LandValue => 0;

	public int ClanValue => 0;

	public int BribeValue => 0;

	private int AssetsValue => 0;

	public bool IsVipActive => false;

	public int TotalValue => 0;

	public RealmAssetsValuesModel(RealmAssetsValuesData realmAssetsValues)
	{
	}

	public void Set(RealmAssetsValuesCounter counter, int clearCash, bool isVipActive)
	{
	}

	public void AddBribeValue(int value)
	{
	}

	public void Clear()
	{
	}

	private int CalculateAssetsValue()
	{
		return 0;
	}
}
