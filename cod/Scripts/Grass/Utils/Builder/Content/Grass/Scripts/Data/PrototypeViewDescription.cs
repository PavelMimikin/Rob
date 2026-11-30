using System.Collections.Generic;
using UnityEngine;
using Utils.InstancedRendering.Data;

namespace Utils.Builder.Content.Grass.Scripts.Data
{
	[CreateAssetMenu(fileName = "PrototypesViewDescription", menuName = "ScriptableObjects/Prototypes/PrototypesViewDescription")]
	public class PrototypeViewDescription : ScriptableObject
	{
		public List<InstancedPrototypeLod> Lods;

		[Tooltip("Если флаг не стоит, то инстансы будут всегда направлены вверх. Если стоит флаг, то инстансы направлены по нормали террейна")]
		public bool RotateByTerrainNormal;

		[Tooltip("Регулирует скейл травы во время ее запекания в текстуру травы отображающуюся поверх террейна. Маленькой траве стоит делать скейл больше.")]
		public float ScaleDuringGrassOnTerrainTextureBaking;

		public bool IsValid()
		{
			return false;
		}

		public Bounds GetBounds()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		private bool IsLodsValid(List<InstancedPrototypeLod> lods)
		{
			return false;
		}
	}
}
