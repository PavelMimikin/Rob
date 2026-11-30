using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	[RequireComponent(typeof(ReflectionProbe))]
	public class ReflectionProbeAdditionalData : MonoBehaviour
	{
		private ReflectionProbe _reflectionProbe;

		[field: SerializeField]
		public bool RebakeOnSceneExport { get; set; }

		[field: SerializeField]
		public float4x4 BakeTimeTRS { get; set; }

		private ReflectionProbe ReflectionProbe
		{
			get
			{
				return null;
			}
		}
	}
}
