using Models.Data;
using Models.References.Cargo;

namespace Models.Models.CharacterCargo;

public class CharacterCargoModel
{
	private readonly CargoData _data;

	public bool HasCargo => false;

	public CargoDescription Cargo => null;

	public int CumulativePoints => 0;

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
