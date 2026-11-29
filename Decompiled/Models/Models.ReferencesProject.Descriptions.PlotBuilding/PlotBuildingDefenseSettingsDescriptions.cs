using System;
using Framework.Replication.Enum;
using Models.References.Builder;
using Models.References.DefenseBlock;

namespace Models.ReferencesProject.Descriptions.PlotBuilding;

public static class PlotBuildingDefenseSettingsDescriptions
{
	private static readonly Enum<PlotBuildingDefenseSettingsDescription> _enum;

	public static ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> Enum => null;

	public static PlotBuildingDefenseSettingsDescription Default { get; }

	public static PlotBuildingDefenseSettingsDescription Home0 { get; }

	public static PlotBuildingDefenseSettingsDescription Home1 { get; }

	public static PlotBuildingDefenseSettingsDescription Home2 { get; }

	public static PlotBuildingDefenseSettingsDescription CarGarage0 { get; }

	public static PlotBuildingDefenseSettingsDescription CarGarage1 { get; }

	public static PlotBuildingDefenseSettingsDescription Storage1 { get; }

	public static PlotBuildingDefenseSettingsDescription Workshop1 { get; }

	public static PlotBuildingDefenseSettingsDescription CompoundWall1 { get; }

	public static PlotBuildingDefenseSettingsDescription CompoundWall2 { get; }

	public static PlotBuildingDefenseSettingsDescription CompoundWall3 { get; }

	public static PlotBuildingDefenseSettingsDescription CryptoFarm1 { get; }

	public static PlotBuildingDefenseSettingsDescription NarcoFarm1 { get; }

	public static PlotBuildingDefenseSettingsDescription MethLab1 { get; }

	private static PlotBuildingDefenseSettingsDescription New(string id, bool canBeRaided, Func<DefenseBlockDescription> defenseBlockFunc)
	{
		return null;
	}
}
