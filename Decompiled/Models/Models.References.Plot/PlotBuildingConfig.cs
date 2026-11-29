using System;
using Models.References.Builder;
using Models.References.FirstAidCabinet;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotBuildingConfig
{
	public int MaxDefensePoints { get; }

	public FirstAidCabinetDescription BuiltInFirstAidCabinet => null;

	public MainBuildingDescription StartMainBuilding => null;

	public CompoundWallDescription StartCompoundWall => null;

	public ExpiringResourceDescription ChangeBuildingExpiringResource { get; }

	public ExpiringResourceDescription ChangeFurnitureExpiringResource { get; }

	public Func<FirstAidCabinetDescription> BuiltInFirstAidCabinetFunc { get; }

	public Func<MainBuildingDescription> StartMainBuildingFunc { get; }

	public Func<CompoundWallDescription> StartCompoundWallFunc { get; }

	public PlotBuildingConfig(int maxDefensePoints, Func<FirstAidCabinetDescription> builtInFirstAidCabinetFunc, Func<MainBuildingDescription> startMainBuildingFunc, Func<CompoundWallDescription> startCompoundWallFunc, ExpiringResourceDescription changeBuildingExpiringResource, ExpiringResourceDescription changeFurnitureExpiringResource)
	{
	}
}
