using System;
using System.Numerics;
using References.Attributes;

namespace Models.References.PlotContainers;

[BinarySerializable]
public class PlotContainerSlotDescription
{
	public Func<PlotContainerContextDescription> ContainerFunc { get; }

	public PlotContainerContextDescription Container => null;

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotContainerSlotDescription(Func<PlotContainerContextDescription> containerFunc, Vector3 position, Quaternion orientation)
	{
	}

	public static PlotContainerSlotDescription New(PlotContainerContextDescription container, Vector3 position, Quaternion orientation)
	{
		return null;
	}
}
