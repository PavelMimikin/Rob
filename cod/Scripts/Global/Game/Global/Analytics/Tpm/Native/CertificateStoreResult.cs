using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class CertificateStoreResult
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<byte[]> _003CCertificates_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CFailedStage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly NativeError _003CError_003Ek__BackingField;

		public IReadOnlyList<byte[]> Certificates
		{
			[CompilerGenerated]
			get
			{
				return _003CCertificates_003Ek__BackingField;
			}
		}

		public string FailedStage
		{
			[CompilerGenerated]
			get
			{
				return _003CFailedStage_003Ek__BackingField;
			}
		}

		public NativeError Error
		{
			[CompilerGenerated]
			get
			{
				return _003CError_003Ek__BackingField;
			}
		}

		public bool IsSuccess
		{
			get
			{
				return false;
			}
		}

		private CertificateStoreResult(IReadOnlyList<byte[]> certificates, string failedStage, NativeError error)
		{
		}

		public static CertificateStoreResult Success(IReadOnlyList<byte[]> certificates)
		{
			return null;
		}

		public static CertificateStoreResult Fail(string stage, NativeError error)
		{
			return null;
		}
	}
}
