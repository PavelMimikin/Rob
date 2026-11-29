using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class TiffWriter
{
	private enum Tag
	{
		NewSubfileType = 254,
		SubfileType = 255,
		ImageWidth = 256,
		ImageLength = 257,
		BitsPerSample = 258,
		Compression = 259,
		PhotometricInterpretation = 262,
		Threshholding = 263,
		CellWidth = 264,
		CellLength = 265,
		FillOrder = 266,
		DocumentName = 269,
		ImageDescription = 270,
		Make = 271,
		Model = 272,
		StripOffsets = 273,
		Orientation = 274,
		SamplesPerPixel = 277,
		RowsPerStrip = 278,
		StripByteCounts = 279,
		MinSampleValue = 280,
		MaxSampleValue = 281,
		XResolution = 282,
		YResolution = 283,
		PlanarConfiguration = 284,
		PageName = 285,
		XPosition = 286,
		YPosition = 287,
		FreeOffsets = 288,
		FreeByteCounts = 289,
		GrayResponseUnit = 290,
		GrayResponseCurve = 291,
		T4Options = 292,
		T6Options = 293,
		ResolutionUnit = 296,
		PageNumber = 297,
		TransferFunction = 301,
		Software = 305,
		DateTime = 306,
		Artist = 315,
		HostComputer = 316,
		Predictor = 317,
		WhitePoint = 318,
		PrimaryChromaticities = 319,
		ColorMap = 320,
		HalftoneHints = 321,
		TileWidth = 322,
		TileLength = 323,
		TileOffsets = 324,
		TileByteCounts = 325,
		SubIFDs = 330,
		InkSet = 332,
		InkNames = 333,
		NumberOfInks = 334,
		DotRange = 336,
		TargetPrinter = 337,
		ExtraSamples = 338,
		SampleFormat = 339,
		SMinSampleValue = 340,
		SMaxSampleValue = 341,
		TransferRange = 342,
		ClipPath = 343,
		XClipPathUnits = 344,
		YClipPathUnits = 345,
		Indexed = 346,
		JPEGTables = 347,
		OPIProxy = 351,
		JPEGProc = 512,
		JPEGInterchangeFormat = 513,
		JPEGInterchangeFormatLength = 514,
		JPEGRestartInterval = 515,
		JPEGLosslessPredictors = 517,
		JPEGPointTransforms = 518,
		JPEGQTables = 519,
		JPEGDCTables = 520,
		JPEGACTables = 521,
		YCbCrCoefficients = 529,
		YCbCrSubSampling = 530,
		YCbCrPositioning = 531,
		ReferenceBlackWhite = 532,
		XMLPacket = 700,
		UIC1Tag = 32996,
		MakerNote = 34377,
		ExifIFD = 34665,
		ICCProfile = 34675,
		GeoKeyDirectory = 34732,
		GeoDoubleParams = 34735,
		GeoAsciiParams = 34736,
		ImageSourceData = 37724,
		GDAL_METADATA = 42112,
		GDAL_NODATA = 42113,
		OceScanjobDescription = 50215,
		OceApplicationSelector = 50216
	}

	private enum Type
	{
		Byte = 1,
		Ascii = 2,
		Sbyte = 6,
		Undefined = 7,
		Short = 3,
		SShort = 8,
		Long = 4,
		Slong = 9,
		Float = 11,
		Rational = 5,
		SRational = 10,
		Double = 12
	}

	private MemoryStream ImageSourceData;

	private MemoryStream ImageData;

	private int LayerCount;

	private int Width;

	private int Height;

	private Color[] Bitmap;

	public void Open(int w, int h)
	{
	}

	public void AddImage(int x, int y, Color32[] images, int w, int h, string name, bool alphachannel)
	{
	}

	public bool Close(string fname, bool alphaChannel = false)
	{
		return false;
	}

	private void WriteToImageSource(int x, int y, Color32[] images, int w, int h, string name, bool alphachannel)
	{
	}

	private void DrawImage(int x, int y, Color32[] images, int w, int h)
	{
	}

	private static char[] MakeKey(string key)
	{
		return null;
	}

	private static void WriteHeader(BinaryWriter outputstream, Tag tag, Type type, int count)
	{
	}

	private static void Write(BinaryWriter outputstream, Tag tag, ushort value)
	{
	}

	private static void Write(BinaryWriter outputstream, Tag tag, uint value)
	{
	}

	private static void WriteOffset(BinaryWriter outputstream, Tag tag, Type type, int count, uint offset)
	{
	}

	private static void AddIntegerArray(List<byte> buff, params uint[] value)
	{
	}

	private static void AddAscii(List<byte> buff, string text)
	{
	}

	private void WriteToFile(BinaryWriter outputstream, bool alphaChannel)
	{
	}

	private static byte[] Encode(Color32[] images, int w, int h, int channel)
	{
		return null;
	}

	private static byte[] EncodeRLE(Color32[] images, int w, int h, int channel)
	{
		return null;
	}

	public static void Print(string filePath)
	{
	}

	private static string ReadString(BinaryReader br, int len, bool reverse = false, int paddbytes = 1)
	{
		return null;
	}

	private static void PrintAdobeImageSourceData(BinaryReader br, FileStream fs, uint endofposition)
	{
	}

	private static byte[] packbits_decode(byte[] data, uint w, uint h)
	{
		return null;
	}

	private static ushort SwapEndian(ushort value)
	{
		return 0;
	}

	private static uint SwapEndian(uint value)
	{
		return 0u;
	}

	private static int GetTypeSize(ushort type)
	{
		return 0;
	}

	private static object GetValue(BinaryReader br, ushort type)
	{
		return null;
	}
}
