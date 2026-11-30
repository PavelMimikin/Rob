using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class BuilderKinematicObjectsControllerConfig
	{
		[CompilerGenerated]
		private readonly int _003CMainBuildingKinematicObjectsControllerCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003COutbuildingKinematicObjectsControllerCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCompoundWallKinematicObjectsControllerCount_003Ek__BackingField;

		public int MainBuildingKinematicObjectsControllerCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingKinematicObjectsControllerCount_003Ek__BackingField;
			}
		}

		public int OutbuildingKinematicObjectsControllerCount
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingKinematicObjectsControllerCount_003Ek__BackingField;
			}
		}

		public int CompoundWallKinematicObjectsControllerCount
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallKinematicObjectsControllerCount_003Ek__BackingField;
			}
		}

		public int KinematicObjectsControllerCount
		{
			get
			{
				return 0;
			}
		}

		public BuilderKinematicObjectsControllerConfig(int mainBuildingKinematicObjectsControllerCount, int outbuildingKinematicObjectsControllerCount, int compoundWallKinematicObjectsControllerCount)
		{
		}
	}
}
