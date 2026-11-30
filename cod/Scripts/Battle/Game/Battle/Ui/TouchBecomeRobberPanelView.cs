using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class TouchBecomeRobberPanelView : BecomeRobberPanelView
	{
		[field: SerializeField]
		public HoldPointerButtonView PointerButtonView { get; private set; }
	}
}
