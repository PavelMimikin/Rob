using Framework.Replication.Data.Primitive;

namespace Models.Models.Coins;

public class CoinsAccessModel
{
	private readonly IPrimitiveData<bool> _bankAccount;

	public bool HasAccess => false;

	public bool HasBankAccount => false;

	public CoinsAccessModel(IPrimitiveData<bool> bankAccount)
	{
	}

	public void AddBankAccount()
	{
	}

	public void RemoveAccount()
	{
	}

	public void Clear()
	{
	}
}
