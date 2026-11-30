using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator
{
	[Serializable]
	public class ExtendedEdge : Edge
	{
		private Vector2 uv0_;

		private Vector2 uv1_;

		public override Vector2 uv0
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public override Vector2 uv1
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public ExtendedEdge()
		{
		}

		public ExtendedEdge(Vector3 _p0, Vector3 _p1, Vector2 _uv0, Vector2 _uv1)
		{
		}

		public override bool ContainsUVs()
		{
			return false;
		}

		public override Edge Clone()
		{
			return null;
		}

		public override Edge Invert()
		{
			return null;
		}
	}
}
