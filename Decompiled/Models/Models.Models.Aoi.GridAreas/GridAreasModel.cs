using Models.References.Replication;

namespace Models.Models.Aoi.GridAreas;

public class GridAreasModel
{
	public ReplicationGridLayer ReplicationGridLayer { get; }

	public GridCellsArea Enter { get; }

	public GridCellsArea Leave { get; }

	public bool IsChanged { get; set; }

	public GridAreasModel(ReplicationGridLayer replicationGridLayer)
	{
	}
}
