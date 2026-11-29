using System;
using System.Collections.Generic;
using System.Numerics;
using Framework.Replication.Data.Dictionary;
using Models.Data;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderHits;

public class BreakableColliderHitsModel<T>
{
	private readonly DictionaryData<int, BreakableColliderHitData> _data;

	private readonly Dictionary<T, int> _breakableColliderToIndex;

	private readonly Func<T, (float Width, float Height, float Length)> _getQuantizeBoundsFunc;

	private const float _extraQuantizeSpaceForBounds = 1f;

	public BreakableColliderHitsModel(DictionaryData<int, BreakableColliderHitData> data, Dictionary<T, int> breakableColliderToIndex, Func<T, (float Width, float Height, float Length)> getQuantizeBoundsFunc)
	{
	}

	public bool Contains(T description)
	{
		return false;
	}

	public bool TryGet(T description, out Vector3 localPosition, out Vector3 localDirection, out BreakableColliderHitTypeDescription type)
	{
		localPosition = default;
		localDirection = default;
		type = null;
		return false;
	}

	public void AddHit(T description, in Vector3 localPosition, in Vector3 localDirection, BreakableColliderHitTypeDescription type)
	{
	}

	public void Clear()
	{
	}
}
