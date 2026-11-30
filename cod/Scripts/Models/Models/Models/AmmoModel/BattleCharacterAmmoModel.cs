using Framework.Replication.Data.Primitive;

namespace Models.Models.AmmoModel
{
	public class BattleCharacterAmmoModel : IAmmoModel
	{
		private readonly IPrimitiveData<int> _amountData;

		private readonly IPrimitiveData<bool> _hasArmor;

		public int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public BattleCharacterAmmoModel(IPrimitiveData<int> amountData, IPrimitiveData<bool> hasArmor)
		{
		}
	}
}
