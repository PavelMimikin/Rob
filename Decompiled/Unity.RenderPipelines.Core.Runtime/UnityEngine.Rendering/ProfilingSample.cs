using System;
using Unity.Profiling;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering;

[Obsolete("Please use ProfilingScope. #from(2021.1)")]
[IgnoredByDeepProfiler]
public struct ProfilingSample : IDisposable
{
	private readonly CommandBuffer m_Cmd = null;

	private readonly string m_Name = null;

	private bool m_Disposed = false;

	private CustomSampler m_Sampler = null;

	public ProfilingSample(CommandBuffer cmd, string name, CustomSampler sampler = null)
	{
	}

	public ProfilingSample(CommandBuffer cmd, string format, object arg)
	{
	}

	public ProfilingSample(CommandBuffer cmd, string format, params object[] args)
	{
	}

	public void Dispose()
	{
	}

	private void Dispose(bool disposing)
	{
	}
}
