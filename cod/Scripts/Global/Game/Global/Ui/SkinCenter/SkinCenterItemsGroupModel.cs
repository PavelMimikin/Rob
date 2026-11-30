using System.Collections.Generic;
using Game.Global.SkinCenter.Context;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterItemsGroupModel
	{
		public LocalizedString Title { get; set; }

		public Vector2 CellSize { get; set; }

		public List<ISkinCenterItemContext> Contexts { get; set; }
	}
}
