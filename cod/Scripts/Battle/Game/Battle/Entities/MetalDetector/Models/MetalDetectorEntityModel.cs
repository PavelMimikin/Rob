using Game.Battle.EntityModel;
using Models.Models.MetalDetector;

namespace Game.Battle.Entities.MetalDetector.Models
{
	public class MetalDetectorEntityModel : Game.Battle.EntityModel.EntityModel
	{
		public readonly MetalDetectorModel ServerModel;

		public readonly MetalDetectorClientModel ClientModel;

		public MetalDetectorEntityModel(int id, MetalDetectorModel metalDetectorModel)
			: base(0)
		{
		}
	}
}
