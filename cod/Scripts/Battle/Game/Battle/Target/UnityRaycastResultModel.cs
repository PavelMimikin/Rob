using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target
{
	public class UnityRaycastResultModel
	{
		public readonly RaycastHit[] RaycastHitResults;

		public readonly TargetHitResult[] TargetHitResults;

		public readonly ITargetObject[] FoundTargetObject;

		public readonly ITargetProvider[] FoundTargetProvider;

		public readonly UnityRaycastTargetOptions[] Options;

		public int Size;
	}
}
