using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ClientCore.Http;
using Models.References.Ban;

namespace Game.Start;

public abstract record StartGameError
{
	public record Error(string Reason) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Reason { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Error? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Error(Error original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record HttpErrors(IEnumerable<HttpFail> Reasons) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IEnumerable<HttpFail> Reasons { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public virtual bool Equals(HttpErrors? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HttpErrors(HttpErrors original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<HttpFail> Reasons)
		{
			Reasons = null;
		}
	}

	public record Errors(IEnumerable<string> Reasons) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IEnumerable<string> Reasons { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public virtual bool Equals(Errors? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Errors(Errors original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<string> Reasons)
		{
			Reasons = null;
		}
	}

	public record CompositeStartGameError(IEnumerable<StartGameError> StartGameErrors) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public IEnumerable<StartGameError> StartGameErrors { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public virtual bool Equals(CompositeStartGameError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CompositeStartGameError(CompositeStartGameError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IEnumerable<StartGameError> StartGameErrors)
		{
			StartGameErrors = null;
		}
	}

	public record AddressableDownloadingFailedContentError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(AddressableDownloadingFailedContentError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AddressableDownloadingFailedContentError(AddressableDownloadingFailedContentError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record AntiCheatViolationError(string ViolationMessage) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string ViolationMessage { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(AntiCheatViolationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AntiCheatViolationError(AntiCheatViolationError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string ViolationMessage)
		{
			ViolationMessage = null;
		}
	}

	public record BanError(long TimeLeft, BanReasonDescription Reason, string GameSupportUrl) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public long TimeLeft { get; set; }

		public BanReasonDescription Reason { get; set; }

		public string GameSupportUrl { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(BanError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BanError(BanError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long TimeLeft, out BanReasonDescription Reason, out string GameSupportUrl)
		{
			TimeLeft = default;
			Reason = null;
			GameSupportUrl = null;
		}
	}

	public record BuildNumberStartGameError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(BuildNumberStartGameError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected BuildNumberStartGameError(BuildNumberStartGameError original)
			: base(null)
		{
		}
	}

	public record CheckForCatalogUpdatesFailedError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(CheckForCatalogUpdatesFailedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CheckForCatalogUpdatesFailedError(CheckForCatalogUpdatesFailedError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record DecodeFailedConfigError(string Url) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Url { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(DecodeFailedConfigError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DecodeFailedConfigError(DecodeFailedConfigError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url)
		{
			Url = null;
		}
	}

	public record DecodeFailedReferencesError(string Url) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Url { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(DecodeFailedReferencesError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DecodeFailedReferencesError(DecodeFailedReferencesError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url)
		{
			Url = null;
		}
	}

	public record EosAntiCheatInitializationError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(EosAntiCheatInitializationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EosAntiCheatInitializationError(EosAntiCheatInitializationError original)
			: base(null)
		{
		}
	}

	public record EosAntiCheatModuleNotLoadedError(int ErrorCode) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public int ErrorCode { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(EosAntiCheatModuleNotLoadedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EosAntiCheatModuleNotLoadedError(EosAntiCheatModuleNotLoadedError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int ErrorCode)
		{
			ErrorCode = default;
		}
	}

	public record EosAuthorizationError(string Reason) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Reason { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(EosAuthorizationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EosAuthorizationError(EosAuthorizationError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record EosPlatformInitializationError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(EosPlatformInitializationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected EosPlatformInitializationError(EosPlatformInitializationError original)
			: base(null)
		{
		}
	}

	public record GameTokenError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(GameTokenError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GameTokenError(GameTokenError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record HardwareWarningQuitError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(HardwareWarningQuitError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HardwareWarningQuitError(HardwareWarningQuitError original)
			: base(null)
		{
		}
	}

	public record HashFailedReferencesError(string Url) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Url { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(HashFailedReferencesError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected HashFailedReferencesError(HashFailedReferencesError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Url)
		{
			Url = null;
		}
	}

	public record LoadingFailedConfigError(IEnumerable<HttpFail> Reasons) : HttpErrors((IEnumerable<HttpFail>)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(LoadingFailedConfigError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoadingFailedConfigError(LoadingFailedConfigError original)
			: base((IEnumerable<HttpFail>)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out IEnumerable<HttpFail> Reasons)
		{
			Reasons = null;
		}
	}

	public record LoadingFailedContentError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(LoadingFailedContentError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoadingFailedContentError(LoadingFailedContentError original)
			: base(null)
		{
		}
	}

	public record LoadingFailedReferencesError(IEnumerable<HttpFail> Reasons) : HttpErrors((IEnumerable<HttpFail>)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(LoadingFailedReferencesError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoadingFailedReferencesError(LoadingFailedReferencesError original)
			: base((IEnumerable<HttpFail>)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out IEnumerable<HttpFail> Reasons)
		{
			Reasons = null;
		}
	}

	public record LoginRequestError(HttpFail Fail) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public HttpFail Fail { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(LoginRequestError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoginRequestError(LoginRequestError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out HttpFail Fail)
		{
			Fail = null;
		}
	}

	public record MaintenanceServerStartGameError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(MaintenanceServerStartGameError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected MaintenanceServerStartGameError(MaintenanceServerStartGameError original)
			: base(null)
		{
		}
	}

	public record NotResolvedInputDevice() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(NotResolvedInputDevice? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NotResolvedInputDevice(NotResolvedInputDevice original)
			: base(null)
		{
		}
	}

	public record ResourceManagerError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(ResourceManagerError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ResourceManagerError(ResourceManagerError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record SteamInitializationError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(SteamInitializationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SteamInitializationError(SteamInitializationError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record SteamAuthTicketInvalidError(bool LoggedOn) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public bool LoggedOn { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(SteamAuthTicketInvalidError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SteamAuthTicketInvalidError(SteamAuthTicketInvalidError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out bool LoggedOn)
		{
			LoggedOn = default;
		}
	}

	public record SteamAuthTicketFailedError(string Result) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Result { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(SteamAuthTicketFailedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SteamAuthTicketFailedError(SteamAuthTicketFailedError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Result)
		{
			Result = null;
		}
	}

	public record SteamAuthTicketTimeoutError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(SteamAuthTicketTimeoutError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SteamAuthTicketTimeoutError(SteamAuthTicketTimeoutError original)
			: base(null)
		{
		}
	}

	public record UnhandledException(string Condition, string StackTrace) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Condition { get; set; }

		public string StackTrace { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(UnhandledException? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UnhandledException(UnhandledException original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Condition, out string StackTrace)
		{
			Condition = null;
			StackTrace = null;
		}
	}

	public record UpdateCatalogsFailedError(string Reason) : Error((string)null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(UpdateCatalogsFailedError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected UpdateCatalogsFailedError(UpdateCatalogsFailedError original)
			: base((string)null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}

	public record VersionNotFoundConfigError(string Version, string Url) : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Version { get; set; }

		public string Url { get; set; }

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(VersionNotFoundConfigError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected VersionNotFoundConfigError(VersionNotFoundConfigError original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Version, out string Url)
		{
			Version = null;
			Url = null;
		}
	}

	public record ConnectionLostError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(ConnectionLostError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ConnectionLostError(ConnectionLostError original)
			: base(null)
		{
		}
	}

	public record SecurityViolationError() : StartGameError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public override StartGameErrorCode Code => StartGameErrorCode.None;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(SecurityViolationError? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SecurityViolationError(SecurityViolationError original)
			: base(null)
		{
		}
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public abstract StartGameErrorCode Code { get; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(StartGameError? other)
	{
		return false;
	}
}
