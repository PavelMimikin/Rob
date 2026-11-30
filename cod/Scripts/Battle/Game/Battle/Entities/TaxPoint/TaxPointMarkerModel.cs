namespace Game.Battle.Entities.TaxPoint
{
	public class TaxPointMarkerModel
	{
		public bool ShouldShowForSettlement { get; set; }

		public bool ShouldShowForClan { get; set; }

		public bool ShouldShow
		{
			get
			{
				return false;
			}
		}
	}
}
