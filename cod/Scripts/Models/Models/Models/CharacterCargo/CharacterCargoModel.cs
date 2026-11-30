using Models.Data;
using Models.References.Cargo;

namespace Models.Models.CharacterCargo
{
	public class CharacterCargoModel
	{
		private readonly CargoData _data;

		public bool HasCargo
		{
			get
			{
				return false;
			}
		}

		public CargoDescription Cargo
		{
			get
			{
				return null;
			}
		}

		public int CumulativePoints
		{
			get
			{
				return 0;
			}
		}

		public CharacterCargoModel(CargoData data)
		{
		}

		public void Set(CargoDescription cargoDescription, int cumulativePoints)
		{
		}

		public void Unset()
		{
		}
	}
}
