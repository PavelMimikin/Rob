using System.Runtime.CompilerServices;
using Models.Models.DescriptionModel;
using Models.Models.WaterZoneDestroy;
using Models.Models.WaterZoneInitialize;
using Models.References.Water;
using Models.Utils.Data.Colliders;

namespace Models.Models.WaterZone
{
	public class WaterZoneModel
	{
		private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WaterZoneInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WaterZoneDestroyModel _003CDestroy_003Ek__BackingField;

		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		public int Id
		{
			get
			{
				return 0;
			}
		}

		public WaterZoneDescription Description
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

		public WaterZoneInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public WaterZoneDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}
	}
}
