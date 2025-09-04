using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Si44GQZjOZUo8y5CaTo;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public static class HeavensGate
{
	private delegate ulong cSZFCr8dxwvqsyPhTgI(IntPtr func, IntPtr parameters);

	public static bool operational;

	private static ulong lEnZi3jncH;

	private static ulong hn8Z80VDdW;

	private static ulong mjVZM6PRQ9;

	private static ulong QA1ZKnyFQV;

	private static IntPtr iZjZSdE8E6;

	private static ulong dM9ZLOXffn;

	private static ulong F4WZGZ6uWT;

	private static uint mFXZpUunRq;

	private static byte[] wQrZUp3XXI;

	private static HeavensGate Nf5SrkpOyrGY8NETXUP;

	private static IntPtr KuPNQBMHF4(ulong[] P_0)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(P_0.Length * 8);
		int num = 0;
		int num2 = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_99ce07bc493449f0b310f60ae7f79e04 != 0)
		{
			num2 = 0;
		}
		while (true)
		{
			switch (num2)
			{
			default:
				if (num >= P_0.Length)
				{
					return intPtr;
				}
				goto case 1;
			case 1:
			{
				byte[] array = (byte[])Xo9u29pRF9DulxtkXoV(P_0[num]);
				Marshal.Copy(array, 0, W2l2RHpXPgw7mUSWiqt(intPtr, num * 8), array.Length);
				num++;
				num2 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27a6a3fb0bf64e18ad26214cc5bd5cbf == 0)
				{
					num2 = 1;
				}
				break;
			}
			}
		}
	}

	private static ulong oBHNANqs4M(byte[] P_0, ulong[] P_1)
	{
		ulong result = ulong.MaxValue;
		if (P_0 != null)
		{
			int num = 1;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 == 0)
			{
				num = 1;
			}
			IntPtr intPtr = default(IntPtr);
			IntPtr intPtr2 = default(IntPtr);
			int num2 = default(int);
			while (true)
			{
				switch (num)
				{
				case 5:
					Marshal.FreeHGlobal(intPtr);
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6d42ef378ba34dae959fbb44b007a68f == 0)
					{
						num = 0;
					}
					continue;
				case 1:
					break;
				default:
					if (fbk7t0pgaMRgZKdGpZh(intPtr2, IntPtr.Zero))
					{
						Marshal.FreeHGlobal(intPtr2);
						num = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a == 0)
						{
							num = 2;
						}
						continue;
					}
					goto case 2;
				case 4:
				{
					Marshal.Copy(P_0, 0, intPtr + wQrZUp3XXI.Length, P_0.Length);
					if (!eZ256sZBphwC8Vs8tIx.qKFZrioaOd(intPtr, (UIntPtr)(ulong)num2, mFXZpUunRq, out var _))
					{
						throw new Exception("Couldnt set the shellcode memory as PAGE_EXECUTE_READWRITE!");
					}
					cSZFCr8dxwvqsyPhTgI delegateForFunctionPointer = Marshal.GetDelegateForFunctionPointer<cSZFCr8dxwvqsyPhTgI>(intPtr);
					intPtr2 = IntPtr.Zero;
					if (P_1 != null && P_1.Length != 0)
					{
						intPtr2 = KuPNQBMHF4(P_1);
					}
					result = k83vDDpmPPO6VmKHcUZ(delegateForFunctionPointer, W2l2RHpXPgw7mUSWiqt(intPtr, wQrZUp3XXI.Length), intPtr2);
					num = 5;
					continue;
				}
				case 3:
				{
					intPtr = Marshal.AllocHGlobal(num2);
					y58NESp5RRnnZJ0Jwhc(wQrZUp3XXI, 0, intPtr, wQrZUp3XXI.Length);
					int num3 = 4;
					num = num3;
					continue;
				}
				case 2:
					return result;
				}
				if (P_0.Length == 0)
				{
					break;
				}
				num2 = wQrZUp3XXI.Length + P_0.Length;
				num = 3;
			}
		}
		return result;
	}

	public static ulong Execute64(ulong Function, params ulong[] pFunctionParameters)
	{
		if (operational)
		{
			int num = pFunctionParameters.Length;
			int num2 = 5;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_94a30ecfe108445793116c16689f40cf != 0)
			{
				num2 = 18;
			}
			List<byte> list = default(List<byte>);
			int num5 = default(int);
			byte[] array4 = default(byte[]);
			byte[] array = default(byte[]);
			int num7 = default(int);
			byte[] collection = default(byte[]);
			byte[] array3 = default(byte[]);
			int num6 = default(int);
			while (true)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 3:
					list.AddRange(new byte[15]
					{
						72, 139, 14, 72, 139, 86, 8, 76, 139, 70,
						16, 76, 139, 78, 24
					});
					num2 = 12;
					continue;
				case 13:
					if (num >= 4)
					{
						num2 = 16;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 == 0)
						{
							num2 = 2;
						}
						continue;
					}
					num3 = num;
					goto IL_04d1;
				case 20:
					break;
				case 23:
					if (num5 < 4)
					{
						num2 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bc8c911f8f2346de9dd3c373f7362709 == 0)
						{
							num2 = 0;
						}
						continue;
					}
					if (num5 * 8 < 127)
					{
						array4[3] = (byte)(num5 * 8);
						list.AddRange(array4);
						num2 = 11;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb == 0)
						{
							num2 = 19;
						}
						continue;
					}
					goto case 17;
				case 5:
					array = new byte[19]
					{
						49, 192, 73, 186, 241, 255, 255, 255, 0, 0,
						0, 0, 65, 255, 210, 72, 137, 252, 195
					};
					num2 = 22;
					continue;
				default:
					list.AddRange(new byte[4] { 72, 131, 236, 32 });
					((Array)Xo9u29pRF9DulxtkXoV(Function)).CopyTo((Array)array, 4);
					num4 = 8;
					goto IL_000c;
				case 12:
					if (num % 2 != 0)
					{
						list.AddRange(new byte[2] { 106, 0 });
						num4 = 15;
						goto IL_000c;
					}
					goto case 15;
				case 11:
				case 24:
					switch (num7)
					{
					case 0:
						break;
					default:
						goto IL_0298;
					case 2:
						goto IL_0303;
					case 3:
						goto IL_033a;
					case 1:
					{
						List<byte> list2 = list;
						byte[] array2 = new byte[4];
						d5ue6qpTv8ifmBr1igs(array2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
						list2.AddRange(array2);
						goto IL_0298;
					}
					}
					list.AddRange(new byte[3] { 72, 139, 14 });
					num2 = 9;
					continue;
				case 6:
				case 7:
				case 9:
					goto IL_0298;
				case 8:
					list.AddRange(array);
					num2 = 5;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75fdea7fc304fd4bdae69333a2e493a != 0)
					{
						num2 = 14;
					}
					continue;
				case 21:
					goto IL_033a;
				case 22:
					list = new List<byte>(collection);
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a87654cc340049c4956efba28ed423ae != 0)
					{
						num2 = 10;
					}
					continue;
				case 1:
					return ulong.MaxValue;
				case 2:
					num5 = num - 1;
					num2 = 23;
					continue;
				case 17:
					ogrWEXpQxV4Zih5VfcY(oOi1UgpI4XXhbhEMSbC(num5 * 8), array3, 3);
					list.AddRange(array3);
					goto case 19;
				case 14:
					return KYJs1fpt7nmtsxsSyxC(QF6GrxpAwxH5prURfpA(list), pFunctionParameters);
				case 19:
					num5--;
					goto case 23;
				case 10:
					if (num >= 4)
					{
						num2 = 3;
						continue;
					}
					goto case 13;
				case 18:
					collection = new byte[15]
					{
						252, 72, 137, 206, 72, 137, 231, 72, 131, 236,
						16, 64, 128, 228, 0
					};
					num2 = 5;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27a6a3fb0bf64e18ad26214cc5bd5cbf == 0)
					{
						num2 = 4;
					}
					continue;
				case 15:
					array4 = new byte[5] { 72, 139, 70, 32, 80 };
					array3 = new byte[8] { 72, 139, 134, 128, 0, 0, 0, 80 };
					if (num * 8 < int.MaxValue)
					{
						num2 = 2;
						continue;
					}
					goto case 1;
				case 16:
					{
						num3 = 4;
						goto IL_04d1;
					}
					IL_000c:
					num2 = num4;
					continue;
					IL_04d1:
					num6 = num3;
					num7 = 0;
					goto IL_03ad;
					IL_033a:
					list.AddRange(new byte[4] { 76, 139, 78, 24 });
					num2 = 6;
					continue;
					IL_0303:
					list.AddRange(new byte[4] { 76, 139, 70, 16 });
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c610a6689fbb4528b41afcb43e6534ff != 0)
					{
						num2 = 7;
					}
					continue;
					IL_0298:
					num7++;
					goto IL_03ad;
					IL_03ad:
					if (num7 >= num6)
					{
						goto default;
					}
					num2 = 24;
					continue;
				}
				break;
			}
		}
		throw new Exception("HeavensGate did not start up properly or is on a x64 process");
	}

	private static ulong B42NtXA34e()
	{
		int num = 3;
		ulong num3 = default(ulong);
		InternalStructs64.PROCESS_BASIC_INFORMATION64 ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
		IntPtr intPtr = default(IntPtr);
		uint bufferSize = default(uint);
		uint NumberOfBytesRead = default(uint);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 5:
					num3 = prtcpupnREGnZZqjk55(ProcessInformation.PebBaseAddress);
					num2 = 6;
					continue;
				default:
				{
					ulong NumberOfBytesWritten = 0uL;
					if (SpecialNativeMetAut.ReadProcessMemory64From32(iZjZSdE8E6, num3, intPtr, (ulong)euoMtmpzZowjN2fwPWh(typeof(InternalStructs.ULONGRESULT)), ref NumberOfBytesWritten) != 0)
					{
						aE8RJEUJMjUDwTKgqOQ(intPtr);
						num2 = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a995d4a8af804d3bb6e94cbf8f5e7cc3 == 0)
						{
							num2 = 1;
						}
					}
					else
					{
						num3 = Marshal.PtrToStructure<InternalStructs.ULONGRESULT>(intPtr).Value;
						num2 = 7;
					}
					continue;
				}
				case 4:
					if (SpecialNativeMetAut.NtQueryPBI64From32(iZjZSdE8E6, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref ProcessInformation, bufferSize, ref NumberOfBytesRead) != 0 || ProcessInformation.PebBaseAddress == 0L)
					{
						throw new Exception("couldnt read PBI from process!");
					}
					num = 5;
					break;
				case 2:
					bufferSize = (uint)Marshal.SizeOf(ProcessInformation);
					NumberOfBytesRead = 0u;
					num = 4;
					break;
				case 3:
					ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
					num2 = 2;
					continue;
				case 7:
					Marshal.FreeHGlobal(intPtr);
					return num3;
				case 1:
					throw new Exception("Couldnt read the processParameters");
				case 6:
					intPtr = Marshal.AllocHGlobal(euoMtmpzZowjN2fwPWh(typeof(ulong)));
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_770875ab22ca47e1bd74b127ce8b1f0d != 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
		}
	}

	private static ulong al7NnAGSLL(ulong P_0)
	{
		return P_0 + 32;
	}

	private static InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 TyUNzYERrZ()
	{
		int num = 1;
		int num3 = default(int);
		ulong baseAddress = default(ulong);
		IntPtr intPtr = default(IntPtr);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					num3 = Marshal.SizeOf(typeof(InternalStructs64.RTL_USER_PROCESS_PARAMETERS64));
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe != 0)
					{
						num2 = 2;
					}
					continue;
				case 1:
					baseAddress = B42NtXA34e();
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7bbd988598524750a3ec0c2b83687b12 != 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
				{
					ulong NumberOfBytesWritten = 0uL;
					if (SpecialNativeMetAut.ReadProcessMemory64From32(iZjZSdE8E6, baseAddress, intPtr, (ulong)num3, ref NumberOfBytesWritten) != 0)
					{
						aE8RJEUJMjUDwTKgqOQ(intPtr);
						throw new Exception("Couldnt read the RTL_USER_PROCESS_PARAMETERS");
					}
					InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 result = Marshal.PtrToStructure<InternalStructs64.RTL_USER_PROCESS_PARAMETERS64>(intPtr);
					Marshal.FreeHGlobal(intPtr);
					return result;
				}
				case 2:
					break;
				}
				break;
			}
			intPtr = Vr7spvUNhnBkpVoxwOu(num3);
			num = 3;
		}
	}

	private static void v0OZJ7iQn6(InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 P_0)
	{
		ulong baseAddress = B42NtXA34e();
		int num = euoMtmpzZowjN2fwPWh(typeof(InternalStructs64.RTL_USER_PROCESS_PARAMETERS64));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.StructureToPtr(P_0, intPtr, fDeleteOld: false);
		int num2 = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ed08ec4c29f04d56a359cb000b34bd97 == 0)
		{
			num2 = 0;
		}
		ulong NumberOfBytesWritten = default(ulong);
		while (true)
		{
			switch (num2)
			{
			case 2:
			{
				int num3 = SpecialNativeMetAut.WriteProcessMemory64From32(iZjZSdE8E6, baseAddress, intPtr, (ulong)num, ref NumberOfBytesWritten);
				aE8RJEUJMjUDwTKgqOQ(intPtr);
				if (num3 != 0)
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_22734a47d83541139171e7dc76c8ba33 != 0)
					{
						num2 = 1;
					}
					break;
				}
				return;
			}
			case 1:
				throw new Exception("Couldnt write the RTL_USER_PROCESS_PARAMETERS");
			default:
				NumberOfBytesWritten = 0uL;
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 == 0)
				{
					num2 = 2;
				}
				break;
			}
		}
	}

	private static Tuple<ulong[], uint[]> h5gZNZYInN()
	{
		InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 rTL_USER_PROCESS_PARAMETERS = TyUNzYERrZ();
		ulong[] item = new ulong[4] { rTL_USER_PROCESS_PARAMETERS.ConsoleHandle, rTL_USER_PROCESS_PARAMETERS.StandardInput, rTL_USER_PROCESS_PARAMETERS.StandardOutput, rTL_USER_PROCESS_PARAMETERS.StandardError };
		uint[] item2 = new uint[2] { rTL_USER_PROCESS_PARAMETERS.WindowFlags, rTL_USER_PROCESS_PARAMETERS.ConsoleFlags };
		return new Tuple<ulong[], uint[]>(item, item2);
	}

	private static void wUSZZ80fvw(ulong P_0, ulong P_1, ulong P_2, ulong P_3, uint P_4, uint P_5)
	{
		FOrlXoUZFZFsujb1HGd();
		InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 rTL_USER_PROCESS_PARAMETERS = TyUNzYERrZ();
		rTL_USER_PROCESS_PARAMETERS.ConsoleHandle = P_0;
		int num = 2;
		while (true)
		{
			switch (num)
			{
			default:
				rTL_USER_PROCESS_PARAMETERS.StandardError = P_3;
				num = 4;
				break;
			case 4:
				rTL_USER_PROCESS_PARAMETERS.WindowFlags = P_4;
				num = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_2b2368c4632a4edc8d5c60a220a7e38a == 0)
				{
					num = 1;
				}
				break;
			case 1:
				rTL_USER_PROCESS_PARAMETERS.ConsoleFlags = P_5;
				v0OZJ7iQn6(rTL_USER_PROCESS_PARAMETERS);
				return;
			case 2:
				rTL_USER_PROCESS_PARAMETERS.StandardInput = P_1;
				num = 3;
				break;
			case 3:
				rTL_USER_PROCESS_PARAMETERS.StandardOutput = P_2;
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b35f1401443a4a88ad814dd0a9ee33c8 != 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	private static void ONwZu0WLPN(ulong[] P_0, uint[] P_1)
	{
		if (P_0.Length == 4)
		{
			if (P_1.Length == 2)
			{
				Hh6pMPUur0ZNTtx0Ry2(P_0[0], P_0[1], P_0[2], P_0[3], P_1[0], P_1[1]);
				return;
			}
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_770875ab22ca47e1bd74b127ce8b1f0d != 0)
			{
				num = 0;
			}
			switch (num)
			{
			}
		}
		throw new Exception("invalid arguments, there must be 4 handles and 2 flags!");
	}

	public static ulong LoadKernel32()
	{
		if (!operational)
		{
			throw new Exception("HeavensGate did not start up properly or is on a x64 process");
		}
		if (F4WZGZ6uWT == 0L)
		{
			int num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7bbd988598524750a3ec0c2b83687b12 != 0)
			{
				num = 5;
			}
			Tuple<ulong[], uint[]> tuple = default(Tuple<ulong[], uint[]>);
			IntPtr intPtr2 = default(IntPtr);
			ushort num2 = default(ushort);
			uint num4 = default(uint);
			ushort num5 = default(ushort);
			uint num3 = default(uint);
			InternalStructs32.IMAGE_NT_HEADERS32 iMAGE_NT_HEADERS = default(InternalStructs32.IMAGE_NT_HEADERS32);
			while (true)
			{
				switch (num)
				{
				case 2:
					F4WZGZ6uWT = LoadLibrary64("kernel32.dll");
					CLqFu7USXVkMyn3Tx5Y(tuple.Item1, tuple.Item2);
					anQTYcULG6AlFSZdi4R(intPtr2, (short)num2);
					eZ256sZBphwC8Vs8tIx.qKFZrioaOd(intPtr2, (UIntPtr)(ulong)euoMtmpzZowjN2fwPWh(typeof(ushort)), num4, out num4);
					num = 7;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 != 0)
					{
						num = 9;
					}
					break;
				case 7:
					wUSZZ80fvw(0uL, 0uL, 0uL, 0uL, 0u, 0u);
					Marshal.WriteInt16(intPtr2, (short)num5);
					num = 2;
					break;
				default:
					num3 = 4u;
					num = 6;
					break;
				case 1:
					num5 = 2;
					num = 4;
					break;
				case 4:
					if (iMAGE_NT_HEADERS.OptionalHeader.Subsystem != num2)
					{
						F4WZGZ6uWT = LoadLibrary64("kernel32.dll");
						num = 8;
						break;
					}
					if (eZ256sZBphwC8Vs8tIx.qKFZrioaOd(intPtr2, (UIntPtr)(ulong)Marshal.SizeOf(ihUSNtU8CGJXEXamwbB(typeof(ushort).TypeHandle)), num3, out num4))
					{
						num = 3;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_08155fd7a61e4e32942ac779c904a78e != 0)
						{
							num = 2;
						}
						break;
					}
					goto case 8;
				case 5:
				{
					IntPtr intPtr = (IntPtr)Utils32.GetNtHeader32Addr(iZjZSdE8E6, (uint)(int)eZ256sZBphwC8Vs8tIx.lFnZCjM3Il(null));
					iMAGE_NT_HEADERS = Marshal.PtrToStructure<InternalStructs32.IMAGE_NT_HEADERS32>(intPtr);
					intPtr2 = su5D55UKPwdaZljrEvd((uint)(EuuTJSUiwWIPQx6WvhO(intPtr) + (int)Marshal.OffsetOf(ihUSNtU8CGJXEXamwbB(typeof(InternalStructs32.IMAGE_NT_HEADERS32).TypeHandle), "OptionalHeader") + EuuTJSUiwWIPQx6WvhO(WpmJs9UMae6uhgxPbWP(ihUSNtU8CGJXEXamwbB(typeof(InternalStructs32.IMAGE_OPTIONAL_HEADER32).TypeHandle), "Subsystem"))));
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_dbe92a4d709649ae94af33da55439deb == 0)
					{
						num = 0;
					}
					break;
				}
				case 8:
				case 9:
					return F4WZGZ6uWT;
				case 6:
					num2 = 3;
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_250fd81766384a63b01b35dc39dcca48 != 0)
					{
						num = 1;
					}
					break;
				case 3:
					tuple = h5gZNZYInN();
					num = 7;
					break;
				}
			}
		}
		return F4WZGZ6uWT;
	}

	public static ulong GetModuleHandle64(string ModuleName)
	{
		if (!operational)
		{
			throw new Exception("HeavensGate did not start up properly or is on a x64 process");
		}
		return Utils64.GetRemoteModuleHandle64Bit(iZjZSdE8E6, ModuleName);
	}

	public static ulong LoadLibrary64(string LibraryName)
	{
		int num = 1;
		int num2 = num;
		IntPtr intPtr = default(IntPtr);
		IntPtr intPtr2 = default(IntPtr);
		InternalStructs64.UNICODE_STRING64 structure = default(InternalStructs64.UNICODE_STRING64);
		while (true)
		{
			switch (num2)
			{
			default:
				throw new Exception("HeavensGate did not start up properly or is on a x64 process");
			case 2:
			{
				ulong num3 = Execute64(lEnZi3jncH, 0uL, 0uL, (ulong)dca9Z3UGXQUNMHXliGX(intPtr), (ulong)dca9Z3UGXQUNMHXliGX(intPtr2));
				ulong value = Marshal.PtrToStructure<InternalStructs.ULONGRESULT>(intPtr2).Value;
				aE8RJEUJMjUDwTKgqOQ((IntPtr)(long)structure.Buffer);
				Marshal.FreeHGlobal(intPtr2);
				aE8RJEUJMjUDwTKgqOQ(intPtr);
				if (num3 != 0L)
				{
					return 0uL;
				}
				return value;
			}
			case 3:
				Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
				intPtr2 = Vr7spvUNhnBkpVoxwOu(euoMtmpzZowjN2fwPWh(typeof(InternalStructs.ULONGRESULT)));
				num2 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e9dfee1e65d042e48cbd938650e0e4a5 == 0)
				{
					num2 = 1;
				}
				break;
			case 1:
				if (operational)
				{
					structure = new InternalStructs64.UNICODE_STRING64
					{
						Buffer = (ulong)(long)Marshal.StringToHGlobalUni(LibraryName),
						Length = (ushort)(LibraryName.Length * 2)
					};
					num2 = 5;
				}
				else
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b8f757b1bb0e439590d062ef1dfd1ea8 != 0)
					{
						num2 = 0;
					}
				}
				break;
			case 5:
				structure.MaximumLength = (ushort)((LibraryName.Length + 1) * 2);
				num2 = 4;
				break;
			case 4:
				intPtr = Vr7spvUNhnBkpVoxwOu(Marshal.SizeOf(structure));
				num2 = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c5013d3477cd4dce809503d44a985baf == 0)
				{
					num2 = 3;
				}
				break;
			}
		}
	}

	public static bool FreeLibrary64(ulong ModuleHandle)
	{
		return Execute64(hn8Z80VDdW, ModuleHandle) == 0;
	}

	public static ulong GetProcAddress64(ulong ModuleHandle, string FunctionName)
	{
		if (!operational)
		{
			throw new Exception("HeavensGate did not start up properly or is on a x64 process");
		}
		return eLbSJjUp2mkQnPwGDPc(iZjZSdE8E6, ModuleHandle, FunctionName);
	}

	static HeavensGate()
	{
		HuV2gvUU8tUgOuaoCSv();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		int num = 2;
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				return;
			case 1:
				wQrZUp3XXI = new byte[89]
				{
					85, 137, 229, 86, 87, 139, 117, 8, 139, 77,
					12, 232, 0, 0, 0, 0, 88, 131, 192, 42,
					131, 236, 8, 137, 226, 199, 66, 4, 51, 0,
					0, 0, 137, 2, 232, 14, 0, 0, 0, 102,
					140, 217, 142, 209, 131, 196, 20, 95, 94, 93,
					194, 8, 0, 139, 60, 36, 255, 42, 72, 49,
					192, 87, 255, 214, 95, 80, 199, 68, 36, 4,
					35, 0, 0, 0, 137, 60, 36, 72, 137, 194,
					33, 192, 72, 193, 234, 32, 255, 44, 36
				};
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cc93cdf3dc534c3dab3dc33b179b0d49 == 0)
				{
					num = 0;
				}
				break;
			case 2:
				operational = false;
				F4WZGZ6uWT = 0uL;
				mFXZpUunRq = 64u;
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d2e4f6766501480998b4b9e928b1dfd6 == 0)
				{
					num = 1;
				}
				break;
			}
		}
	}

	internal static object Xo9u29pRF9DulxtkXoV(ulong P_0)
	{
		return BitConverter.GetBytes(P_0);
	}

	internal static IntPtr W2l2RHpXPgw7mUSWiqt(IntPtr P_0, int P_1)
	{
		return P_0 + P_1;
	}

	internal static bool tHKqlap1licOsLErG4H()
	{
		return Nf5SrkpOyrGY8NETXUP == null;
	}

	internal static HeavensGate ybmI4gp4IV8LKNTBETK()
	{
		return Nf5SrkpOyrGY8NETXUP;
	}

	internal static void y58NESp5RRnnZJ0Jwhc(object P_0, int P_1, IntPtr P_2, int P_3)
	{
		Marshal.Copy((byte[])P_0, P_1, P_2, P_3);
	}

	internal static ulong k83vDDpmPPO6VmKHcUZ(object P_0, IntPtr func, IntPtr parameters)
	{
		return P_0(func, parameters);
	}

	internal static bool fbk7t0pgaMRgZKdGpZh(IntPtr P_0, IntPtr P_1)
	{
		return P_0 != P_1;
	}

	internal static void d5ue6qpTv8ifmBr1igs(object P_0, RuntimeFieldHandle P_1)
	{
		RuntimeHelpers.InitializeArray((Array)P_0, P_1);
	}

	internal static object oOi1UgpI4XXhbhEMSbC(int P_0)
	{
		return BitConverter.GetBytes(P_0);
	}

	internal static void ogrWEXpQxV4Zih5VfcY(object P_0, object P_1, int P_2)
	{
		((Array)P_0).CopyTo((Array)P_1, P_2);
	}

	internal static object QF6GrxpAwxH5prURfpA(object P_0)
	{
		return ((List<byte>)P_0).ToArray();
	}

	internal static ulong KYJs1fpt7nmtsxsSyxC(object P_0, object P_1)
	{
		return oBHNANqs4M((byte[])P_0, (ulong[])P_1);
	}

	internal static ulong prtcpupnREGnZZqjk55(ulong P_0)
	{
		return al7NnAGSLL(P_0);
	}

	internal static int euoMtmpzZowjN2fwPWh(Type P_0)
	{
		return Marshal.SizeOf(P_0);
	}

	internal static void aE8RJEUJMjUDwTKgqOQ(IntPtr P_0)
	{
		Marshal.FreeHGlobal(P_0);
	}

	internal static IntPtr Vr7spvUNhnBkpVoxwOu(int P_0)
	{
		return Marshal.AllocHGlobal(P_0);
	}

	internal static ulong FOrlXoUZFZFsujb1HGd()
	{
		return B42NtXA34e();
	}

	internal static void Hh6pMPUur0ZNTtx0Ry2(ulong P_0, ulong P_1, ulong P_2, ulong P_3, uint P_4, uint P_5)
	{
		wUSZZ80fvw(P_0, P_1, P_2, P_3, P_4, P_5);
	}

	internal static int EuuTJSUiwWIPQx6WvhO(IntPtr P_0)
	{
		return (int)P_0;
	}

	internal static Type ihUSNtU8CGJXEXamwbB(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static IntPtr WpmJs9UMae6uhgxPbWP(Type P_0, object P_1)
	{
		return Marshal.OffsetOf(P_0, (string)P_1);
	}

	internal static IntPtr su5D55UKPwdaZljrEvd(long P_0)
	{
		return (IntPtr)P_0;
	}

	internal static void CLqFu7USXVkMyn3Tx5Y(object P_0, object P_1)
	{
		ONwZu0WLPN((ulong[])P_0, (uint[])P_1);
	}

	internal static void anQTYcULG6AlFSZdi4R(IntPtr P_0, short P_1)
	{
		Marshal.WriteInt16(P_0, P_1);
	}

	internal static long dca9Z3UGXQUNMHXliGX(IntPtr P_0)
	{
		return (long)P_0;
	}

	internal static ulong eLbSJjUp2mkQnPwGDPc(IntPtr hProcess, ulong hModule, object P_2)
	{
		return Utils64.GetRemoteProcAddress64Bit(hProcess, hModule, (string)P_2);
	}

	internal static void HuV2gvUU8tUgOuaoCSv()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}
}
