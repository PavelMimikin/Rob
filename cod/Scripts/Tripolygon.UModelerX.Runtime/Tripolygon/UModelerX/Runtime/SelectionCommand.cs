using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SelectionCommand : SelectionHistoryCommand
	{
		[SerializeField]
		private SelectionSnapshot afterState;

		public SelectionCommand(int layerId, string channel, SelectionSnapshot beforeState, SelectionSnapshot afterState)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}
	}
}
