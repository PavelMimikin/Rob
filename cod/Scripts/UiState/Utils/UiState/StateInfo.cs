using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateInfo
	{
		[SerializeField]
		private string _name;

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
	public abstract class StateInfo<T> : StateInfo
	{
		public abstract void Apply(T target);

		public abstract void Take(T target);
	}
}
