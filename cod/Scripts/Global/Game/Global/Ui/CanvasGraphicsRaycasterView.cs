using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.UI
{
	[RequireComponent(typeof(Canvas))]
	public class CanvasGraphicsRaycasterView : GraphicRaycaster
	{
		private Canvas _canvas;

		public override int sortOrderPriority
		{
			get
			{
				return 0;
			}
		}

		protected override void Awake()
		{
		}
	}
}
