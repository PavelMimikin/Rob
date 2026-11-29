using System.Collections.Generic;
using Models.References.HideObject;

namespace Game.Battle.HideObject;

public class HideAndSeekNotificationModel
{
	private readonly Queue<LocationHideObjectDescription> _startedLocationDescriptions;

	private readonly Queue<LocationHideObjectDescription> _stoppedLocationDescriptions;

	public bool IsEmptyStartedHide => false;

	public bool IsEmptyStoppedHide => false;

	public void EnqueueStartedHidingObject(LocationHideObjectDescription locationHideObjectDescription)
	{
	}

	public void EnqueueStoppedHidingObject(LocationHideObjectDescription locationHideObjectDescription)
	{
	}

	public LocationHideObjectDescription DequeueStartedHidingObject()
	{
		return null;
	}

	public LocationHideObjectDescription DequeueStoppedHidingObject()
	{
		return null;
	}
}
