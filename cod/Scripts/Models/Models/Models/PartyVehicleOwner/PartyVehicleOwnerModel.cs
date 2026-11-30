namespace Models.Models.PartyVehicleOwner
{
	public class PartyVehicleOwnerModel
	{
		private const string _emptyId = null;

		public string OwnerId { get; private set; }

		public bool IsHaveOwner
		{
			get
			{
				return false;
			}
		}

		public void Set(string ownerId)
		{
		}

		public void Clear()
		{
		}
	}
}
