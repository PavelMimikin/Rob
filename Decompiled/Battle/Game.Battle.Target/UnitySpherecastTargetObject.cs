using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target;

public class UnitySpherecastTargetObject : ITargetObject
{
	public TargetName TargetName { get; set; }

	public TargetHintObject TargetHintObject { get; }

	public Collider[] Colliders { get; }

	public UnityRaycastTargetOptions Options { get; }

	public UnitySpherecastTargetObject(Collider collider, TargetName targetName, UnityRaycastTargetOptions options)
	{
	}

	public UnitySpherecastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options)
	{
	}

	public UnitySpherecastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options, TargetHintObject targetHintObject)
	{
	}
}
