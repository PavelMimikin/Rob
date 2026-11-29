using System.Runtime.CompilerServices;

namespace UMX3rdParty.UnityMeshSimplifier;

public struct SymmetricMatrix
{
	public double m0 = 0.0;

	public double m1 = 0.0;

	public double m2 = 0.0;

	public double m3 = 0.0;

	public double m4 = 0.0;

	public double m5 = 0.0;

	public double m6 = 0.0;

	public double m7 = 0.0;

	public double m8 = 0.0;

	public double m9 = 0.0;

	public double this[int index]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return 0.0;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public SymmetricMatrix(double c)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public SymmetricMatrix(double m0, double m1, double m2, double m3, double m4, double m5, double m6, double m7, double m8, double m9)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public SymmetricMatrix(double a, double b, double c, double d)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static SymmetricMatrix operator +(SymmetricMatrix a, SymmetricMatrix b)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal double Determinant1()
	{
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal double Determinant2()
	{
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal double Determinant3()
	{
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal double Determinant4()
	{
		return 0.0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double Determinant(int a11, int a12, int a13, int a21, int a22, int a23, int a31, int a32, int a33)
	{
		return 0.0;
	}
}
