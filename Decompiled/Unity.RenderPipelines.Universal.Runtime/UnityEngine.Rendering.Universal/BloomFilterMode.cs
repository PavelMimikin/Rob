namespace UnityEngine.Rendering.Universal;

public enum BloomFilterMode
{
	[Tooltip("Best quality.")]
	Gaussian,
	[Tooltip("Balanced quality and speed.")]
	Dual,
	[Tooltip("Lowest quality. Fastest at low resolutions. Saves memory.")]
	Kawase
}
