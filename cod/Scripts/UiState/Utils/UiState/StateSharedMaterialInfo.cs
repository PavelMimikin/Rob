using System;
using UnityEngine;

namespace Utils.UiState
{
	[Serializable]
	public class StateSharedMaterialInfo : StateInfo<Renderer>
	{
		[SerializeField]
		private Material _material;

		public override void Apply(Renderer target)
		{
		}

		public override void Take(Renderer target)
		{
		}
	}
}
