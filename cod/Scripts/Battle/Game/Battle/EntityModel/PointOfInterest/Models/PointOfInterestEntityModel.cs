using System.Runtime.CompilerServices;
using Models.Models.PointOfInterest;

namespace Game.Battle.EntityModel.PointOfInterest.Models
{
	public class PointOfInterestEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PointOfInterestModel _003CServerModel_003Ek__BackingField;

		public PointOfInterestModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public PointOfInterestEntityModel(int id, PointOfInterestModel serverModel)
			: base(0)
		{
		}
	}
}
