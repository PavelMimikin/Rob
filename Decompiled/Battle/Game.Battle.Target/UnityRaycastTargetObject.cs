using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target;

public class UnityRaycastTargetObject : ITargetObject
{
	public TargetName TargetName { get; set; }

	public Collider[] Colliders { get; }

	public UnityRaycastTargetOptions Options { get; }

	public TargetHintObject TargetHintObject { get; }

	public UnityRaycastTargetObject(Collider collider, TargetName targetName, UnityRaycastTargetOptions options)
	{
	}

	public UnityRaycastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options)
	{
	}

	public UnityRaycastTargetObject(Collider[] colliders, TargetName targetName, UnityRaycastTargetOptions options, TargetHintObject targetHintObject)
	{
	}
}
