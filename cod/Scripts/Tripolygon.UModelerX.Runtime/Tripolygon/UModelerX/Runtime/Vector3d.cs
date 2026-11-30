using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct Vector3d : IEquatable<Vector3d>
	{
		public double x;

		public double y;

		public double z;

		public static readonly Vector3d zero;

		public static readonly Vector3d one;

		public static readonly Vector3d up;

		public static readonly Vector3d down;

		public static readonly Vector3d left;

		public static readonly Vector3d right;

		public static readonly Vector3d forward;

		public static readonly Vector3d back;

		public double magnitude
		{
			get
			{
				return 0.0;
			}
		}

		public double sqrMagnitude
		{
			get
			{
				return 0.0;
			}
		}

		public double absSize
		{
			get
			{
				return 0.0;
			}
		}

		public Vector3d normalized
		{
			get
			{
				return default(Vector3d);
			}
		}

		public Vector3d(Vector3 vector)
		{
			x = 0.0;
			y = 0.0;
			z = 0.0;
		}

		public Vector3d(double x, double y, double z)
		{
			this.x = 0.0;
			this.y = 0.0;
			this.z = 0.0;
		}

		public static implicit operator Vector3(Vector3d a)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static implicit operator Vector2d(Vector3d a)
		{
			return default(Vector2d);
		}

		public static Vector3d operator -(Vector3d a, Vector3d b)
		{
			return default(Vector3d);
		}

		public static Vector3d operator +(Vector3d a, Vector3d b)
		{
			return default(Vector3d);
		}

		public static double operator *(Vector3d a, Vector3d b)
		{
			return 0.0;
		}

		public static bool operator ==(Vector3d a, Vector3d b)
		{
			return false;
		}

		public static bool operator !=(Vector3d a, Vector3d b)
		{
			return false;
		}

		public static Vector3d operator *(Vector3d a, double b)
		{
			return default(Vector3d);
		}

		public static Vector3d operator *(double b, Vector3d a)
		{
			return default(Vector3d);
		}

		public static Vector3d operator /(Vector3d a, double b)
		{
			return default(Vector3d);
		}

		public static double Dot(Vector3d a, Vector3d b)
		{
			return 0.0;
		}

		public static Vector3d Cross(Vector3d a, Vector3d b)
		{
			return default(Vector3d);
		}

		public static Vector3d Project(Vector3d vector, Vector3d onNormal)
		{
			return default(Vector3d);
		}

		internal static Vector3d Lerp(Vector3d a, Vector3d b, double t)
		{
			return default(Vector3d);
		}

		bool IEquatable<Vector3d>.Equals(Vector3d other)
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

		internal static double Distance(Vector3d v, Vector3d p)
		{
			return 0.0;
		}
	}
}
