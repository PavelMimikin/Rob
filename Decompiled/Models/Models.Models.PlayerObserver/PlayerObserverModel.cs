using Models.Models.Aoi.EntityAoi;
using Models.Models.PositionNoReplication;
using Models.Models.Request;
using Models.References.Replication;

namespace Models.Models.PlayerObserver;

public class PlayerObserverModel
{
	public int Id { get; }

	public PositionNoReplicationModel Position { get; }

	public RequestModel<(float X, float Y, float Z)> SetPositionRequest { get; }

	public EntityAoiModel AoiModel { get; }

	public PlayerObserverModel(int id, IReplicationGridLayers replicationGridLayers)
	{
	}
}
