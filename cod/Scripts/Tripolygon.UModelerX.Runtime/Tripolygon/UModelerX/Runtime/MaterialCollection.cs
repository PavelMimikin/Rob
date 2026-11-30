using System.Collections.Generic;
using Tripolygon.UModelerX.Runtime.Collections;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class MaterialCollection : CustomCollection<Material>
	{
		private int highlightIndex;

		public int HighlightIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		internal MaterialCollection(IList<Material> materialList)
			: base((IList<Material>)null)
		{
		}

		internal void Refresh()
		{
		}
	}
}
