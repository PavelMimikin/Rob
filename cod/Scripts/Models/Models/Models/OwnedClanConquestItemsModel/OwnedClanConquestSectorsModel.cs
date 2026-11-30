using Framework.Replication.Data.Dictionary;
using Models.Data.Clan;
using Models.References.Realm;

namespace Models.Models.OwnedClanConquestItemsModel
{
	public class OwnedClanConquestSectorsModel : OwnedClanConquestItemsModel<SectorDescription, OwnedClanConquestSectorData>
	{
		public OwnedClanConquestSectorsModel(DictionaryData<SectorDescription, OwnedClanConquestSectorData> data)
			: base((DictionaryData<SectorDescription, OwnedClanConquestSectorData>)null)
		{
		}

		public override int GetClanBattleStartOffsetIndex(SectorDescription description)
		{
			return 0;
		}

		public override void ChangeClanBattleStartOffsetIndex(SectorDescription description, int startOffsetIndex)
		{
		}

		public override int GetItemCashReward(SectorDescription description)
		{
			return 0;
		}

		public override void SetItemCashReward(SectorDescription description, int amount)
		{
		}

		public override void ClearItemCashReward(SectorDescription description)
		{
		}
	}
}
