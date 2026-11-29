using System.Numerics;
using Models.References.Colliders;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.PlotUnlockBuilder;

public static class PlotUnlockBuilderDescriptions
{
	public static readonly CollidersDescription Colliders;

	public static InteractDescription InteractDescription { get; }

	public static Vector3 InteractPosition { get; }
}
