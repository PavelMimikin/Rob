using Models.References;
using UnityEngine;

namespace Game.Battle.Markers;

public readonly struct PingMarkerInfo
{
	public PingMarkTypeDescription Description { get; } = null;

	public Transform Position { get; } = null;

	public PingMarkerInfo(PingMarkTypeDescription description, Transform position)
	{
	}
}
