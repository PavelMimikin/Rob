using System;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace UI
{
	[Serializable]
	public class StateGraphicInfoColorStyle : StateInfo<Graphic>
	{
		[SerializeField]
		private ColorStyleViewDescription _color;

		[SerializeField]
		private bool _enabled;

		public override void Apply(Graphic target)
		{
		}

		public override void Take(Graphic target)
		{
		}
	}
}
