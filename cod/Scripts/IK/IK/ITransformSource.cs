using System;
using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	public interface ITransformSource
	{
		List<ValueTuple<int, Transform>> AnimatedTransformsOrder { get; }

		Transform Target { get; }

		bool TryGetTransformByHash(int hash, out Transform transform);
	}
}
