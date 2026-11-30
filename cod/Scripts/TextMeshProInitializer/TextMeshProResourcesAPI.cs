using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

public class TextMeshProResourcesAPI : ResourcesAPI
{
	private const string AssetsFolder = "Assets/TextMesh Pro/Assets";

	private const string MaterialsFolder = "Materials";

	private const string AssetExtension = ".asset";

	private const string MaterialExtension = ".mat";

	private static readonly Type settingsType;

	private static readonly Type fontAssetType;

	private static readonly Type materialType;

	private static readonly Type spriteAssetType;

	private bool isLoading;

	private Dictionary<int, IResourceLocation> locations;

	private List<AsyncOperationHandle> operations;

	public void ReleaseOperations()
	{
	}

	protected override Object Load(string path, Type systemTypeInstance)
	{
		return null;
	}

	private TMP_Settings LoadSettings(string path)
	{
		return null;
	}

	private T LoadAssetFromLocation<T>(string path, string subFolder, string extension) where T : Object
	{
		return default(T);
	}

	private void LoadResourceLocations()
	{
	}

	private T LoadAddressableAsset<T>(object key) where T : Object
	{
		return default(T);
	}

	private void AddLocations<T>(IList<IResourceLocation> locations, string requiredExtension, Dictionary<int, IResourceLocation> lookup)
	{
	}
}
