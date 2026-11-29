using System;

namespace UnityEngine.Rendering.RenderGraphModule;

internal struct RenderGraphLogIndent(RenderGraphLogger logger, int indentation = 1) : IDisposable
{
	private int m_Indentation = 0;

	private RenderGraphLogger m_Logger = null;

	private bool m_Disposed = false;

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
