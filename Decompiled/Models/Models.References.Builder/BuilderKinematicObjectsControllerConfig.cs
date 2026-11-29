using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public class BuilderKinematicObjectsControllerConfig
{
	public int MainBuildingKinematicObjectsControllerCount { get; }

	public int OutbuildingKinematicObjectsControllerCount { get; }

	public int CompoundWallKinematicObjectsControllerCount { get; }

	public int KinematicObjectsControllerCount => 0;

	public BuilderKinematicObjectsControllerConfig(int mainBuildingKinematicObjectsControllerCount, int outbuildingKinematicObjectsControllerCount, int compoundWallKinematicObjectsControllerCount)
	{
	}
}
