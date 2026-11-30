using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.Analytics.Tpm.Native;
using Game.Global.Analytics.Tpm.Tpm2;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbe
	{
		private sealed class TbsSession : IDisposable
		{
			private readonly ITpmPlatform _platform;

			private ITbsContext _context;

			private NativeError _openError;

			private bool _wasOpenAttempted;

			[CompilerGenerated]
			private readonly bool _003CIsTpm20_003Ek__BackingField;

			public bool IsTpm20
			{
				[CompilerGenerated]
				get
				{
					return _003CIsTpm20_003Ek__BackingField;
				}
			}

			public TbsSession(ITpmPlatform platform, bool isTpm20)
			{
			}

			public NativeResult<Tpm2Client> GetClient()
			{
				return default(NativeResult<Tpm2Client>);
			}

			public void Dispose()
			{
			}
		}

		public const string Version = "1.0.0";

		private const uint TpmVersion20 = 2u;

		private const string ManufacturerIdProperty = "PCP_TPM_MANUFACTURER_ID";

		private const string FirmwareVersionProperty = "PCP_TPM_FW_VERSION";

		private const uint RsaEkCertificateNvIndex = 29360130u;

		private const uint EkCertificateChainFirstNvIndex = 29360384u;

		private const uint EkCertificateChainLastNvIndex = 29360639u;

		private const int MaxEkCertificateChainIndices = 16;

		private const int MaxNvIndexSize = 16384;

		private const int DefaultNvChunkSize = 512;

		private const int MaxNvChunkSize = 4096;

		private static readonly string[] _ekStoreSources;

		private readonly ITpmPlatform _platform;

		public TpmEkProbe(ITpmPlatform platform)
		{
		}

		public TpmEkProbeResult Run(TpmEkProbeProgress progress)
		{
			return null;
		}

		private void Collect(TpmEkProbeProgress progress, TpmEkCertificateCollection collection)
		{
		}

		private string ReadOptionalWindowsVersion()
		{
			return null;
		}

		private uint? ReadTpmVersion(TpmEkCertificateCollection collection)
		{
			return null;
		}

		private IPcpProvider OpenProvider(TpmEkCertificateCollection collection)
		{
			return null;
		}

		private static string ReadOptionalManufacturerId(IPcpProvider provider, TbsSession tbs)
		{
			return null;
		}

		private static string ReadOptionalPcpManufacturerId(IPcpProvider provider)
		{
			return null;
		}

		private static string ReadOptionalTpm2ManufacturerId(TbsSession tbs)
		{
			return null;
		}

		private static string ReadOptionalFirmwareVersion(IPcpProvider provider)
		{
			return null;
		}

		private static void ReadEkStores(IPcpProvider provider, TpmEkProbeProgress progress, TpmEkCertificateCollection collection)
		{
		}

		private static TpmEkProbeOutcome ReadEkStore(IPcpProvider provider, string source, TpmEkCertificateCollection collection)
		{
			return null;
		}

		private static void ReadEkFromNv(TbsSession tbs, TpmEkProbeProgress progress, TpmEkCertificateCollection collection)
		{
		}

		private static void ReadIntermediatesWithoutRiskingEk(TbsSession tbs, TpmEkProbeProgress progress, TpmEkCertificateCollection collection)
		{
		}

		private static NativeResult<byte[]> ReadNvIndex(Tpm2Client client, uint index, int chunkSize)
		{
			return default(NativeResult<byte[]>);
		}

		private static int GetNvChunkSize(Tpm2Client client)
		{
			return 0;
		}

		private static TpmEkProbeResult CreateResult(TpmEkProbeProgress progress, TpmEkCertificateCollection collection, long durationMs)
		{
			return null;
		}

		private static TpmEkProbeOutcome SelectFailure(IReadOnlyList<TpmEkProbeOutcome> outcomes)
		{
			return null;
		}

		private static TpmEkProbeOutcome FindFirstBlocking(IReadOnlyList<TpmEkProbeOutcome> outcomes)
		{
			return null;
		}

		private static TpmEkProbeOutcome FindFirst(IReadOnlyList<TpmEkProbeOutcome> outcomes, TpmEkProbeOutcomeKind kind)
		{
			return null;
		}

		private static string[] ToArray(IReadOnlyList<string> values)
		{
			return null;
		}
	}
}
