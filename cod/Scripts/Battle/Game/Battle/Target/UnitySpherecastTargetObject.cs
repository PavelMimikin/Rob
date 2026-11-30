using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine;

namespace Game.Battle.Target
{
	public class UnitySpherecastTargetObject : ITargetObject
	{
		[CompilerGenerated]
		private readonly TargetHintObject _003CTargetHintObject_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Collider[] _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UnityRaycastTargetOptions _003COptions_003Ek__BackingField;

		public TargetName TargetName { get; set; }

		public TargetHintObject TargetHintObject
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetHintObject_003Ek__BackingField;
			}
		}

		public Collider[] Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public UnityRaycastTargetOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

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
}
