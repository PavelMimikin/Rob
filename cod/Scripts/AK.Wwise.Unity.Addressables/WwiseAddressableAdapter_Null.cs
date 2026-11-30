using System.Runtime.CompilerServices;

public class WwiseAddressableAdapter_Null
{
	private bool _shouldLogMissmatch;

	private string _currentIntegrationVersion;

	private string _packageVersion;

	private static string GetPackageVersion()
	{
		return null;
	}

	public void LogMissMatchVersion()
	{
	}

	private void LogNotImplemented([CallerMemberName] string methodName = null)
	{
	}

	public virtual void ResetInstance(ref AkUnitySoundEngineInitialization instance)
	{
	}

	public virtual void CreateFolderFromAkUtilities(string folderPath)
	{
	}

	public virtual bool IsAutoBankEnabled()
	{
		return false;
	}

	public virtual string GetFullPath(string basePath, string relativePath)
	{
		return null;
	}

	public virtual string MakeRelativePath(string fromPath, string toPath)
	{
		return null;
	}

	public virtual string GetRootOuputPath()
	{
		return null;
	}

	public virtual void WwiseLog(string message)
	{
	}

	public virtual void WwiseWarning(string message)
	{
	}

	public virtual void WwiseError(string message)
	{
	}

	public virtual void WwiseLogFormat(string message, params object[] args)
	{
	}

	public virtual void WwiseWarningFormat(string message, params object[] args)
	{
	}

	public virtual void WwiseErrorFormat(string message, params object[] args)
	{
	}
}
