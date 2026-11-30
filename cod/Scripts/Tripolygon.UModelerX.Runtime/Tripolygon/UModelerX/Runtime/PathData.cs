using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct PathData
	{
		[SerializeField]
		public string[] pathNames;

		public string TransformName
		{
			get
			{
				return null;
			}
		}

		public PathData Clone()
		{
			return default(PathData);
		}

		public PathData Reset()
		{
			return default(PathData);
		}

		public void GoParent()
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public bool IsChild()
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public static bool operator ==(PathData lhs, PathData rhs)
		{
			return false;
		}

		public static bool operator !=(PathData lhs, PathData rhs)
		{
			return false;
		}

		public static List<Transform> GetFullParentObject(Transform transform)
		{
			return null;
		}

		public static PathData GetRelativePath(Transform fromTransform, Transform toTransform)
		{
			return default(PathData);
		}

		public static int GetSharedParentPath(Transform transformA, Transform transformB, bool SameDepth)
		{
			return 0;
		}

		public static Transform FindRelativeTransform(Transform fromTransform, PathData toPathData)
		{
			return null;
		}

		public static Transform FindRelativeTransform(Transform fromTransform, PathData toPathData, out Transform lastSearchedTransform, out int searchFailedIndexOf)
		{
			lastSearchedTransform = null;
			searchFailedIndexOf = default(int);
			return null;
		}
	}
}
