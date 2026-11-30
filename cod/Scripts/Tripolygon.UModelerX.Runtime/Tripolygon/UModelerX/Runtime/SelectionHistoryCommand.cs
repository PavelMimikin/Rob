using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SelectionHistoryCommand : HistoryCommand
	{
		[SerializeField]
		public SelectionSnapshot BeforeState;

		public virtual void Undo(TexturePaintData data)
		{
		}
	}
}
