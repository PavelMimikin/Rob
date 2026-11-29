using System.Collections.Generic;
using UnityEngine;

namespace Utils.MinimapRenderer;

public class MinimapRenderersModel
{
	public HashSet<Renderer> Renderers { get; }

	public HashSet<Renderer> RenderersOnBorder { get; }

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
