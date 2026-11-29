using System;
using System.Numerics;
using Models.References.Builder;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotDefenseBlockDescription
{
	public Func<PlotBuildingDefenseSettingsDescription> DefenseSettingsFunc { get; }

	public PlotBuildingDefenseSettingsDescription DefenseSettings => null;

	public Vector3 InteractPoint { get; }

	public InteractDescription? InteractDescription { get; }

	public PlotDefenseBlockDescription(Func<PlotBuildingDefenseSettingsDescription> defenseSettingsFunc, Vector3 interactPoint, InteractDescription? interactDescription)
	{
	}
}
