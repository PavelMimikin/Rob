using UnityEngine;

namespace Game.Rendering.SDFEffects
{
	public struct EmitterSdfData
	{
		public Vector4 PositionRadius;

		public Vector4 ShapeData;

		public Vector4 Parameters;

		public Vector4 EffectParameters;

		public Vector4 BoxRotation;

		public const int Stride = 80;
	}
}
