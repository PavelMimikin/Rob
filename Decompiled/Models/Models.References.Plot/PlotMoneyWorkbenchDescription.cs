using System;
using System.Numerics;
using Models.References.Interact;
using Models.References.MoneyWorkbench;
using References.Attributes;

namespace Models.References.Plot;

[BinarySerializable]
public class PlotMoneyWorkbenchDescription
{
	public Func<MoneyWorkbenchDescription> DescriptionFunc { get; }

	public MoneyWorkbenchDescription Description => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public PlotMoneyWorkbenchDescription(Func<MoneyWorkbenchDescription> descriptionFunc, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
	{
	}

	public static PlotMoneyWorkbenchDescription New(MoneyWorkbenchDescription description, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
	{
		return null;
	}
}
