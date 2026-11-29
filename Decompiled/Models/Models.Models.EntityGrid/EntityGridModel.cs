using Models.References.Replication;

namespace Models.Models.EntityGrid;

public class EntityGridModel
{
	private int _x;

	private int _y;

	public ReplicationGridLayer ReplicationGridLayer { get; }

	public bool IsInGrid { get; set; }

	public int X => 0;

	public int Y => 0;

	public EntityGridModel(ReplicationGridLayer description)
	{
	}

	public bool IsEquals(int x, int y)
	{
		return false;
	}

	public void Set(int x, int y)
	{
	}
}
