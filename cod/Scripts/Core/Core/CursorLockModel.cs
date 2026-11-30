using System.Collections.Generic;
using UnityEngine;

namespace Core
{
	public class CursorLockModel
	{
		private readonly SortedList<CursorLockKey, CursorLockMode> _locks;

		public CursorLockMode Value
		{
			get
			{
				return (CursorLockMode)0;
			}
		}

		public void Add(CursorLockKey key, CursorLockMode mode)
		{
		}

		public void Remove(CursorLockKey key)
		{
		}
	}
}
