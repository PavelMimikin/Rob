using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.MinimapRenderer
{
	public class MinimapRenderersModel
	{
		[CompilerGenerated]
		private readonly HashSet<Renderer> _003CRenderers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<Renderer> _003CRenderersOnBorder_003Ek__BackingField;

		public HashSet<Renderer> Renderers
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderers_003Ek__BackingField;
			}
		}

		public HashSet<Renderer> RenderersOnBorder
		{
			[CompilerGenerated]
			get
			{
				return _003CRenderersOnBorder_003Ek__BackingField;
			}
		}

		public void Add(Renderer renderer)
		{
		}

		public void AddRange(List<Renderer> renderers)
		{
		}

		public void AddOnBoard(Renderer renderer)
		{
		}

		public void AddOnBoardRange(List<Renderer> renders)
		{
		}

		public void Clear()
		{
		}
	}
}
