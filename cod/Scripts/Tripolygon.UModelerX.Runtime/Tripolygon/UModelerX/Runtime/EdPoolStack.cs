using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EdPoolStack
	{
		[SerializeField]
		private int[] array;

		[SerializeField]
		private int size;

		private const int defaultCapacity = 4;

		private static readonly int[] emptyArray;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public EdPoolStack()
		{
		}

		public EdPoolStack(int capacity)
		{
		}

		public void Clone(EdPoolStack destStack)
		{
		}

		public void Copy(EdPoolStack destStack)
		{
		}

		public void Clear()
		{
		}

		public int IndexOf(int id)
		{
			return 0;
		}

		public int Peek()
		{
			return 0;
		}

		public int Pop()
		{
			return 0;
		}

		public void Push(int item)
		{
		}

		public void Set(int index, int value)
		{
		}

		public int Get(int index)
		{
			return 0;
		}

		public int GetLastestItem()
		{
			return 0;
		}

		public string DebugString()
		{
			return null;
		}
	}
}
