namespace Game.Battle.Taxes.Clan
{
	public class TaxCollectionClanModel
	{
		public bool HasClan;

		public bool IsPlayerLeader;

		public bool IsInClanSettlement;

		public bool HasConquests;

		public bool HasActiveTaxes;

		public long TaxCooldownEndTs;

		public long TimeToActiveTaxes;

		public bool CanPlayerSeeTimer
		{
			get
			{
				return false;
			}
		}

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
