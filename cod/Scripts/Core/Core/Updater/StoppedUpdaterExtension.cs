using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Core.Updater
{
	public static class StoppedUpdaterExtension
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Update(this List<IStoppedUpdater> updaters)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Stop(this List<IStoppedUpdater> updaters)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Update(this IStoppedUpdater[] updaters)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Stop(this IStoppedUpdater[] updaters)
		{
		}
	}
}
