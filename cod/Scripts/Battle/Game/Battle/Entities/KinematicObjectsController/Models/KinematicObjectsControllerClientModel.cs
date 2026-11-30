using System.Runtime.CompilerServices;
using Models.References.KinematicObject;

namespace Game.Battle.Entities.KinematicObjectsController.Models
{
	public class KinematicObjectsControllerClientModel
	{
		private const float _minThreshold = 0.01f;

		private const float _maxThreshold = 0.99f;

		[CompilerGenerated]
		private readonly KinematicObjectsControllerNormalizedPositionModel _003CNormalizedPositionModel_003Ek__BackingField;

		public KinematicObjectsControllerNormalizedPositionModel NormalizedPositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CNormalizedPositionModel_003Ek__BackingField;
			}
		}

		public KinematicObjectMovementStateDescription KinematicObjectsControllerState { get; set; }

		public bool IsMoving
		{
			get
			{
				return false;
			}
		}

		public bool HasState
		{
			get
			{
				return false;
			}
		}

		public KinematicObjectsControllerClientModel(KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel)
		{
		}
	}
}
