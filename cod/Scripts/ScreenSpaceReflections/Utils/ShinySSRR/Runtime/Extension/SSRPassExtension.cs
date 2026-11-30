namespace Utils.ShinySSRR.Runtime.Extension
{
	public class SSRPassExtension
	{
		public enum Pass
		{
			CopyExact = 0,
			SSRSurf = 1,
			Resolve = 2,
			BlurHoriz = 3,
			BlurVert = 4,
			Debug = 5,
			Combine = 6,
			CombineWithCompare = 7,
			Copy = 8,
			TemporalAccum = 9,
			DebugDepth = 10,
			DebugNormals = 11,
			CopyDepth = 12
		}
	}
}
