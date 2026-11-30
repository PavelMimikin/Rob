using Content.Disposable;
using UnityEngine;

namespace Content
{
	public class ComponentContent<T> : IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Component
	{
		private readonly T _component;

		public ComponentContent(T component)
		{
		}

		public IDisposableContent<T> Generate()
		{
			return null;
		}

		public IDisposableContent<T> Generate(Transform parent)
		{
			return null;
		}

		public IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null)
		{
			return null;
		}

		private IDisposableContent<T> CreateDisposableContent(T content)
		{
			return null;
		}

		void IDisposeBehavior<T>.Dispose(IDisposableContent<T> content)
		{
		}
	}
}
