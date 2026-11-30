using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Dictionary;
using Models.Data;
using Models.References.BreakableCollider;

namespace Models.Models.BreakableColliderHits
{
	public class BreakableColliderHitsModel<T>
	{
		private readonly DictionaryData<int, BreakableColliderHitData> _data;

		private readonly Dictionary<T, int> _breakableColliderToIndex;

		[TupleElementNames(new string[] { "Width", "Height", "Length" })]
		private readonly Func<T, ValueTuple<float, float, float>> _getQuantizeBoundsFunc;

		private const float _extraQuantizeSpaceForBounds = 1f;

		public BreakableColliderHitsModel(DictionaryData<int, BreakableColliderHitData> data, Dictionary<T, int> breakableColliderToIndex, [TupleElementNames(new string[] { "Width", "Height", "Length" })] Func<T, ValueTuple<float, float, float>> getQuantizeBoundsFunc)
		{
		}

		public bool Contains(T description)
		{
			return false;
		}

		public bool TryGet(T description, out Vector3 localPosition, out Vector3 localDirection, out BreakableColliderHitTypeDescription type)
		{
			localPosition = default(Vector3);
			localDirection = default(Vector3);
			type = null;
			return false;
		}

		public void AddHit(T description, [In][IsReadOnly] ref Vector3 localPosition, [In][IsReadOnly] ref Vector3 localDirection, BreakableColliderHitTypeDescription type)
		{
		}

		public void Clear()
		{
		}
	}
}
