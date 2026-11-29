using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModelerX.Runtime;

public static class UModelerXCurveMeshEvents
{
	private static readonly HashSet<UModelerXCurveMesh> objs;

	public static UModelerXCurveMesh ActiveCurrent;

	[CompilerGenerated]
	private static EventHandler m_ElementSelectionChanged;

	[CompilerGenerated]
	private static EventHandler m_PrefabStatusChanged;

	public static bool IsInitialized { get; private set; }

	public static UModelerXCurveMesh[] All => null;

	public static event EventHandler ElementSelectionChanged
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

	public static event EventHandler PrefabStatusChanged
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

	public static bool Contains(UModelerXCurveMesh item)
	{
		return false;
	}

	internal static void ElementSelectionChange(UModelerXCurveMesh curveMeshMesh)
	{
	}

	internal static void PrefabStatusChange(UModelerXCurveMesh curveMesh)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Register(UModelerXCurveMesh item)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Unregister(UModelerXCurveMesh item)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void InvokeEnabledEvent(UModelerXCurveMesh item)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void InvokeDisabledEvent(UModelerXCurveMesh item)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Initialize(Func<bool> a, IServiceProvider serviceProvider, bool isReloading)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Release(bool isReloading)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static void Refresh()
	{
	}
}
