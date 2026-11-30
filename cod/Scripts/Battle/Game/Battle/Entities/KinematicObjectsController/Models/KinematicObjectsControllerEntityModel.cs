using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.KinematicObjectsController;

namespace Game.Battle.Entities.KinematicObjectsController.Models
{
	public class KinematicObjectsControllerEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly KinematicObjectsControllerModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerClientModel _003CClientModel_003Ek__BackingField;

		public KinematicObjectsControllerModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerEntityModel(int id, KinematicObjectsControllerModel serverModel, KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel)
			: base(0)
		{
		}
	}
}
