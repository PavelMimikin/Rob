using System.Runtime.CompilerServices;
using Models.Models.CryptoWorkbenchModel;

namespace Game.Battle.EntityModel.CryptoWorkbench
{
	public class CryptoWorkbenchEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CryptoWorkbenchPrivateModel _003CCryptoWorkbenchPrivateModel_003Ek__BackingField;

		public CryptoWorkbenchPrivateModel CryptoWorkbenchPrivateModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchPrivateModel_003Ek__BackingField;
			}
		}

		public CryptoWorkbenchEntityModel(int entityId, CryptoWorkbenchPrivateModel cryptoWorkbenchPrivateModel)
			: base(0)
		{
		}
	}
}
