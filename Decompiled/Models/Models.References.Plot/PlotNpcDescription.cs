using System.Numerics;
using Models.References.Location.LocationTraders;
using Models.References.Trader;

namespace Models.References.Plot;

public class PlotNpcDescription
{
	public NPCDescription NpcDescription { get; }

	public TraderInventoryDescription TraderInventory { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public PlotNpcDescription(NPCDescription npcDescription, TraderInventoryDescription traderInventory, Vector3 position, Quaternion orientation)
	{
	}
}
