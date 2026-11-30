using System;
using System.Runtime.CompilerServices;
using Models.Models.Aoi.EntityAoi;
using Models.Models.PositionNoReplication;
using Models.Models.Request;
using Models.References.Replication;

namespace Models.Models.PlayerObserver
{
	public class PlayerObserverModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PositionNoReplicationModel _003CPosition_003Ek__BackingField;

		[TupleElementNames(new string[] { "X", "Y", "Z" })]
		[CompilerGenerated]
		private readonly RequestModel<ValueTuple<float, float, float>> _003CSetPositionRequest_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EntityAoiModel _003CAoiModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public PositionNoReplicationModel Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "X", "Y", "Z" })]
		public RequestModel<ValueTuple<float, float, float>> SetPositionRequest
		{
			[CompilerGenerated]
			get
			{
				return _003CSetPositionRequest_003Ek__BackingField;
			}
		}

		public EntityAoiModel AoiModel
		{
			[CompilerGenerated]
			get
			{
				return _003CAoiModel_003Ek__BackingField;
			}
		}

		public PlayerObserverModel(int id, IReplicationGridLayers replicationGridLayers)
		{
		}
	}
}
