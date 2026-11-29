using System.Collections.Generic;
using UnityEngine;

namespace IK;

public interface ITransformSource
{
	List<(int, Transform)> AnimatedTransformsOrder { get; }

	Transform Target { get; }

	bool TryGetTransformByHash(int hash, out Transform transform);
}
