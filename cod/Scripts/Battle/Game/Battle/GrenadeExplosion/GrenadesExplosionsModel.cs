using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.GrenadeExplosion
{
	public class GrenadesExplosionsModel
	{
		[TupleElementNames(new string[] { "position", "startTs" })]
		[CompilerGenerated]
		private readonly Queue<ValueTuple<Vector3, long>> _003CExplosions_003Ek__BackingField;

		public Vector3? LastFlashExplosionPosition;

		[TupleElementNames(new string[] { "position", "startTs" })]
		public Queue<ValueTuple<Vector3, long>> Explosions
		{
			[CompilerGenerated]
			get
			{
				return _003CExplosions_003Ek__BackingField;
			}
		}
	}
}
