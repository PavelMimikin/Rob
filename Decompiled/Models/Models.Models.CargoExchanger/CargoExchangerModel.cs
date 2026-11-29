using Models.Data;
using Models.Models.PositionModel;
using Models.References.Cargo;

namespace Models.Models.CargoExchanger;

public class CargoExchangerModel
{
	private readonly CargoExchangerData _data;

	public LocationCargoExchangerDescription Description { get; }

	public IPositionModel InteractPositionModel { get; }

	public int CashAmount => 0;

	public int PutCargoQueueLength => 0;

	public CargoExchangerModel(LocationCargoExchangerDescription description, CargoExchangerData data)
	{
	}

	public int GetCargoCount(CargoDescription cargoDescription)
	{
		return 0;
	}

	public int GetAllCargosCount()
	{
		return 0;
	}

	public bool CheckAddCargo()
	{
		return false;
	}

	public void AddCargo(CargoDescription cargoDescription)
	{
	}

	public bool CheckExchange()
	{
		return false;
	}

	public void Exchange(int amount)
	{
	}

	public bool CheckArrest()
	{
		return false;
	}

	public void Arrest()
	{
	}

	public bool CheckTakeCash()
	{
		return false;
	}

	public void TakeCash(int amount)
	{
	}

	public CargoDescription GetCargoFromQueue(int index)
	{
		return null;
	}
}
