using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ClientCore.Http;
using Models.References.Ban;

namespace Game.Start
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class StartGameError : IEquatable<StartGameError>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Error : StartGameError, IEquatable<Error>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Reason { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public Error(string Reason)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Error left, Error right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Error left, Error right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Error other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Error([System.Runtime.CompilerServices.Nullable(1)] Error original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class HttpErrors : StartGameError, IEquatable<HttpErrors>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IEnumerable<HttpFail> Reasons { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public HttpErrors(IEnumerable<HttpFail> Reasons)
				: base(null)
			{
			}

			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HttpErrors left, HttpErrors right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HttpErrors left, HttpErrors right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(HttpErrors other)
			{
				return false;
			}

			[CompilerGenerated]
			protected HttpErrors([System.Runtime.CompilerServices.Nullable(1)] HttpErrors original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IEnumerable<HttpFail> Reasons)
			{
				Reasons = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Errors : StartGameError, IEquatable<Errors>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IEnumerable<string> Reasons { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public Errors(IEnumerable<string> Reasons)
				: base(null)
			{
			}

			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Errors left, Errors right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Errors left, Errors right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Errors other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Errors([System.Runtime.CompilerServices.Nullable(1)] Errors original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IEnumerable<string> Reasons)
			{
				Reasons = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class CompositeStartGameError : StartGameError, IEquatable<CompositeStartGameError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IEnumerable<StartGameError> StartGameErrors { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public CompositeStartGameError(IEnumerable<StartGameError> StartGameErrors)
				: base(null)
			{
			}

			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CompositeStartGameError left, CompositeStartGameError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CompositeStartGameError left, CompositeStartGameError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CompositeStartGameError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CompositeStartGameError([System.Runtime.CompilerServices.Nullable(1)] CompositeStartGameError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IEnumerable<StartGameError> StartGameErrors)
			{
				StartGameErrors = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class AddressableDownloadingFailedContentError : Error, IEquatable<AddressableDownloadingFailedContentError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public AddressableDownloadingFailedContentError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(AddressableDownloadingFailedContentError left, AddressableDownloadingFailedContentError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AddressableDownloadingFailedContentError left, AddressableDownloadingFailedContentError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AddressableDownloadingFailedContentError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AddressableDownloadingFailedContentError(AddressableDownloadingFailedContentError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class AntiCheatViolationError : StartGameError, IEquatable<AntiCheatViolationError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string ViolationMessage { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public AntiCheatViolationError(string ViolationMessage)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(AntiCheatViolationError left, AntiCheatViolationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(AntiCheatViolationError left, AntiCheatViolationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(AntiCheatViolationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected AntiCheatViolationError([System.Runtime.CompilerServices.Nullable(1)] AntiCheatViolationError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string ViolationMessage)
			{
				ViolationMessage = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class BanError : StartGameError, IEquatable<BanError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public long TimeLeft { get; set; }

			public BanReasonDescription Reason { get; set; }

			public string GameSupportUrl { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public BanError(long TimeLeft, BanReasonDescription Reason, string GameSupportUrl)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(BanError left, BanError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BanError left, BanError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BanError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BanError([System.Runtime.CompilerServices.Nullable(1)] BanError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long TimeLeft, out BanReasonDescription Reason, out string GameSupportUrl)
			{
				TimeLeft = default(long);
				Reason = null;
				GameSupportUrl = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class BuildNumberStartGameError : StartGameError, IEquatable<BuildNumberStartGameError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(BuildNumberStartGameError left, BuildNumberStartGameError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BuildNumberStartGameError left, BuildNumberStartGameError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BuildNumberStartGameError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BuildNumberStartGameError(BuildNumberStartGameError original)
				: base(null)
			{
			}

			public BuildNumberStartGameError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class CheckForCatalogUpdatesFailedError : Error, IEquatable<CheckForCatalogUpdatesFailedError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public CheckForCatalogUpdatesFailedError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(CheckForCatalogUpdatesFailedError left, CheckForCatalogUpdatesFailedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(CheckForCatalogUpdatesFailedError left, CheckForCatalogUpdatesFailedError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(CheckForCatalogUpdatesFailedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected CheckForCatalogUpdatesFailedError(CheckForCatalogUpdatesFailedError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class DecodeFailedConfigError : StartGameError, IEquatable<DecodeFailedConfigError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Url { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public DecodeFailedConfigError(string Url)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DecodeFailedConfigError left, DecodeFailedConfigError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DecodeFailedConfigError left, DecodeFailedConfigError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DecodeFailedConfigError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DecodeFailedConfigError([System.Runtime.CompilerServices.Nullable(1)] DecodeFailedConfigError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Url)
			{
				Url = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class DecodeFailedReferencesError : StartGameError, IEquatable<DecodeFailedReferencesError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Url { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public DecodeFailedReferencesError(string Url)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(DecodeFailedReferencesError left, DecodeFailedReferencesError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(DecodeFailedReferencesError left, DecodeFailedReferencesError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(DecodeFailedReferencesError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected DecodeFailedReferencesError([System.Runtime.CompilerServices.Nullable(1)] DecodeFailedReferencesError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Url)
			{
				Url = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class EosAntiCheatInitializationError : StartGameError, IEquatable<EosAntiCheatInitializationError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EosAntiCheatInitializationError left, EosAntiCheatInitializationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EosAntiCheatInitializationError left, EosAntiCheatInitializationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EosAntiCheatInitializationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EosAntiCheatInitializationError(EosAntiCheatInitializationError original)
				: base(null)
			{
			}

			public EosAntiCheatInitializationError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class EosAntiCheatModuleNotLoadedError : StartGameError, IEquatable<EosAntiCheatModuleNotLoadedError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public EosAntiCheatModuleNotLoadedError(int ErrorCode)
				: base(null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EosAntiCheatModuleNotLoadedError left, EosAntiCheatModuleNotLoadedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EosAntiCheatModuleNotLoadedError left, EosAntiCheatModuleNotLoadedError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EosAntiCheatModuleNotLoadedError other)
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
				ErrorCode = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class EosAuthorizationError : StartGameError, IEquatable<EosAuthorizationError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Reason { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public EosAuthorizationError(string Reason)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EosAuthorizationError left, EosAuthorizationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EosAuthorizationError left, EosAuthorizationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EosAuthorizationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EosAuthorizationError([System.Runtime.CompilerServices.Nullable(1)] EosAuthorizationError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class EosPlatformInitializationError : StartGameError, IEquatable<EosPlatformInitializationError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(EosPlatformInitializationError left, EosPlatformInitializationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(EosPlatformInitializationError left, EosPlatformInitializationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(EosPlatformInitializationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected EosPlatformInitializationError(EosPlatformInitializationError original)
				: base(null)
			{
			}

			public EosPlatformInitializationError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class GameTokenError : Error, IEquatable<GameTokenError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public GameTokenError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(GameTokenError left, GameTokenError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(GameTokenError left, GameTokenError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(GameTokenError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected GameTokenError(GameTokenError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class HardwareWarningQuitError : StartGameError, IEquatable<HardwareWarningQuitError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HardwareWarningQuitError left, HardwareWarningQuitError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HardwareWarningQuitError left, HardwareWarningQuitError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(HardwareWarningQuitError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected HardwareWarningQuitError(HardwareWarningQuitError original)
				: base(null)
			{
			}

			public HardwareWarningQuitError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class HashFailedReferencesError : StartGameError, IEquatable<HashFailedReferencesError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Url { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public HashFailedReferencesError(string Url)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(HashFailedReferencesError left, HashFailedReferencesError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(HashFailedReferencesError left, HashFailedReferencesError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(HashFailedReferencesError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected HashFailedReferencesError([System.Runtime.CompilerServices.Nullable(1)] HashFailedReferencesError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Url)
			{
				Url = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class LoadingFailedConfigError : HttpErrors, IEquatable<LoadingFailedConfigError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public LoadingFailedConfigError(IEnumerable<HttpFail> Reasons)
				: base((IEnumerable<HttpFail>)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LoadingFailedConfigError left, LoadingFailedConfigError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LoadingFailedConfigError left, LoadingFailedConfigError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(HttpErrors other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LoadingFailedConfigError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LoadingFailedConfigError(LoadingFailedConfigError original)
				: base((IEnumerable<HttpFail>)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out IEnumerable<HttpFail> Reasons)
			{
				Reasons = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class LoadingFailedContentError : StartGameError, IEquatable<LoadingFailedContentError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LoadingFailedContentError left, LoadingFailedContentError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LoadingFailedContentError left, LoadingFailedContentError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LoadingFailedContentError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LoadingFailedContentError(LoadingFailedContentError original)
				: base(null)
			{
			}

			public LoadingFailedContentError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class LoadingFailedReferencesError : HttpErrors, IEquatable<LoadingFailedReferencesError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public LoadingFailedReferencesError(IEnumerable<HttpFail> Reasons)
				: base((IEnumerable<HttpFail>)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LoadingFailedReferencesError left, LoadingFailedReferencesError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LoadingFailedReferencesError left, LoadingFailedReferencesError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(HttpErrors other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LoadingFailedReferencesError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LoadingFailedReferencesError(LoadingFailedReferencesError original)
				: base((IEnumerable<HttpFail>)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out IEnumerable<HttpFail> Reasons)
			{
				Reasons = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class LoginRequestError : StartGameError, IEquatable<LoginRequestError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public HttpFail Fail { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public LoginRequestError(HttpFail Fail)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(LoginRequestError left, LoginRequestError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(LoginRequestError left, LoginRequestError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(LoginRequestError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected LoginRequestError([System.Runtime.CompilerServices.Nullable(1)] LoginRequestError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out HttpFail Fail)
			{
				Fail = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class MaintenanceServerStartGameError : StartGameError, IEquatable<MaintenanceServerStartGameError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(MaintenanceServerStartGameError left, MaintenanceServerStartGameError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(MaintenanceServerStartGameError left, MaintenanceServerStartGameError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(MaintenanceServerStartGameError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected MaintenanceServerStartGameError(MaintenanceServerStartGameError original)
				: base(null)
			{
			}

			public MaintenanceServerStartGameError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class NotResolvedInputDevice : StartGameError, IEquatable<NotResolvedInputDevice>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NotResolvedInputDevice left, NotResolvedInputDevice right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NotResolvedInputDevice left, NotResolvedInputDevice right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NotResolvedInputDevice other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NotResolvedInputDevice(NotResolvedInputDevice original)
				: base(null)
			{
			}

			public NotResolvedInputDevice()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ResourceManagerError : Error, IEquatable<ResourceManagerError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public ResourceManagerError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ResourceManagerError left, ResourceManagerError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ResourceManagerError left, ResourceManagerError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ResourceManagerError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ResourceManagerError(ResourceManagerError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SteamInitializationError : Error, IEquatable<SteamInitializationError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public SteamInitializationError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SteamInitializationError left, SteamInitializationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SteamInitializationError left, SteamInitializationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SteamInitializationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SteamInitializationError(SteamInitializationError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SteamAuthTicketInvalidError : StartGameError, IEquatable<SteamAuthTicketInvalidError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public SteamAuthTicketInvalidError(bool LoggedOn)
				: base(null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SteamAuthTicketInvalidError left, SteamAuthTicketInvalidError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SteamAuthTicketInvalidError left, SteamAuthTicketInvalidError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SteamAuthTicketInvalidError other)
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
				LoggedOn = default(bool);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class SteamAuthTicketFailedError : StartGameError, IEquatable<SteamAuthTicketFailedError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Result { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public SteamAuthTicketFailedError(string Result)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SteamAuthTicketFailedError left, SteamAuthTicketFailedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SteamAuthTicketFailedError left, SteamAuthTicketFailedError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SteamAuthTicketFailedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SteamAuthTicketFailedError([System.Runtime.CompilerServices.Nullable(1)] SteamAuthTicketFailedError original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Result)
			{
				Result = null;
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SteamAuthTicketTimeoutError : StartGameError, IEquatable<SteamAuthTicketTimeoutError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SteamAuthTicketTimeoutError left, SteamAuthTicketTimeoutError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SteamAuthTicketTimeoutError left, SteamAuthTicketTimeoutError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SteamAuthTicketTimeoutError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SteamAuthTicketTimeoutError(SteamAuthTicketTimeoutError original)
				: base(null)
			{
			}

			public SteamAuthTicketTimeoutError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class UnhandledException : StartGameError, IEquatable<UnhandledException>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Condition { get; set; }

			public string StackTrace { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public UnhandledException(string Condition, string StackTrace)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(UnhandledException left, UnhandledException right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(UnhandledException left, UnhandledException right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(UnhandledException other)
			{
				return false;
			}

			[CompilerGenerated]
			protected UnhandledException([System.Runtime.CompilerServices.Nullable(1)] UnhandledException original)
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

		[System.Runtime.CompilerServices.Nullable(0)]
		public class UpdateCatalogsFailedError : Error, IEquatable<UpdateCatalogsFailedError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			public UpdateCatalogsFailedError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(UpdateCatalogsFailedError left, UpdateCatalogsFailedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(UpdateCatalogsFailedError left, UpdateCatalogsFailedError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(Error other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(UpdateCatalogsFailedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected UpdateCatalogsFailedError(UpdateCatalogsFailedError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class VersionNotFoundConfigError : StartGameError, IEquatable<VersionNotFoundConfigError>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string Version { get; set; }

			public string Url { get; set; }

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

			public VersionNotFoundConfigError(string Version, string Url)
				: base(null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(VersionNotFoundConfigError left, VersionNotFoundConfigError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(VersionNotFoundConfigError left, VersionNotFoundConfigError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(VersionNotFoundConfigError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected VersionNotFoundConfigError([System.Runtime.CompilerServices.Nullable(1)] VersionNotFoundConfigError original)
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

		[System.Runtime.CompilerServices.Nullable(0)]
		public class ConnectionLostError : StartGameError, IEquatable<ConnectionLostError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(ConnectionLostError left, ConnectionLostError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(ConnectionLostError left, ConnectionLostError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(ConnectionLostError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ConnectionLostError(ConnectionLostError original)
				: base(null)
			{
			}

			public ConnectionLostError()
				: base(null)
			{
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public class SecurityViolationError : StartGameError, IEquatable<SecurityViolationError>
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

			public override StartGameErrorCode Code
			{
				get
				{
					return StartGameErrorCode.None;
				}
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(SecurityViolationError left, SecurityViolationError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(SecurityViolationError left, SecurityViolationError right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public sealed override bool Equals(StartGameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(SecurityViolationError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected SecurityViolationError(SecurityViolationError original)
				: base(null)
			{
			}

			public SecurityViolationError()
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(StartGameError left, StartGameError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(StartGameError left, StartGameError right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(StartGameError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StartGameError(StartGameError original)
		{
		}

		protected StartGameError()
		{
		}
	}
}
