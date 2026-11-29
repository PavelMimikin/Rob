using System;
using System.Collections.Generic;
using Models.Models.InteractEntity;
using Models.Models.PositionModel;

namespace Models.Models.SubscribeEntity;

public class SubscribeEntityModel
{
	public int Id { get; }

	public Func<int, bool> PlayerFilter { get; }

	public Func<int, bool> ShouldCheckDistance { get; }

	public IPositionModel PositionModel { get; }

	public float StartSubscribeSqrDistance { get; }

	public float StopSubscribeSqrDistance { get; }

	public bool NeedRaycastOnStartSubscribe { get; }

	public HashSet<int> Subscribers { get; }

	public SubscribeEntityModel(int id, Func<int, bool> playerFilter, IPositionModel positionModel, IInteractEntityModel interactEntityModel, float startDistance, float offset, bool needRaycastOnStartSubscribe = true, Func<int, bool> shouldCheckDistance = null)
	{
	}
}
