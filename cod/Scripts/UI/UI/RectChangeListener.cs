using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;

namespace UI
{
	public class RectChangeListener : UIBehaviour
	{
		public event Action RectChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected override void OnRectTransformDimensionsChange()
		{
		}
	}
}
