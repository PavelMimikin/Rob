using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Models.OwnedClanConquestItemsModel
{
	public class OwnedClanConquestObjectsModel : OwnedClanConquestItemsModel<ClanConquestObjectTypeDescription, IPrimitiveData<int>>
	{
		public OwnedClanConquestObjectsModel(DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData<int>> data)
			: base((DictionaryData<ClanConquestObjectTypeDescription, IPrimitiveData<int>>)null)
		{
		}

		public override int GetClanBattleStartOffsetIndex(ClanConquestObjectTypeDescription description)
		{
			return 0;
		}

		public override void ChangeClanBattleStartOffsetIndex(ClanConquestObjectTypeDescription description, int startOffsetIndex)
		{
		}

		public override int GetItemCashReward(ClanConquestObjectTypeDescription description)
		{
			return 0;
		}

		public override void SetItemCashReward(ClanConquestObjectTypeDescription description, int amount)
		{
		}

		public override void ClearItemCashReward(ClanConquestObjectTypeDescription description)
		{
		}
	}
}
