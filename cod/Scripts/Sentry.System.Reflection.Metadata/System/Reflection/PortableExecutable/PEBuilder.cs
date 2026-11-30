using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class PEBuilder
	{
		[Nullable(0)]
		[IsReadOnly]
		protected struct Section
		{
			public readonly string Name;

			public readonly System.Reflection.PortableExecutable.SectionCharacteristics Characteristics;

			public Section(string name, System.Reflection.PortableExecutable.SectionCharacteristics characteristics)
			{
				Name = null;
				Characteristics = System.Reflection.PortableExecutable.SectionCharacteristics.TypeReg;
			}
		}

		[IsReadOnly]
		private struct SerializedSection
		{
			public readonly BlobBuilder Builder;

			public readonly string Name;

			public readonly System.Reflection.PortableExecutable.SectionCharacteristics Characteristics;

			public readonly int RelativeVirtualAddress;

			public readonly int SizeOfRawData;

			public readonly int PointerToRawData;

			public int VirtualSize
			{
				get
				{
					return 0;
				}
			}

			public SerializedSection(BlobBuilder builder, string name, System.Reflection.PortableExecutable.SectionCharacteristics characteristics, int relativeVirtualAddress, int sizeOfRawData, int pointerToRawData)
			{
				Builder = null;
				Name = null;
				Characteristics = System.Reflection.PortableExecutable.SectionCharacteristics.TypeReg;
				RelativeVirtualAddress = 0;
				SizeOfRawData = 0;
				PointerToRawData = 0;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetContentToSign_003Ed__29 : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private Blob _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private int peHeadersSize;

			public int _003C_003E3__peHeadersSize;

			private int peHeaderAlignment;

			public int _003C_003E3__peHeaderAlignment;

			private BlobBuilder peImage;

			public BlobBuilder _003C_003E3__peImage;

			private Blob strongNameSignatureFixup;

			public Blob _003C_003E3__strongNameSignatureFixup;

			private int _003CremainingHeaderToSign_003E5__2;

			private int _003CremainingHeader_003E5__3;

			private BlobBuilder.Blobs _003C_003E7__wrap3;

			private Blob _003Cblob_003E5__5;

			private int _003CblobStart_003E5__6;

			private int _003CblobLength_003E5__7;

			private int _003Clength_003E5__8;

			Blob IEnumerator<Blob>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(Blob);
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetContentToSign_003Ed__29(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<Blob> IEnumerable<Blob>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetContentToChecksum_003Ed__32 : IEnumerable<Blob>, IEnumerable, IEnumerator<Blob>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private Blob _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private BlobBuilder peImage;

			public BlobBuilder _003C_003E3__peImage;

			private Blob checksumFixup;

			public Blob _003C_003E3__checksumFixup;

			private BlobBuilder.Blobs _003C_003E7__wrap1;

			private Blob _003Cblob_003E5__3;

			Blob IEnumerator<Blob>.Current
			{
				[DebuggerHidden]
				get
				{
					return default(Blob);
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetContentToChecksum_003Ed__32(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<Blob> IEnumerable<Blob>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private readonly PEHeaderBuilder _003CHeader_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> _003CIdProvider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsDeterministic_003Ek__BackingField;

		private readonly Lazy<System.Collections.Immutable.ImmutableArray<Section>> _lazySections;

		private Blob _lazyChecksum;

		private static readonly byte[] s_dosHeader;

		internal static int DosHeaderSize;

		public PEHeaderBuilder Header
		{
			[CompilerGenerated]
			get
			{
				return _003CHeader_003Ek__BackingField;
			}
		}

		public Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> IdProvider
		{
			[CompilerGenerated]
			get
			{
				return _003CIdProvider_003Ek__BackingField;
			}
		}

		public bool IsDeterministic
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDeterministic_003Ek__BackingField;
			}
		}

		protected PEBuilder(PEHeaderBuilder header, [Nullable(new byte[] { 2, 1 })] Func<IEnumerable<Blob>, System.Reflection.Metadata.BlobContentId> deterministicIdProvider)
		{
		}

		[NullableContext(0)]
		protected System.Collections.Immutable.ImmutableArray<Section> GetSections()
		{
			return default(System.Collections.Immutable.ImmutableArray<Section>);
		}

		[NullableContext(0)]
		protected abstract System.Collections.Immutable.ImmutableArray<Section> CreateSections();

		protected abstract BlobBuilder SerializeSection(string name, SectionLocation location);

		protected internal abstract PEDirectoriesBuilder GetDirectories();

		public System.Reflection.Metadata.BlobContentId Serialize(BlobBuilder builder)
		{
			return default(System.Reflection.Metadata.BlobContentId);
		}

		private System.Collections.Immutable.ImmutableArray<SerializedSection> SerializeSections()
		{
			return default(System.Collections.Immutable.ImmutableArray<SerializedSection>);
		}

		private void WritePESignature(BlobBuilder builder)
		{
		}

		private void WriteCoffHeader(BlobBuilder builder, System.Collections.Immutable.ImmutableArray<SerializedSection> sections, out Blob stampFixup)
		{
			stampFixup = default(Blob);
		}

		private void WritePEHeader(BlobBuilder builder, PEDirectoriesBuilder directories, System.Collections.Immutable.ImmutableArray<SerializedSection> sections)
		{
		}

		private void WriteSectionHeaders(BlobBuilder builder, System.Collections.Immutable.ImmutableArray<SerializedSection> serializedSections)
		{
		}

		private static void WriteSectionHeader(BlobBuilder builder, SerializedSection serializedSection)
		{
		}

		private static int IndexOfSection(System.Collections.Immutable.ImmutableArray<SerializedSection> sections, System.Reflection.PortableExecutable.SectionCharacteristics characteristics)
		{
			return 0;
		}

		private static int SumRawDataSizes(System.Collections.Immutable.ImmutableArray<SerializedSection> sections, System.Reflection.PortableExecutable.SectionCharacteristics characteristics)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(_003CGetContentToSign_003Ed__29))]
		internal static IEnumerable<Blob> GetContentToSign(BlobBuilder peImage, int peHeadersSize, int peHeaderAlignment, Blob strongNameSignatureFixup)
		{
			return null;
		}

		internal static Blob GetPrefixBlob(Blob container, Blob blob)
		{
			return default(Blob);
		}

		internal static Blob GetSuffixBlob(Blob container, Blob blob)
		{
			return default(Blob);
		}

		[IteratorStateMachine(typeof(_003CGetContentToChecksum_003Ed__32))]
		internal static IEnumerable<Blob> GetContentToChecksum(BlobBuilder peImage, Blob checksumFixup)
		{
			return null;
		}

		internal void Sign(BlobBuilder peImage, Blob strongNameSignatureFixup, Func<IEnumerable<Blob>, byte[]> signatureProvider)
		{
		}

		internal static uint CalculateChecksum(BlobBuilder peImage, Blob checksumFixup)
		{
			return 0u;
		}

		private static uint CalculateChecksum(IEnumerable<Blob> blobs)
		{
			return 0u;
		}

		private static uint AggregateChecksum(uint checksum, ushort value)
		{
			return 0u;
		}
	}
}
