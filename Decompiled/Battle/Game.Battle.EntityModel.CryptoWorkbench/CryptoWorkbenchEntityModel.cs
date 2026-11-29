using Models.Models.CryptoWorkbenchModel;

namespace Game.Battle.EntityModel.CryptoWorkbench;

public class CryptoWorkbenchEntityModel : EntityModel
{
	public CryptoWorkbenchPrivateModel CryptoWorkbenchPrivateModel { get; }

	public CryptoWorkbenchEntityModel(int entityId, CryptoWorkbenchPrivateModel cryptoWorkbenchPrivateModel)
		: base(0)
	{
	}
}
