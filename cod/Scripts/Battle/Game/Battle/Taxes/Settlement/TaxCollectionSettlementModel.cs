namespace Game.Battle.Taxes.Settlement
{
	public class TaxCollectionSettlementModel
	{
		public bool HasSettlementOwner;

		public bool IsPlayerOwner;

		public bool HasActiveTaxes;

		public long TimeToActiveTaxes;

		public long TaxCooldownEndTs;

		public string OwnerNickname;

		public bool CanPlayerStartCollection
		{
			get
			{
				return false;
			}
		}

		public bool CanTakeTax
		{
			get
			{
				return false;
			}
		}
	}
}
