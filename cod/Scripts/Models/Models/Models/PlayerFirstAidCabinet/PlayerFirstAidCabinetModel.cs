using Models.Data;

namespace Models.Models.PlayerFirstAidCabinet
{
	public class PlayerFirstAidCabinetModel
	{
		private readonly FirstAidCabinetPlayerData _data;

		public FirstAidCabinetPlayerData Data
		{
			get
			{
				return null;
			}
		}

		public PlayerFirstAidCabinetModel(FirstAidCabinetPlayerData dataFirstAidCabinets)
		{
		}

		public bool HasFirstAidCabinets()
		{
			return false;
		}
	}
}
