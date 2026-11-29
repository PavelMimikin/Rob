using System;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.LowLevel;

namespace IK;

public class IKUpdateLoop
{
	[CompilerGenerated]
	private static Action m_Update;

	private static readonly ProfilerMarker _profilerMarker;

	public static event Action Update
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

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void DiscardCallbacks()
	{
	}

	[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
	private static void Install()
	{
	}

	private static void Run()
	{
	}

	private static void RemoveSystem(ref PlayerLoopSystem system)
	{
	}

	private static bool InsertBefore<TTarget>(ref PlayerLoopSystem system, PlayerLoopSystem newSystem)
	{
		return false;
	}
}
