using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Cryptography;
using System.Text;
using iJGS0KSKPRob5vBdXYQ;

namespace kmDVaHMryI7Iud0MWO7;

internal class jrtxoAM3Ka8sl6FpDcw
{
	private delegate void X5WR5uKHusV1A2ExdE1(object o);

	internal class irnBR3K6uiVHlTPuAfe : Attribute
	{
		internal class DkUfxvK2f3S3Z2hYl3w<WuvZ3fKOKaXDonBbQqM>
		{
			internal static object Jjda63ku5051PmuvK04;

			public DkUfxvK2f3S3Z2hYl3w()
			{
				VABMchanGb();
				XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
				base._002Ector();
				int num = 0;
				if (0 == 0)
				{
					num = 0;
				}
				switch (num)
				{
				case 0:
					break;
				}
			}

			internal static bool R7SDkpkix7qxZTsHMM8()
			{
				return Jjda63ku5051PmuvK04 == null;
			}

			internal static object R2XGNPk8ceUUhTe64Ar()
			{
				return Jjda63ku5051PmuvK04;
			}
		}

		public irnBR3K6uiVHlTPuAfe(object P_0)
		{
		}
	}

	internal class G5HJUVK11fHcVfC86f6
	{
		internal static string P0oK40R6Od(string P_0, string P_1)
		{
			byte[] array = (byte[])KuiU2QkGGAwmsaWF4P3(WOJpq9kL4XIR4Jl0oOc(), P_0);
			byte[] key = new byte[32]
			{
				82, 102, 104, 110, 32, 77, 24, 34, 118, 181,
				51, 17, 18, 51, 12, 109, 10, 32, 77, 24,
				34, 158, 161, 41, 97, 28, 118, 181, 5, 25,
				1, 88
			};
			byte[] iV = (byte[])uYsOeGkp7fm0rSyGmME(KuiU2QkGGAwmsaWF4P3(Encoding.Unicode, P_1));
			MemoryStream memoryStream = new MemoryStream();
			SymmetricAlgorithm symmetricAlgorithm = (SymmetricAlgorithm)k135CTkUVA3IQyRxjAI();
			symmetricAlgorithm.Key = key;
			symmetricAlgorithm.IV = iV;
			CryptoStream cryptoStream = new CryptoStream(memoryStream, symmetricAlgorithm.CreateEncryptor(), CryptoStreamMode.Write);
			m8U4qxkBPCYRKpaDc5e(cryptoStream, array, 0, array.Length);
			nh8dE3kjdnQ8yXdbUeo(cryptoStream);
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		internal static object WOJpq9kL4XIR4Jl0oOc()
		{
			return Encoding.Unicode;
		}

		internal static object KuiU2QkGGAwmsaWF4P3(object P_0, object P_1)
		{
			return ((Encoding)P_0).GetBytes((string)P_1);
		}

		internal static object uYsOeGkp7fm0rSyGmME(object P_0)
		{
			return wIYMdy2BRF((byte[])P_0);
		}

		internal static object k135CTkUVA3IQyRxjAI()
		{
			return gvgMWTemsn();
		}

		internal static void m8U4qxkBPCYRKpaDc5e(object P_0, object P_1, int P_2, int P_3)
		{
			((Stream)P_0).Write((byte[])P_1, P_2, P_3);
		}

		internal static void nh8dE3kjdnQ8yXdbUeo(object P_0)
		{
			((Stream)P_0).Close();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate uint fZCpUlKRPKpMqGKQ60m(IntPtr classthis, IntPtr comp, IntPtr info, [MarshalAs(UnmanagedType.U4)] uint flags, IntPtr nativeEntry, ref uint nativeSizeOfCode);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr b2OIstKXOHH35YRDCoe();

	internal struct t7vXXdK5GrfXu7jvvVc
	{
		internal bool SpoKmve9ca;

		internal byte[] Yh4Kg1GFpF;
	}

	internal class YxosTAKTGN7Kqt8bcJP
	{
		private BinaryReader eTdKnFMwyY;

		public YxosTAKTGN7Kqt8bcJP(Stream P_0)
		{
			eTdKnFMwyY = new BinaryReader(P_0);
		}

		[SpecialName]
		internal Stream nW4lBacjpc()
		{
			return eTdKnFMwyY.BaseStream;
		}

		internal byte[] VFPKIOcAMs(int P_0)
		{
			return eTdKnFMwyY.ReadBytes(P_0);
		}

		internal int i4EKQkAI6k(byte[] P_0, int P_1, int P_2)
		{
			return jeB2sfkqXET3QHdZccq(eTdKnFMwyY, P_0, P_1, P_2);
		}

		internal int v9LKA0A8IE()
		{
			return fbHLM8kkke7ojsXHkre(eTdKnFMwyY);
		}

		internal void DRBKtjJNc2()
		{
			vtKMcxkPbGkmrVZpLkQ(eTdKnFMwyY);
		}

		internal static int jeB2sfkqXET3QHdZccq(object P_0, object P_1, int P_2, int P_3)
		{
			return ((BinaryReader)P_0).Read((byte[])P_1, P_2, P_3);
		}

		internal static int fbHLM8kkke7ojsXHkre(object P_0)
		{
			return ((BinaryReader)P_0).ReadInt32();
		}

		internal static void vtKMcxkPbGkmrVZpLkQ(object P_0)
		{
			((BinaryReader)P_0).Close();
		}
	}

	[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
	private delegate IntPtr Vu9voyKzIV1mfsKhfwi(IntPtr hModule, string lpName, uint lpType);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr FqS0dvSJK6ePXeTG1bL(IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int J7iJjxSNskdwV14knQI(IntPtr hProcess, IntPtr lpBaseAddress, [In][Out] byte[] buffer, uint size, out IntPtr lpNumberOfBytesWritten);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int SrSO8OSZTwWGJE9lEIZ(IntPtr lpAddress, int dwSize, int flNewProtect, ref int lpflOldProtect);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate IntPtr S67KqhSu2OrRsc5qiKT(uint dwDesiredAccess, int bInheritHandle, uint dwProcessId);

	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate int ASTtUlSieMBZmvsyawy(IntPtr ptr);

	[Flags]
	private enum uqdAO7S86OKgqHhxBwF
	{

	}

	private static bool GIVKidKIPy;

	internal static Assembly eQfK8tWaO2;

	private static uint[] ot5KM0KefF;

	private static bool ifhKKMBWks;

	private static bool UilKSc4OKW;

	internal static RSACryptoServiceProvider kf6KLpqObS;

	private static Dictionary<int, int> aG5KGPTqZi;

	private static object km4Kp1ADCm;

	private static int qjEKUseKxX;

	private static object ppxKB2pMdZ;

	private static List<string> gBgKjuWsrv;

	private static List<int> FI2KYUtogI;

	private static byte[] CNLKfRSje4;

	private static byte[] oHBK3gufGH;

	private static IntPtr MtkKrmi204;

	private static IntPtr PgnK09sQ6Z;

	private static object e5yKopvg40;

	private static int[] miyKqTlyuG;

	private static int pLXKk7C4V1;

	private static bool BXnKPLLDZi;

	private static SortedList P0uKVXbrBY;

	private static int nDOKexoPyX;

	private static long YliKw7jh7r;

	internal static fZCpUlKRPKpMqGKQ60m CaVKWR3mJi;

	internal static fZCpUlKRPKpMqGKQ60m NhbKDCx99n;

	private static long l5RKdO78hi;

	private static int SN1KEGxcYH;

	private static bool PsGKCwWdrK;

	private static bool FnuKy8WvCJ;

	private static int hFIKxX505u;

	private static IntPtr zRUKhBuX0r;

	[irnBR3K6uiVHlTPuAfe(typeof(irnBR3K6uiVHlTPuAfe.DkUfxvK2f3S3Z2hYl3w<object>[]))]
	private static bool XsvKFJDY5i;

	internal static Hashtable rQRKbpQGNC;

	private static Vu9voyKzIV1mfsKhfwi nUIKcb1MHu;

	private static FqS0dvSJK6ePXeTG1bL wETK7Wdd6G;

	private static J7iJjxSNskdwV14knQI AS5KvZHlQb;

	private static SrSO8OSZTwWGJE9lEIZ lwCK9lykNd;

	private static S67KqhSu2OrRsc5qiKT rXxKsoUyq8;

	private static ASTtUlSieMBZmvsyawy C87KaYc30O;

	private static IntPtr yvEKlf8o3m;

	static jrtxoAM3Ka8sl6FpDcw()
	{
		GIVKidKIPy = false;
		eQfK8tWaO2 = typeof(jrtxoAM3Ka8sl6FpDcw).Assembly;
		ot5KM0KefF = new uint[64]
		{
			3614090360u, 3905402710u, 606105819u, 3250441966u, 4118548399u, 1200080426u, 2821735955u, 4249261313u, 1770035416u, 2336552879u,
			4294925233u, 2304563134u, 1804603682u, 4254626195u, 2792965006u, 1236535329u, 4129170786u, 3225465664u, 643717713u, 3921069994u,
			3593408605u, 38016083u, 3634488961u, 3889429448u, 568446438u, 3275163606u, 4107603335u, 1163531501u, 2850285829u, 4243563512u,
			1735328473u, 2368359562u, 4294588738u, 2272392833u, 1839030562u, 4259657740u, 2763975236u, 1272893353u, 4139469664u, 3200236656u,
			681279174u, 3936430074u, 3572445317u, 76029189u, 3654602809u, 3873151461u, 530742520u, 3299628645u, 4096336452u, 1126891415u,
			2878612391u, 4237533241u, 1700485571u, 2399980690u, 4293915773u, 2240044497u, 1873313359u, 4264355552u, 2734768916u, 1309151649u,
			4149444226u, 3174756917u, 718787259u, 3951481745u
		};
		ifhKKMBWks = false;
		UilKSc4OKW = false;
		kf6KLpqObS = null;
		aG5KGPTqZi = null;
		km4Kp1ADCm = new object();
		qjEKUseKxX = 0;
		ppxKB2pMdZ = new object();
		gBgKjuWsrv = null;
		FI2KYUtogI = null;
		CNLKfRSje4 = new byte[0];
		oHBK3gufGH = new byte[0];
		MtkKrmi204 = IntPtr.Zero;
		PgnK09sQ6Z = IntPtr.Zero;
		e5yKopvg40 = new string[0];
		miyKqTlyuG = new int[0];
		pLXKk7C4V1 = 1;
		BXnKPLLDZi = false;
		P0uKVXbrBY = new SortedList();
		nDOKexoPyX = 0;
		YliKw7jh7r = 0L;
		CaVKWR3mJi = null;
		NhbKDCx99n = null;
		l5RKdO78hi = 0L;
		SN1KEGxcYH = 0;
		PsGKCwWdrK = false;
		FnuKy8WvCJ = false;
		hFIKxX505u = 0;
		zRUKhBuX0r = IntPtr.Zero;
		XsvKFJDY5i = false;
		rQRKbpQGNC = new Hashtable();
		nUIKcb1MHu = null;
		wETK7Wdd6G = null;
		AS5KvZHlQb = null;
		lwCK9lykNd = null;
		rXxKsoUyq8 = null;
		C87KaYc30O = null;
		yvEKlf8o3m = IntPtr.Zero;
		try
		{
			YTj3H4qdBo4jdUaNRyU(true);
		}
		catch
		{
		}
	}

	private void ylYP88ruEm()
	{
	}

	internal static byte[] X2QM0ShfxB(byte[] P_0)
	{
		uint[] array = new uint[16];
		uint num = (uint)((448 - P_0.Length * 8 % 512 + 512) % 512);
		if (num == 0)
		{
			num = 512u;
		}
		uint num2 = (uint)(P_0.Length + num / 8 + 8);
		ulong num3 = (ulong)P_0.Length * 8uL;
		byte[] array2 = new byte[num2];
		for (int i = 0; i < P_0.Length; i++)
		{
			array2[i] = P_0[i];
		}
		array2[P_0.Length] |= 128;
		for (int num4 = 8; num4 > 0; num4--)
		{
			array2[num2 - num4] = (byte)((num3 >> (8 - num4) * 8) & 0xFF);
		}
		uint num5 = (uint)(array2.Length * 8) / 32u;
		uint num6 = 1732584193u;
		uint num7 = 4023233417u;
		uint num8 = 2562383102u;
		uint num9 = 271733878u;
		for (uint num10 = 0u; num10 < num5 / 16; num10++)
		{
			uint num11 = num10 << 6;
			for (uint num12 = 0u; num12 < 61; num12 += 4)
			{
				array[num12 >> 2] = (uint)((array2[num11 + (num12 + 3)] << 24) | (array2[num11 + (num12 + 2)] << 16) | (array2[num11 + (num12 + 1)] << 8) | array2[num11 + num12]);
			}
			uint num13 = num6;
			uint num14 = num7;
			uint num15 = num8;
			uint num16 = num9;
			cfYMo1lUaB(ref num6, num7, num8, num9, 0u, 7, 1u, array);
			cfYMo1lUaB(ref num9, num6, num7, num8, 1u, 12, 2u, array);
			cfYMo1lUaB(ref num8, num9, num6, num7, 2u, 17, 3u, array);
			cfYMo1lUaB(ref num7, num8, num9, num6, 3u, 22, 4u, array);
			cfYMo1lUaB(ref num6, num7, num8, num9, 4u, 7, 5u, array);
			cfYMo1lUaB(ref num9, num6, num7, num8, 5u, 12, 6u, array);
			cfYMo1lUaB(ref num8, num9, num6, num7, 6u, 17, 7u, array);
			cfYMo1lUaB(ref num7, num8, num9, num6, 7u, 22, 8u, array);
			cfYMo1lUaB(ref num6, num7, num8, num9, 8u, 7, 9u, array);
			cfYMo1lUaB(ref num9, num6, num7, num8, 9u, 12, 10u, array);
			cfYMo1lUaB(ref num8, num9, num6, num7, 10u, 17, 11u, array);
			cfYMo1lUaB(ref num7, num8, num9, num6, 11u, 22, 12u, array);
			cfYMo1lUaB(ref num6, num7, num8, num9, 12u, 7, 13u, array);
			cfYMo1lUaB(ref num9, num6, num7, num8, 13u, 12, 14u, array);
			cfYMo1lUaB(ref num8, num9, num6, num7, 14u, 17, 15u, array);
			cfYMo1lUaB(ref num7, num8, num9, num6, 15u, 22, 16u, array);
			gYQMqnycTv(ref num6, num7, num8, num9, 1u, 5, 17u, array);
			gYQMqnycTv(ref num9, num6, num7, num8, 6u, 9, 18u, array);
			gYQMqnycTv(ref num8, num9, num6, num7, 11u, 14, 19u, array);
			gYQMqnycTv(ref num7, num8, num9, num6, 0u, 20, 20u, array);
			gYQMqnycTv(ref num6, num7, num8, num9, 5u, 5, 21u, array);
			gYQMqnycTv(ref num9, num6, num7, num8, 10u, 9, 22u, array);
			gYQMqnycTv(ref num8, num9, num6, num7, 15u, 14, 23u, array);
			gYQMqnycTv(ref num7, num8, num9, num6, 4u, 20, 24u, array);
			gYQMqnycTv(ref num6, num7, num8, num9, 9u, 5, 25u, array);
			gYQMqnycTv(ref num9, num6, num7, num8, 14u, 9, 26u, array);
			gYQMqnycTv(ref num8, num9, num6, num7, 3u, 14, 27u, array);
			gYQMqnycTv(ref num7, num8, num9, num6, 8u, 20, 28u, array);
			gYQMqnycTv(ref num6, num7, num8, num9, 13u, 5, 29u, array);
			gYQMqnycTv(ref num9, num6, num7, num8, 2u, 9, 30u, array);
			gYQMqnycTv(ref num8, num9, num6, num7, 7u, 14, 31u, array);
			gYQMqnycTv(ref num7, num8, num9, num6, 12u, 20, 32u, array);
			T2EMkLARM7(ref num6, num7, num8, num9, 5u, 4, 33u, array);
			T2EMkLARM7(ref num9, num6, num7, num8, 8u, 11, 34u, array);
			T2EMkLARM7(ref num8, num9, num6, num7, 11u, 16, 35u, array);
			T2EMkLARM7(ref num7, num8, num9, num6, 14u, 23, 36u, array);
			T2EMkLARM7(ref num6, num7, num8, num9, 1u, 4, 37u, array);
			T2EMkLARM7(ref num9, num6, num7, num8, 4u, 11, 38u, array);
			T2EMkLARM7(ref num8, num9, num6, num7, 7u, 16, 39u, array);
			T2EMkLARM7(ref num7, num8, num9, num6, 10u, 23, 40u, array);
			T2EMkLARM7(ref num6, num7, num8, num9, 13u, 4, 41u, array);
			T2EMkLARM7(ref num9, num6, num7, num8, 0u, 11, 42u, array);
			T2EMkLARM7(ref num8, num9, num6, num7, 3u, 16, 43u, array);
			T2EMkLARM7(ref num7, num8, num9, num6, 6u, 23, 44u, array);
			T2EMkLARM7(ref num6, num7, num8, num9, 9u, 4, 45u, array);
			T2EMkLARM7(ref num9, num6, num7, num8, 12u, 11, 46u, array);
			T2EMkLARM7(ref num8, num9, num6, num7, 15u, 16, 47u, array);
			T2EMkLARM7(ref num7, num8, num9, num6, 2u, 23, 48u, array);
			LCCMPowLVf(ref num6, num7, num8, num9, 0u, 6, 49u, array);
			LCCMPowLVf(ref num9, num6, num7, num8, 7u, 10, 50u, array);
			LCCMPowLVf(ref num8, num9, num6, num7, 14u, 15, 51u, array);
			LCCMPowLVf(ref num7, num8, num9, num6, 5u, 21, 52u, array);
			LCCMPowLVf(ref num6, num7, num8, num9, 12u, 6, 53u, array);
			LCCMPowLVf(ref num9, num6, num7, num8, 3u, 10, 54u, array);
			LCCMPowLVf(ref num8, num9, num6, num7, 10u, 15, 55u, array);
			LCCMPowLVf(ref num7, num8, num9, num6, 1u, 21, 56u, array);
			LCCMPowLVf(ref num6, num7, num8, num9, 8u, 6, 57u, array);
			LCCMPowLVf(ref num9, num6, num7, num8, 15u, 10, 58u, array);
			LCCMPowLVf(ref num8, num9, num6, num7, 6u, 15, 59u, array);
			LCCMPowLVf(ref num7, num8, num9, num6, 13u, 21, 60u, array);
			LCCMPowLVf(ref num6, num7, num8, num9, 4u, 6, 61u, array);
			LCCMPowLVf(ref num9, num6, num7, num8, 11u, 10, 62u, array);
			LCCMPowLVf(ref num8, num9, num6, num7, 2u, 15, 63u, array);
			LCCMPowLVf(ref num7, num8, num9, num6, 9u, 21, 64u, array);
			num6 += num13;
			num7 += num14;
			num8 += num15;
			num9 += num16;
		}
		byte[] array3 = new byte[16];
		Array.Copy(BitConverter.GetBytes(num6), 0, array3, 0, 4);
		Array.Copy(BitConverter.GetBytes(num7), 0, array3, 4, 4);
		Array.Copy(BitConverter.GetBytes(num8), 0, array3, 8, 4);
		Array.Copy(BitConverter.GetBytes(num9), 0, array3, 12, 4);
		return array3;
	}

	private static void cfYMo1lUaB(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + iHRbtGqEOLIeYRm6cca(P_0 + ((P_1 & P_2) | (~P_1 & P_3)) + P_7[P_4] + ot5KM0KefF[P_6 - 1], P_5);
	}

	private static void gYQMqnycTv(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + m4CMV21PTs(P_0 + ((P_1 & P_3) | (P_2 & ~P_3)) + P_7[P_4] + ot5KM0KefF[P_6 - 1], P_5);
	}

	private static void T2EMkLARM7(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + m4CMV21PTs(P_0 + (P_1 ^ P_2 ^ P_3) + P_7[P_4] + ot5KM0KefF[P_6 - 1], P_5);
	}

	private static void LCCMPowLVf(ref uint P_0, uint P_1, uint P_2, uint P_3, uint P_4, ushort P_5, uint P_6, uint[] P_7)
	{
		P_0 = P_1 + iHRbtGqEOLIeYRm6cca(P_0 + (P_2 ^ (P_1 | ~P_3)) + P_7[P_4] + ot5KM0KefF[P_6 - 1], P_5);
	}

	private static uint m4CMV21PTs(uint P_0, ushort P_1)
	{
		return (P_0 >> 32 - P_1) | (P_0 << (int)P_1);
	}

	internal static bool zjjMemJRHv()
	{
		if (!ifhKKMBWks)
		{
			BOIMDgHcNA();
			ifhKKMBWks = true;
		}
		return UilKSc4OKW;
	}

	internal jrtxoAM3Ka8sl6FpDcw()
	{
	}

	private void PmFMwYW40O(byte[] P_0, byte[] P_1, byte[] P_2)
	{
		int num = P_2.Length % 4;
		int num2 = P_2.Length / 4;
		byte[] array = new byte[P_2.Length];
		int num3 = P_0.Length / 4;
		uint num4 = 0u;
		uint num5 = 0u;
		uint num6 = 0u;
		if (num > 0)
		{
			num2++;
		}
		uint num7 = 0u;
		for (int i = 0; i < num2; i++)
		{
			int num8 = i % num3;
			int num9 = i * 4;
			num7 = (uint)(num8 * 4);
			num5 = (uint)((P_0[num7 + 3] << 24) | (P_0[num7 + 2] << 16) | (P_0[num7 + 1] << 8) | P_0[num7]);
			uint num10 = 255u;
			int num11 = 0;
			if (i == num2 - 1 && num > 0)
			{
				num6 = 0u;
				num4 += num5;
				for (int j = 0; j < num; j++)
				{
					if (j > 0)
					{
						num6 <<= 8;
					}
					num6 |= P_2[^(1 + j)];
				}
			}
			else
			{
				num4 += num5;
				num7 = (uint)num9;
				num6 = (uint)((P_2[num7 + 3] << 24) | (P_2[num7 + 2] << 16) | (P_2[num7 + 1] << 8) | P_2[num7]);
			}
			uint num12 = num4;
			num4 = 0u;
			num4 = num12 + LLMMhSs43j(num12);
			if (i == num2 - 1 && num > 0)
			{
				uint num13 = num4 ^ num6;
				for (int k = 0; k < num; k++)
				{
					if (k > 0)
					{
						num10 <<= 8;
						num11 += 8;
					}
					array[num9 + k] = (byte)((num13 & num10) >> num11);
				}
			}
			else
			{
				uint num14 = num4 ^ num6;
				array[num9] = (byte)(num14 & 0xFF);
				array[num9 + 1] = (byte)((num14 & 0xFF00) >> 8);
				array[num9 + 2] = (byte)((num14 & 0xFF0000) >> 16);
				array[num9 + 3] = (byte)((num14 & 0xFF000000u) >> 24);
			}
		}
		CNLKfRSje4 = array;
	}

	internal static SymmetricAlgorithm gvgMWTemsn()
	{
		SymmetricAlgorithm symmetricAlgorithm = null;
		if (zjjMemJRHv())
		{
			return new AesCryptoServiceProvider();
		}
		try
		{
			return new RijndaelManaged();
		}
		catch
		{
			try
			{
				return (SymmetricAlgorithm)EipP8lqyICXGJm6ssHE(FlC9scqCRatPqFwZC33("System.Core, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider"));
			}
			catch
			{
				return (SymmetricAlgorithm)Activator.CreateInstance("System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089", "System.Security.Cryptography.AesCryptoServiceProvider").Unwrap();
			}
		}
	}

	internal static void BOIMDgHcNA()
	{
		try
		{
			new MD5CryptoServiceProvider();
		}
		catch
		{
			UilKSc4OKW = true;
			return;
		}
		try
		{
			UilKSc4OKW = CryptoConfig.AllowOnlyFipsAlgorithms;
		}
		catch
		{
		}
	}

	internal static byte[] wIYMdy2BRF(byte[] P_0)
	{
		if (!zjjMemJRHv())
		{
			return new MD5CryptoServiceProvider().ComputeHash(P_0);
		}
		return X2QM0ShfxB(P_0);
	}

	internal static void XMHMEgY74r(HashAlgorithm P_0, Stream P_1, uint P_2, byte[] P_3)
	{
		while (P_2 != 0)
		{
			int num = ((P_2 > (uint)P_3.Length) ? P_3.Length : ((int)P_2));
			P_1.Read(P_3, 0, num);
			kxAomxqx59gB99AAMHe(P_0, P_3, 0, num);
			P_2 -= (uint)num;
		}
	}

	internal static void P0rMC0O1mv(HashAlgorithm P_0, byte[] P_1, int P_2, int P_3)
	{
		P_0.TransformBlock(P_1, P_2, P_3, P_1, P_2);
	}

	internal static uint LpvMyUjarK(uint P_0, int P_1, long P_2, BinaryReader P_3)
	{
		for (int i = 0; i < P_1; i++)
		{
			((Stream)WbGNbCqh11xE2ktJJSL(P_3)).Position = P_2 + (i * 40 + 8);
			uint num = zR9U00qFjiAQbuWypmj(P_3);
			uint num2 = zR9U00qFjiAQbuWypmj(P_3);
			zR9U00qFjiAQbuWypmj(P_3);
			uint num3 = P_3.ReadUInt32();
			if (num2 <= P_0 && P_0 < num2 + num)
			{
				return num3 + P_0 - num2;
			}
		}
		return 0u;
	}

	public static void A7VMx0vqa9(RuntimeTypeHandle P_0)
	{
		try
		{
			Type type = pa1QnrqbVyfGhCyQVyL(P_0);
			if (aG5KGPTqZi == null)
			{
				lock (km4Kp1ADCm)
				{
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					BinaryReader binaryReader = new BinaryReader(typeof(jrtxoAM3Ka8sl6FpDcw).Assembly.GetManifestResourceStream("TSDtqZpgiMowgHfxeg.3eiN9lURqfWtmNGKZe"));
					binaryReader.BaseStream.Position = 0L;
					byte[] array = binaryReader.ReadBytes((int)((Stream)WbGNbCqh11xE2ktJJSL(binaryReader)).Length);
					binaryReader.Close();
					if (array.Length != 0)
					{
						int num = array.Length % 4;
						int num2 = array.Length / 4;
						byte[] array2 = new byte[array.Length];
						uint num3 = 0u;
						uint num4 = 0u;
						if (num > 0)
						{
							num2++;
						}
						uint num5 = 0u;
						for (int i = 0; i < num2; i++)
						{
							int num6 = i * 4;
							uint num7 = 255u;
							int num8 = 0;
							if (i == num2 - 1 && num > 0)
							{
								num4 = 0u;
								for (int j = 0; j < num; j++)
								{
									if (j > 0)
									{
										num4 <<= 8;
									}
									num4 |= array[^(1 + j)];
								}
							}
							else
							{
								num5 = (uint)num6;
								num4 = (uint)((array[num5 + 3] << 24) | (array[num5 + 2] << 16) | (array[num5 + 1] << 8) | array[num5]);
							}
							num3 = num3;
							num3 += MR3Mb4In5p(num3);
							if (i == num2 - 1 && num > 0)
							{
								uint num9 = num3 ^ num4;
								for (int k = 0; k < num; k++)
								{
									if (k > 0)
									{
										num7 <<= 8;
										num8 += 8;
									}
									array2[num6 + k] = (byte)((num9 & num7) >> num8);
								}
							}
							else
							{
								uint num10 = num3 ^ num4;
								array2[num6] = (byte)(num10 & 0xFF);
								array2[num6 + 1] = (byte)((num10 & 0xFF00) >> 8);
								array2[num6 + 2] = (byte)((num10 & 0xFF0000) >> 16);
								array2[num6 + 3] = (byte)((num10 & 0xFF000000u) >> 24);
							}
						}
						array = array2;
						array2 = null;
						int num11 = array.Length / 8;
						YxosTAKTGN7Kqt8bcJP yxosTAKTGN7Kqt8bcJP = new YxosTAKTGN7Kqt8bcJP(new MemoryStream(array));
						for (int l = 0; l < num11; l++)
						{
							int key = yxosTAKTGN7Kqt8bcJP.v9LKA0A8IE();
							int value = mdtNlTqcLEsXcpvtVeS(yxosTAKTGN7Kqt8bcJP);
							dictionary.Add(key, value);
						}
						yxosTAKTGN7Kqt8bcJP.DRBKtjJNc2();
					}
					aG5KGPTqZi = dictionary;
				}
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetField);
			for (int m = 0; m < fields.Length; m++)
			{
				try
				{
					FieldInfo fieldInfo = fields[m];
					int key2 = nBtlXKq7q3QNLZEa965(fieldInfo);
					int num12 = aG5KGPTqZi[key2];
					bool flag = (num12 & 0x40000000) > 0;
					num12 &= 0x3FFFFFFF;
					MethodInfo methodInfo = (MethodInfo)typeof(jrtxoAM3Ka8sl6FpDcw).Module.ResolveMethod(num12, type.GetGenericArguments(), new Type[0]);
					if (r1pDnNqvypBdTbDB6DA(methodInfo))
					{
						VRiJePq9fAX3HUEH4qG(fieldInfo, null, Delegate.CreateDelegate(fieldInfo.FieldType, methodInfo));
						continue;
					}
					ParameterInfo[] parameters = methodInfo.GetParameters();
					int num13 = parameters.Length + 1;
					Type[] array3 = new Type[num13];
					if (CpA41gqsFwGH9cAP0PT(methodInfo).IsValueType)
					{
						array3[0] = methodInfo.DeclaringType.MakeByRefType();
					}
					else
					{
						array3[0] = typeof(object);
					}
					for (int n = 0; n < parameters.Length; n++)
					{
						array3[n + 1] = RIy7F7qa2GE5eiV52kl(parameters[n]);
					}
					DynamicMethod dynamicMethod = new DynamicMethod(string.Empty, methodInfo.ReturnType, array3, type, skipVisibility: true);
					ILGenerator iLGenerator = (ILGenerator)xcYK7CqlfsYTABBpN2R(dynamicMethod);
					for (int num14 = 0; num14 < num13; num14++)
					{
						switch (num14)
						{
						case 0:
							iLGenerator.Emit(OpCodes.Ldarg_0);
							break;
						case 1:
							iLGenerator.Emit(OpCodes.Ldarg_1);
							break;
						case 2:
							UEymKuqHV73Z8PiSxmV(iLGenerator, OpCodes.Ldarg_2);
							break;
						case 3:
							UEymKuqHV73Z8PiSxmV(iLGenerator, OpCodes.Ldarg_3);
							break;
						default:
							iLGenerator.Emit(OpCodes.Ldarg_S, num14);
							break;
						}
					}
					UEymKuqHV73Z8PiSxmV(iLGenerator, OpCodes.Tailcall);
					iLGenerator.Emit(flag ? OpCodes.Callvirt : OpCodes.Call, methodInfo);
					UEymKuqHV73Z8PiSxmV(iLGenerator, OpCodes.Ret);
					fieldInfo.SetValue(null, cFnIPrq65FNS27voDni(dynamicMethod, type));
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static uint LLMMhSs43j(uint P_0)
	{
		return (uint)"{11111-22222-10009-11111}".Length;
	}

	private static uint Ch0MFUhLGt(uint P_0)
	{
		return (uint)"{11111-22222-10009-11112}".Length;
	}

	private static uint MR3Mb4In5p(uint P_0)
	{
		return 0u;
	}

	internal static void VABMchanGb()
	{
		if (PCJ4Kcq2aT7DThyH4vB())
		{
			throw new Exception("Debugger Detected");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void xUiM7JYynh(Stream P_0, int P_1)
	{
		YxosTAKTGN7Kqt8bcJP yxosTAKTGN7Kqt8bcJP = new YxosTAKTGN7Kqt8bcJP(P_0);
		yxosTAKTGN7Kqt8bcJP.nW4lBacjpc().Position = 0L;
		byte[] array = yxosTAKTGN7Kqt8bcJP.VFPKIOcAMs((int)yxosTAKTGN7Kqt8bcJP.nW4lBacjpc().Length);
		yxosTAKTGN7Kqt8bcJP.DRBKtjJNc2();
		byte[] array2 = new jrtxoAM3Ka8sl6FpDcw().VRJMQUcKGq();
		byte[] array3 = new jrtxoAM3Ka8sl6FpDcw().i8lMITO01E();
		Array.Reverse((Array)array3);
		byte[] publicKeyToken = eQfK8tWaO2.GetName().GetPublicKeyToken();
		if (publicKeyToken != null && publicKeyToken.Length != 0)
		{
			array3[1] = publicKeyToken[0];
			array3[3] = publicKeyToken[1];
			array3[5] = publicKeyToken[2];
			array3[7] = publicKeyToken[3];
			array3[9] = publicKeyToken[4];
			array3[11] = publicKeyToken[5];
			array3[13] = publicKeyToken[6];
			array3[15] = publicKeyToken[7];
		}
		for (int i = 0; i < array3.Length; i++)
		{
			array2[i] ^= array3[i];
		}
		if (P_1 == -1)
		{
			SymmetricAlgorithm symmetricAlgorithm = gvgMWTemsn();
			symmetricAlgorithm.Mode = CipherMode.CBC;
			ICryptoTransform transform = symmetricAlgorithm.CreateDecryptor(array2, array3);
			Stream stream = eYPMmdSK4U();
			CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			CNLKfRSje4 = RnUMgx2RqR(stream);
			stream.Close();
			cryptoStream.Close();
			array = CNLKfRSje4;
		}
		if (eQfK8tWaO2.EntryPoint == null)
		{
			qjEKUseKxX = 80;
		}
		new jrtxoAM3Ka8sl6FpDcw().PmFMwYW40O(array2, array3, array);
	}

	internal static string pqjMvf3Ovg(string P_0)
	{
		xQoUQHqOgoicyRB22bS("{11111-22222-50001-00000}");
		byte[] array = (byte[])TG9LoBq1sTqJXySEZrT(P_0);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	private static int fo9M9pZNjH()
	{
		return 5;
	}

	private static void w6qMsEnfXg()
	{
		try
		{
			RSACryptoServiceProvider.UseMachineKeyStore = true;
		}
		catch
		{
		}
	}

	private static Delegate bsSMaJw961(IntPtr P_0, Type P_1)
	{
		return (Delegate)typeof(Marshal).GetMethod("GetDelegateForFunctionPointer", new Type[2]
		{
			pa1QnrqbVyfGhCyQVyL(typeof(IntPtr).TypeHandle),
			typeof(Type)
		}).Invoke(null, new object[2] { P_0, P_1 });
	}

	internal static object EksMlAGM5l(object P_0)
	{
		try
		{
			if (pKuxdJq4DxelPwMAh5C(((Assembly)P_0).Location))
			{
				return ((Assembly)P_0).Location;
			}
		}
		catch
		{
		}
		try
		{
			if (pKuxdJq4DxelPwMAh5C(MkrXJIqRZncaAeefBtI(((Assembly)P_0).GetName()).ToString().Replace("file:///", "")))
			{
				return crU2fhqXB20BryxIgrw(MkrXJIqRZncaAeefBtI(((Assembly)P_0).GetName()).ToString(), "file:///", "");
			}
		}
		catch
		{
		}
		try
		{
			if (File.Exists(P_0.GetType().GetProperty("Location").GetValue(P_0, new object[0])
				.ToString()))
			{
				return gbMeI4q5gGcqya3ynSp(P_0.GetType().GetProperty("Location"), P_0, new object[0]).ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	[DllImport("kernel32", EntryPoint = "LoadLibrary")]
	public static extern IntPtr x90MHAtZgt(string P_0);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress")]
	public static extern IntPtr R6kM63Ehxj(IntPtr P_0, string P_1);

	private static IntPtr cXUM2N4wEb(IntPtr P_0, string P_1, uint P_2)
	{
		if (nUIKcb1MHu == null)
		{
			nUIKcb1MHu = (Vu9voyKzIV1mfsKhfwi)SyV0jMqmaY5OkJBwJoS(R6kM63Ehxj(xTuFFuFOZ(), (string?)xQoUQHqOgoicyRB22bS("Find ") + "ResourceA"), typeof(Vu9voyKzIV1mfsKhfwi));
		}
		return vf26EBqgSS5ey6nTb0m(nUIKcb1MHu, P_0, P_1, P_2);
	}

	private static IntPtr gRkMObAkdp(IntPtr P_0, uint P_1, uint P_2, uint P_3)
	{
		if (wETK7Wdd6G == null)
		{
			wETK7Wdd6G = (FqS0dvSJK6ePXeTG1bL)Marshal.GetDelegateForFunctionPointer(R6kM63Ehxj(yuMYqKqTKHWb8X3gQYW(), (string)hOyR8JqIRVQUajgZNGN(xQoUQHqOgoicyRB22bS("Virtual "), "Alloc")), pa1QnrqbVyfGhCyQVyL(typeof(FqS0dvSJK6ePXeTG1bL).TypeHandle));
		}
		return GPuENLqQ3qKE8JrSiIS(wETK7Wdd6G, P_0, P_1, P_2, P_3);
	}

	private static int AeIM1tbHf6(IntPtr P_0, IntPtr P_1, [In][Out] byte[] P_2, uint P_3, out IntPtr P_4)
	{
		if (AS5KvZHlQb == null)
		{
			AS5KvZHlQb = (J7iJjxSNskdwV14knQI)Marshal.GetDelegateForFunctionPointer(R6kM63Ehxj(xTuFFuFOZ(), (string)eX8pSkqAav9tlyESWg0("Write ".Trim(), xQoUQHqOgoicyRB22bS("Process "), "Memory")), typeof(J7iJjxSNskdwV14knQI));
		}
		return AS5KvZHlQb(P_0, P_1, P_2, P_3, out P_4);
	}

	private static int GjiM491vQu(IntPtr P_0, int P_1, int P_2, ref int P_3)
	{
		if (lwCK9lykNd == null)
		{
			lwCK9lykNd = (SrSO8OSZTwWGJE9lEIZ)Marshal.GetDelegateForFunctionPointer(R6kM63Ehxj(xTuFFuFOZ(), (string)hOyR8JqIRVQUajgZNGN(xQoUQHqOgoicyRB22bS("Virtual "), "Protect")), typeof(SrSO8OSZTwWGJE9lEIZ));
		}
		return lwCK9lykNd(P_0, P_1, P_2, ref P_3);
	}

	private static IntPtr uEjMRIOdtI(uint P_0, int P_1, uint P_2)
	{
		if (rXxKsoUyq8 == null)
		{
			rXxKsoUyq8 = (S67KqhSu2OrRsc5qiKT)SyV0jMqmaY5OkJBwJoS(R6kM63Ehxj(xTuFFuFOZ(), "Open ".Trim() + "Process"), pa1QnrqbVyfGhCyQVyL(typeof(S67KqhSu2OrRsc5qiKT).TypeHandle));
		}
		return rXxKsoUyq8(P_0, P_1, P_2);
	}

	private static int fJRMXCqN0d(IntPtr P_0)
	{
		if (C87KaYc30O == null)
		{
			C87KaYc30O = (ASTtUlSieMBZmvsyawy)SyV0jMqmaY5OkJBwJoS(R6kM63Ehxj(xTuFFuFOZ(), "Close ".Trim() + "Handle"), typeof(ASTtUlSieMBZmvsyawy));
		}
		return C87KaYc30O(P_0);
	}

	[SpecialName]
	private static IntPtr xTuFFuFOZ()
	{
		if (yvEKlf8o3m == IntPtr.Zero)
		{
			yvEKlf8o3m = x90MHAtZgt((string)hOyR8JqIRVQUajgZNGN(xQoUQHqOgoicyRB22bS("kernel "), "32.dll"));
		}
		return yvEKlf8o3m;
	}

	private static byte[] HOTM5Gb1J8(string P_0)
	{
		using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		int num = 0;
		int num2 = (int)fileStream.Length;
		byte[] array = new byte[num2];
		while (num2 > 0)
		{
			int num3 = WWr12QqtugReLIEYyFt(fileStream, array, num, num2);
			num += num3;
			num2 -= num3;
		}
		return array;
	}

	internal static Stream eYPMmdSK4U()
	{
		return new MemoryStream();
	}

	internal static byte[] RnUMgx2RqR(Stream P_0)
	{
		return ((MemoryStream)P_0).ToArray();
	}

	private static byte[] rUiMTbG5uK(byte[] P_0)
	{
		Stream stream = eYPMmdSK4U();
		SymmetricAlgorithm symmetricAlgorithm = gvgMWTemsn();
		byte[] array = new byte[32];
		TV3ACkqnQSkiGVSLnLD(array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		symmetricAlgorithm.Key = array;
		symmetricAlgorithm.IV = new byte[16]
		{
			117, 254, 41, 121, 65, 52, 9, 43, 221, 154,
			12, 54, 68, 241, 68, 66
		};
		CryptoStream cryptoStream = new CryptoStream(stream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(P_0, 0, P_0.Length);
		cryptoStream.Close();
		byte[] result = RnUMgx2RqR(stream);
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		return result;
	}

	private byte[] i8lMITO01E()
	{
		_ = "{11111-22222-10001-00001}".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] VRJMQUcKGq()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-10001-00002}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] DVuMALt6LK()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-20001-00001}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] BtjMt2BQ6i()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-20001-00002}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] Bx0MnTKYra()
	{
		_ = "{11111-22222-30001-00001}".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	private byte[] zQdMzcjB6I()
	{
		_ = "{11111-22222-30001-00002}".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] GLEKJnNeKA()
	{
		_ = "{11111-22222-40001-00001}".Length;
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] QdnKNBUuHW()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-40001-00002}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] msIKZuCCx1()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-50001-00001}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal byte[] O6hKuvU0YA()
	{
		V4uht3qz5JrRm03u3mW("{11111-22222-50001-00002}");
		_ = 0;
		return new byte[2] { 1, 2 };
	}

	internal static void YTj3H4qdBo4jdUaNRyU(bool P_0)
	{
		RSACryptoServiceProvider.UseMachineKeyStore = P_0;
	}

	internal static uint iHRbtGqEOLIeYRm6cca(uint P_0, ushort P_1)
	{
		return m4CMV21PTs(P_0, P_1);
	}

	internal static object FlC9scqCRatPqFwZC33(object P_0, object P_1)
	{
		return Activator.CreateInstance((string)P_0, (string)P_1);
	}

	internal static object EipP8lqyICXGJm6ssHE(object P_0)
	{
		return ((ObjectHandle)P_0).Unwrap();
	}

	internal static void kxAomxqx59gB99AAMHe(object P_0, object P_1, int P_2, int P_3)
	{
		P0rMC0O1mv((HashAlgorithm)P_0, (byte[])P_1, P_2, P_3);
	}

	internal static object WbGNbCqh11xE2ktJJSL(object P_0)
	{
		return ((BinaryReader)P_0).BaseStream;
	}

	internal static uint zR9U00qFjiAQbuWypmj(object P_0)
	{
		return ((BinaryReader)P_0).ReadUInt32();
	}

	internal static Type pa1QnrqbVyfGhCyQVyL(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static int mdtNlTqcLEsXcpvtVeS(object P_0)
	{
		return ((YxosTAKTGN7Kqt8bcJP)P_0).v9LKA0A8IE();
	}

	internal static int nBtlXKq7q3QNLZEa965(object P_0)
	{
		return ((MemberInfo)P_0).MetadataToken;
	}

	internal static bool r1pDnNqvypBdTbDB6DA(object P_0)
	{
		return ((MethodBase)P_0).IsStatic;
	}

	internal static void VRiJePq9fAX3HUEH4qG(object P_0, object P_1, object P_2)
	{
		((FieldInfo)P_0).SetValue(P_1, P_2);
	}

	internal static Type CpA41gqsFwGH9cAP0PT(object P_0)
	{
		return ((MemberInfo)P_0).DeclaringType;
	}

	internal static Type RIy7F7qa2GE5eiV52kl(object P_0)
	{
		return ((ParameterInfo)P_0).ParameterType;
	}

	internal static object xcYK7CqlfsYTABBpN2R(object P_0)
	{
		return ((DynamicMethod)P_0).GetILGenerator();
	}

	internal static void UEymKuqHV73Z8PiSxmV(object P_0, OpCode P_1)
	{
		((ILGenerator)P_0).Emit(P_1);
	}

	internal static object cFnIPrq65FNS27voDni(object P_0, Type P_1)
	{
		return ((DynamicMethod)P_0).CreateDelegate(P_1);
	}

	internal static bool PCJ4Kcq2aT7DThyH4vB()
	{
		return Debugger.IsAttached;
	}

	internal static object xQoUQHqOgoicyRB22bS(object P_0)
	{
		return ((string)P_0).Trim();
	}

	internal static object TG9LoBq1sTqJXySEZrT(object P_0)
	{
		return Convert.FromBase64String((string)P_0);
	}

	internal static bool pKuxdJq4DxelPwMAh5C(object P_0)
	{
		return File.Exists((string?)P_0);
	}

	internal static object MkrXJIqRZncaAeefBtI(object P_0)
	{
		return ((AssemblyName)P_0).CodeBase;
	}

	internal static object crU2fhqXB20BryxIgrw(object P_0, object P_1, object P_2)
	{
		return ((string)P_0).Replace((string)P_1, (string?)P_2);
	}

	internal static object gbMeI4q5gGcqya3ynSp(object P_0, object P_1, object P_2)
	{
		return ((PropertyInfo)P_0).GetValue(P_1, (object?[]?)P_2);
	}

	internal static object SyV0jMqmaY5OkJBwJoS(IntPtr P_0, Type P_1)
	{
		return Marshal.GetDelegateForFunctionPointer(P_0, P_1);
	}

	internal static IntPtr vf26EBqgSS5ey6nTb0m(object P_0, IntPtr hModule, object P_2, uint lpType)
	{
		return P_0(hModule, (string)P_2, lpType);
	}

	internal static IntPtr yuMYqKqTKHWb8X3gQYW()
	{
		return xTuFFuFOZ();
	}

	internal static object hOyR8JqIRVQUajgZNGN(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static IntPtr GPuENLqQ3qKE8JrSiIS(object P_0, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect)
	{
		return P_0(lpAddress, dwSize, flAllocationType, flProtect);
	}

	internal static object eX8pSkqAav9tlyESWg0(object P_0, object P_1, object P_2)
	{
		return (string?)P_0 + (string?)P_1 + (string?)P_2;
	}

	internal static int WWr12QqtugReLIEYyFt(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Stream)P_0).Read((byte[])P_1, P_2, P_3);
	}

	internal static void TV3ACkqnQSkiGVSLnLD(object P_0, RuntimeFieldHandle P_1)
	{
		RuntimeHelpers.InitializeArray((Array)P_0, P_1);
	}

	internal static int V4uht3qz5JrRm03u3mW(object P_0)
	{
		return ((string)P_0).Length;
	}
}
