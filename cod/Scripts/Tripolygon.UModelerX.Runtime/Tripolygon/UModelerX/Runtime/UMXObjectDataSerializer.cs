using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class UMXObjectDataSerializer
	{
		[Serializable]
		public struct CommandData
		{
			[SerializeReference]
			public UMXCommand Command;

			[SerializeField]
			public EdMeshBackup ShelfBackup;

			[SerializeField]
			public EdMeshModified ShelfModified;
		}

		[Serializable]
		public struct CommandBackup
		{
			[SerializeField]
			public int CommandIndex;

			[SerializeField]
			public string[] UndoItems;

			[SerializeField]
			public string[] RedoItems;

			[SerializeField]
			public CommandData[] Commands;
		}

		public static float lastBackupTime;

		public static float updateTime;

		public static void LoadObject(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static bool SaveObjectModifierStack(UModelerXEditableMesh modelerMesh, UMXObjectData objectData = null)
		{
			return false;
		}

		public static bool SaveObjectModifierStackV5(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
			return false;
		}

		public static byte[] SaveObjectModifierStackV5(UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		public static string SaveBackupFile(UModelerXEditableMesh modelerMesh)
		{
			return null;
		}

		public static string SaveBackupFile(EdMesh edMesh)
		{
			return null;
		}

		public static void SaveBackupFile(UModelerXEditableMesh modelerMesh, string subfolder)
		{
		}

		public static void SaveBackupFile(EdMesh edMesh, string subfolder)
		{
		}

		public static void SaveBackupSystemInfo(string subFolder)
		{
		}

		public static void SaveBackupCommandFile(string subfolder)
		{
		}

		public static string SaveJsonFile(string jsonString, string folder, string baseFileName)
		{
			return null;
		}

		public static string SaveStringToBinaryFile(string saveData, string folder, string baseFileName)
		{
			return null;
		}

		public static byte[] Compress(string text)
		{
			return null;
		}

		public static string TryGetAssetsRelativePath(string absolute)
		{
			return null;
		}

		private static string ResolveWritableRoot(bool preferAssetsInEditor)
		{
			return null;
		}

		private static string EnsureSubfolder(string root, string subfolder)
		{
			return null;
		}

		private static string SanitizeFileName(string name)
		{
			return null;
		}

		private static string GenerateUniquePath(string dir, string baseName, string ext)
		{
			return null;
		}

		public static void LoadObjectModifierStackV5(UModelerXEditableMesh modelerMesh, UMXObjectData objectData)
		{
		}

		public static void LoadObjectModifierStackV5(UModelerXEditableMesh modelerMesh, byte[] dataStream)
		{
		}
	}
}
