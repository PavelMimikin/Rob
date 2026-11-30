using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Inventory;

namespace Models.Models.InitArmor
{
	public class InitArmorModel
	{
		private readonly IPrimitiveData<bool> _hasArmorData;

		private readonly IPrimitiveData<int> _amount;

		public InitArmorModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> data, IPrimitiveData<bool> hasArmorData)
		{
		}

		public void Init()
		{
		}

		private static IPrimitiveData<int> GetAmountModel(ReferenceMapData<EquipAmmoOrArmorSlotDescription, IPrimitiveData<int>> data)
		{
			return null;
		}
	}
}
