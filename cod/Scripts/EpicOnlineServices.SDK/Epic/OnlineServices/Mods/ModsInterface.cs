using System;

namespace Epic.OnlineServices.Mods
{
	public sealed class ModsInterface : Handle
	{
		public const int COPYMODINFO_API_LATEST = 1;

		public const int ENUMERATEMODS_API_LATEST = 1;

		public const int INSTALLMOD_API_LATEST = 1;

		public const int MODINFO_API_LATEST = 1;

		public const int MOD_IDENTIFIER_API_LATEST = 1;

		public const int UNINSTALLMOD_API_LATEST = 1;

		public const int UPDATEMOD_API_LATEST = 1;

		public ModsInterface()
		{
		}

		public ModsInterface(IntPtr innerHandle)
		{
		}

		public Result CopyModInfo(ref CopyModInfoOptions options, out ModInfo? outEnumeratedMods)
		{
			outEnumeratedMods = null;
			return Result.Success;
		}

		public void EnumerateMods(ref EnumerateModsOptions options, object clientData, OnEnumerateModsCallback completionDelegate)
		{
		}

		public void InstallMod(ref InstallModOptions options, object clientData, OnInstallModCallback completionDelegate)
		{
		}

		public void UninstallMod(ref UninstallModOptions options, object clientData, OnUninstallModCallback completionDelegate)
		{
		}

		public void UpdateMod(ref UpdateModOptions options, object clientData, OnUpdateModCallback completionDelegate)
		{
		}
	}
}
