using System.Threading.Tasks;
using Content.Disposable;
using UnityEngine;

namespace Content.ContentWrappers;

public class CachedBuiltInContent<T> : ILoadedContent, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T> where T : Component
{
	private IDisposableContent<T> _disposableContent;

	private readonly GameObject _prefab;

	private GameObject _instance;

	private Transform _instanceTransform;

	private bool _initVisible;

	public float PercentComplete => 0f;

	public string Id => null;

	public bool IsLoaded => false;

	public CachedBuiltInContent(GameObject prefab)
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

	private IDisposableContent<T> CreateDisposableContent(GameObject content)
	{
		return null;
	}

	public void Dispose(IDisposableContent<T> content)
	{
	}

	public Task Load()
	{
		return null;
	}

	public Task Unload()
	{
		return null;
	}
}
