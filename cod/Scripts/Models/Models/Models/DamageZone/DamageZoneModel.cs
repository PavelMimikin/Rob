using System.Runtime.CompilerServices;
using Models.Models.DamageZoneDestroy;
using Models.Models.DamageZoneInitialize;
using Models.Models.DescriptionModel;
using Models.References.DamageZone;
using Models.Utils.Data.Colliders;

namespace Models.Models.DamageZone
{
	public class DamageZoneModel
	{
		private readonly DescriptionModel<DamageZoneDescription> _descriptionModel;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageZoneInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DamageZoneDestroyModel _003CDestroy_003Ek__BackingField;

		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		public DamageZoneDescription Description
		{
			get
			{
				return null;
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

		public DamageZoneInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public DamageZoneDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}
	}
}
