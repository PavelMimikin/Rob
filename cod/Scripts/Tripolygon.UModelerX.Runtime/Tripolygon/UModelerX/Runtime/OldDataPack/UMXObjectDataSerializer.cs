using System;
using System.IO;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	public static class UMXObjectDataSerializer
	{
		internal static string[] UMXModifierDataStructureList;

		internal static Type[] UMXModifierList;

		public static void LoadObjectModifierStackV2(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void LoadObjectModifierStackV2(UModelerXEditableMesh modelerMesh, BinaryReader binaryReader)
		{
		}

		public static void LoadObjectModifierStackV4(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void LoadObjectModifierStackV4(UModelerXEditableMesh modelerMesh, BinaryReader binaryReader)
		{
		}

		private static void DeserializeTextureDataStructure(string texturePaintJsonData, TexturePaintData loadPaintData)
		{
		}

		internal static void DeserializeModifierDataStructureType(int index, string modifierJsons, UMXModifier insertedModifier)
		{
		}

		public static void LoadObjectModifierStackV1(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void LoadObjectModifierStackV1(UModelerXEditableMesh modelerMesh, BinaryReader binaryReader)
		{
		}

		public static void UMXObjectDataOldDeserializer(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void UMXObjectDataOldDeserializer(UModelerXEditableMesh modelerMesh, BinaryReader binaryReader)
		{
		}

		public static void LoadEdMesh(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void ConvertRiggingData(UModelerXEditableMesh modeler)
		{
		}

		private static bool LoadPool(EdMesh edMesh, BinaryReader reader)
		{
			return false;
		}

		public static void LoadVertexPool(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void LoadEdgePool(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void LoadLoopPool(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void LoadFacePool(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void LoadFaceHolePool(EdMesh edMesh, BinaryReader reader)
		{
		}

		private static void LoadUVPool(EdMesh edMesh, BinaryReader reader)
		{
		}

		public static void LoadNormalPool(EdMesh edMesh, BinaryReader reader)
		{
		}

		internal static int ModifierIndexOf(UMXModifier modifier)
		{
			return 0;
		}

		internal static Type GetModifierType(int index)
		{
			return null;
		}

		public static void LoadObjectModifierStackV3(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void LoadObjectModifierStackV3(UModelerXEditableMesh modelerMesh, BinaryReader binaryReader)
		{
		}
	}
}
