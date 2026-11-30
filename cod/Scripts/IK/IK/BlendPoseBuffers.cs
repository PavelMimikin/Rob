using System;
using System.Collections.Generic;

namespace IK
{
	internal static class BlendPoseBuffers<T> where T : struct
	{
		private static readonly Dictionary<BlendArgs, Dictionary<int, ValueTuple<T, int>>> _buffer;

		static BlendPoseBuffers()
		{
		}

		public static void SetData(BlendArgs blendArgs, int instanceOfData, T data, int argsHash)
		{
		}

		public static T GetData(BlendArgs blendArgs, int instanceOfData)
		{
			return default(T);
		}

		internal static int GetHash(BlendArgs blendArgs, int instanceOfData)
		{
			return 0;
		}

		private static void Clear(BlendArgs blendArgs)
		{
		}
	}
	internal static class BlendPoseBuffers
	{
		internal static Action<BlendArgs> ClearPerBuffer;

		public static void Clear(BlendArgs blendArgs)
		{
		}
	}
}
