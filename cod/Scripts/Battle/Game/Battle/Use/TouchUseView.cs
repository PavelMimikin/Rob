using System.Collections.Generic;
using UI;
using UnityEngine;

namespace Game.Battle.Use
{
	public class TouchUseView : UseView
	{
		[field: Header("Touch")]
		[field: SerializeField]
		public List<PointerButtonView> PointerButtonViews { get; private set; }

		protected override void OnHintsCountChanged()
		{
		}
	}
}
