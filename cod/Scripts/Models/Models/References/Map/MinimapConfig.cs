using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Map
{
	[BinarySerializable]
	public class MinimapConfig
	{
		[CompilerGenerated]
		private readonly int _003CAngleSectorsCount_003Ek__BackingField;

		public int AngleSectorsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CAngleSectorsCount_003Ek__BackingField;
			}
		}

		public MinimapConfig(int angleSectorsCount)
		{
		}
	}
}
