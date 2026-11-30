using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class EnumStateElement<T> where T : Enum
	{
		[SerializeField]
		private StateElementBase _state;

		public T State
		{
			get
			{
				return default(T);
			}
			set
			{
			}
		}
	}
}
