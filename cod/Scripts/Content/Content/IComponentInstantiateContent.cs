using Content.Disposable;
using UnityEngine;

namespace Content
{
	public interface IComponentInstantiateContent<T> : IInstantiateContent<T>
	{
		IDisposableContent<T> Generate(Transform parent);

		IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null);
	}
}
