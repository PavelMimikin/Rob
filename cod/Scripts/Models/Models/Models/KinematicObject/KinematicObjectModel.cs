using System.Runtime.CompilerServices;
using Models.Models.KinematicObjectDestroy;
using Models.Models.KinematicObjectInitialize;
using Models.Models.KinematicObjectTransform;
using Models.Models.KinematicObjectVelocities;
using Models.References.KinematicObject;
using Models.Utils.Data.Colliders;

namespace Models.Models.KinematicObject
{
	public class KinematicObjectModel
	{
		[CompilerGenerated]
		private readonly KinematicObjectDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectTransformModel _003CTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly KinematicObjectVelocitiesModel _003CVelocities_003Ek__BackingField;

		public KinematicObjectDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public CollidersIdData CollidersIdData
		{
			[CompilerGenerated]
			get
			{
				return _003CCollidersIdData_003Ek__BackingField;
			}
		}

		public KinematicObjectInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public KinematicObjectDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public KinematicObjectTransformModel Transform
		{
			[CompilerGenerated]
			get
			{
				return _003CTransform_003Ek__BackingField;
			}
		}

		public KinematicObjectVelocitiesModel Velocities
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocities_003Ek__BackingField;
			}
		}

		public KinematicObjectModel(KinematicObjectDescription description)
		{
		}
	}
}
