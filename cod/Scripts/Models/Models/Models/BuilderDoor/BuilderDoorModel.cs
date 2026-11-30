using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.BuilderDoorDestroy;
using Models.Models.BuilderDoorInitialize;
using Models.Models.DescriptionModel;
using Models.Models.Door;
using Models.References.Door;

namespace Models.Models.BuilderDoor
{
	public class BuilderDoorModel
	{
		[CompilerGenerated]
		private readonly BuilderDoorInitializeModel _003CInitialize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuilderDoorDestroyModel _003CDestroy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DescriptionModel<LocationBuilderDoorDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DoorModel _003CDoorModel_003Ek__BackingField;

		public BuilderDoorInitializeModel Initialize
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialize_003Ek__BackingField;
			}
		}

		public BuilderDoorDestroyModel Destroy
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroy_003Ek__BackingField;
			}
		}

		public DescriptionModel<LocationBuilderDoorDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public DoorModel DoorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorModel_003Ek__BackingField;
			}
		}

		public BuilderDoorModel(BuilderDoorData data)
		{
		}
	}
}
