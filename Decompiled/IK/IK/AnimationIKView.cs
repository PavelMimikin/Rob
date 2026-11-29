using System.Collections.Generic;
using UnityEngine;

namespace IK;

public class AnimationIKView : ManualBehaviour, ITransformSource
{
	[SerializeField]
	private DistancesIKView _distances;

	[SerializeField]
	public Transform _target;

	[SerializeField]
	public Transform[] _bones;

	private readonly AnimationPlayQueue _playQueue;

	private readonly Dictionary<int, Transform> _transformByHash;

	private readonly Dictionary<Transform, int> _hashByTransform;

	private readonly List<(int, Transform)> _applyingOrder;

	private bool _hasDistances;

	[field: SerializeField]
	public string Name { get; private set; }

	List<(int, Transform)> ITransformSource.AnimatedTransformsOrder => null;

	Transform ITransformSource.Target => null;

	private void Awake()
	{
	}

	public void Validate()
	{
	}

	public void SetDistances(DistancesIKView distancesIKView)
	{
	}

	public void Play(AnimationIKClip clip)
	{
	}

	public void PlayWithTimeOffset(AnimationIKClip clip, float timeOffset)
	{
	}

	public void Stop()
	{
	}

	public override void ManualUpdate()
	{
	}

	public void ManualUpdate(float deltaTime)
	{
	}

	private void Evaluate()
	{
	}

	bool ITransformSource.TryGetTransformByHash(int hash, out Transform transform)
	{
		transform = null;
		return false;
	}
}
