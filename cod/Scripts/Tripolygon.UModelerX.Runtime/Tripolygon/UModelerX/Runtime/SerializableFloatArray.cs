using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SerializableFloatArray
	{
		public float[] array;

		public int Length
		{
			get
			{
				return 0;
			}
		}

		public float this[int index]
		{
			get
			{
				return 0f;
			}
		}

		public float[] Array
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SerializableFloatArray()
		{
		}

		public SerializableFloatArray(float[] array)
		{
		}

		public int IndexOf(float target)
		{
			return 0;
		}

		public int SearchClosestGreater(float target)
		{
			return 0;
		}

		public int SearchClosestSmaller(float target)
		{
			return 0;
		}

		public void InsertNum(float num, int index)
		{
		}
	}
}
