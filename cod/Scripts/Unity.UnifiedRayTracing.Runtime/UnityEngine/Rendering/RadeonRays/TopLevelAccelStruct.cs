using System;

namespace UnityEngine.Rendering.RadeonRays
{
	internal struct TopLevelAccelStruct : IDisposable
	{
		public const Target topLevelBvhTarget = (Target)16;

		public const Target instanceInfoTarget = (Target)16;

		public GraphicsBuffer topLevelBvh;

		public GraphicsBuffer bottomLevelBvhs;

		public GraphicsBuffer instanceInfos;

		public uint instanceCount;

		public void Dispose()
		{
		}
	}
}
