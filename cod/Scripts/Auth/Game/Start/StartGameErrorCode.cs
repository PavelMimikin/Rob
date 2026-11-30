namespace Game.Start
{
	public enum StartGameErrorCode
	{
		None = 0,
		ConfigLoadingFailed = 101,
		ConfigDecodeFailed = 102,
		ReferencesLoadingFailed = 110,
		ContentLoadingFailed = 120,
		ContentDownloadingFailed = 121,
		CatalogUpdatesCheckFailed = 122,
		CatalogsUpdateFailed = 123,
		ResourceManagerFailed = 124,
		ConnectionLost = 201,
		LoginUnavailable = 202,
		VersionNotFound = 301,
		BuildNumberMismatch = 302,
		ReferencesHashFailed = 303,
		ReferencesDecodeFailed = 304,
		LoginFailed = 401,
		GameTokenFailed = 402,
		EosAuthorizationFailed = 403,
		EosPlatformInitializationFailed = 404,
		SteamInitializationFailed = 405,
		SteamAuthTicketInvalid = 406,
		SteamAuthTicketFailed = 407,
		SteamAuthTicketTimeout = 408,
		AntiCheatInitializationFailed = 501,
		AntiCheatModuleNotLoaded = 502,
		SecurityViolation = 503,
		AntiCheatViolation = 506,
		InputDeviceNotResolved = 601,
		Unknown = 901,
		UnknownMultiple = 902,
		Composite = 903,
		UnhandledException = 904
	}
}
