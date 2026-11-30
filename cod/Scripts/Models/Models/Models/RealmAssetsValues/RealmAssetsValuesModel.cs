using Models.Data;
using Models.Utils.RealmAssetsValues;

namespace Models.Models.RealmAssetsValues
{
	public class RealmAssetsValuesModel
	{
		private readonly RealmAssetsValuesData _realmAssetsValues;

		public int ClearCash
		{
			get
			{
				return 0;
			}
		}

		public int ThingsValue
		{
			get
			{
				return 0;
			}
		}

		public int VehiclesValue
		{
			get
			{
				return 0;
			}
		}

		public int ImmovableValue
		{
			get
			{
				return 0;
			}
		}

		public int VendorTreeValue
		{
			get
			{
				return 0;
			}
		}

		public int LandValue
		{
			get
			{
				return 0;
			}
		}

		public int ClanValue
		{
			get
			{
				return 0;
			}
		}

		public int BribeValue
		{
			get
			{
				return 0;
			}
		}

		private int AssetsValue
		{
			get
			{
				return 0;
			}
		}

		public bool IsVipActive
		{
			get
			{
				return false;
			}
		}

		public int TotalValue
		{
			get
			{
				return 0;
			}
		}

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
}
