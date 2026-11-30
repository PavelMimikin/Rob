using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.Buyer;

namespace Game.Battle.Entities.BuyerEntity
{
	public class BuyerPrivateEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly BuyerModel _003CBuyerModel_003Ek__BackingField;

		public BuyerModel BuyerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuyerModel_003Ek__BackingField;
			}
		}

		public BuyerPrivateEntityModel(int entityId, BuyerModel buyerModel)
			: base(0)
		{
		}
	}
}
