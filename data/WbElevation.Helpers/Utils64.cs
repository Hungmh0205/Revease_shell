using System;
using System.Linq;
using System.Runtime.InteropServices;
using Si44GQZjOZUo8y5CaTo;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace WbElevation.Helpers;

public class Utils64
{
	internal static Utils64 NNwYyXB7Cu3rI8PQAC9;

	public static string GetProcessDesktopName64(IntPtr hProcess)
	{
		int num = 9;
		int num2 = num;
		IntPtr intPtr = default(IntPtr);
		ulong rTL = default(ulong);
		UIntPtr zero = default(UIntPtr);
		IntPtr intPtr3 = default(IntPtr);
		InternalStructs.PROCESS_BASIC_INFORMATION structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
		uint num4 = default(uint);
		int num6 = default(int);
		uint num5 = default(uint);
		InternalStructs64.RTL_USER_PROCESS_PARAMETERS64 rTL_USER_PROCESS_PARAMETERS = default(InternalStructs64.RTL_USER_PROCESS_PARAMETERS64);
		IntPtr intPtr2 = default(IntPtr);
		ulong value = default(ulong);
		InternalStructs64.PROCESS_BASIC_INFORMATION64 ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
		uint bufferSize = default(uint);
		uint NumberOfBytesRead = default(uint);
		while (true)
		{
			ulong num3;
			switch (num2)
			{
			case 5:
				return null;
			case 20:
			{
				int num7 = Marshal.SizeOf(typeof(InternalStructs.ULONGRESULT));
				intPtr = YdFyYtBalhK1Mx0QFXV(num7);
				if (kmWZgI1asl(hProcess, rTL, intPtr, DQrcPfBlBTbGFXITvOF((ulong)num7), ref zero))
				{
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b == 0)
					{
						num2 = 3;
					}
					break;
				}
				goto case 15;
			}
			case 10:
				Marshal.FreeHGlobal(intPtr3);
				num2 = 2;
				break;
			case 19:
				structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
				num4 = (uint)Marshal.SizeOf(structure);
				num2 = 16;
				break;
			case 14:
				Marshal.FreeHGlobal(intPtr);
				num6 = Marshal.SizeOf<InternalStructs64.RTL_USER_PROCESS_PARAMETERS64>();
				num2 = 12;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_770875ab22ca47e1bd74b127ce8b1f0d == 0)
				{
					num2 = 17;
				}
				break;
			case 16:
				num5 = 0u;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 != 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				return null;
			case 15:
				Marshal.FreeHGlobal(intPtr);
				num2 = 4;
				break;
			case 13:
				if (kmWZgI1asl(hProcess, rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Buffer, intPtr2, (UIntPtr)rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length, ref zero))
				{
					string result = Marshal.PtrToStringUni(intPtr2, rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length / 2);
					Marshal.FreeHGlobal(intPtr2);
					return result;
				}
				oEb01nBHcWaWane7bqQ(intPtr2);
				return null;
			case 4:
				return null;
			case 3:
				value = Marshal.PtrToStructure<InternalStructs.ULONGRESULT>(intPtr).Value;
				num2 = 14;
				break;
			case 6:
				if (SpecialNativeMetAut.NtQueryPBI64From32(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref ProcessInformation, bufferSize, ref NumberOfBytesRead) != 0)
				{
					goto case 5;
				}
				goto case 12;
			case 18:
				Marshal.FreeHGlobal(intPtr3);
				intPtr2 = Marshal.AllocHGlobal(rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length);
				num2 = 13;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0da315849de54ed684f9b65d215cef82 != 0)
				{
					num2 = 3;
				}
				break;
			case 8:
				return null;
			case 17:
				intPtr3 = YdFyYtBalhK1Mx0QFXV(num6);
				if (kmWZgI1asl(hProcess, value, intPtr3, DQrcPfBlBTbGFXITvOF((ulong)num6), ref zero))
				{
					rTL_USER_PROCESS_PARAMETERS = Marshal.PtrToStructure<InternalStructs64.RTL_USER_PROCESS_PARAMETERS64>(intPtr3);
					num2 = 18;
				}
				else
				{
					num2 = 10;
				}
				break;
			case 9:
				if (!(hProcess == IntPtr.Zero))
				{
					num3 = 0uL;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a1e8f5474e7a4cc88e7b7e56eb832d22 != 0)
					{
						num2 = 7;
					}
				}
				else
				{
					num2 = 8;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd018eb9e3324d478731c8ed1ddea6ff != 0)
					{
						num2 = 6;
					}
				}
				break;
			case 11:
				NumberOfBytesRead = 0u;
				num2 = 6;
				break;
			default:
				if (eZ256sZBphwC8Vs8tIx.v1pZwe3vh4(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref structure, num4, ref num5) != 0)
				{
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_535a40a082c54b57bf9d2884a82ecb7a == 0)
					{
						num2 = 1;
					}
					break;
				}
				if (!(structure.PebBaseAddress == IntPtr.Zero))
				{
					num3 = (ulong)BxW96rBsPRJJCoHVEQI(structure.PebBaseAddress);
					goto IL_03ba;
				}
				goto case 1;
			case 1:
				return null;
			case 12:
				if (ProcessInformation.PebBaseAddress != 0L)
				{
					num3 = ProcessInformation.PebBaseAddress;
					goto IL_03ba;
				}
				num2 = 5;
				break;
			case 7:
				{
					zero = UIntPtr.Zero;
					if (!Environment.Is64BitProcess)
					{
						ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
						bufferSize = (uint)Marshal.SizeOf(ProcessInformation);
						num2 = 11;
					}
					else
					{
						num2 = 19;
					}
					break;
				}
				IL_03ba:
				if (num3 == 0L)
				{
					return null;
				}
				rTL = InternalStructs64.GetRTL64(num3);
				num2 = 20;
				break;
			}
		}
	}

	public static bool WriteBytesToProcess64(IntPtr handle, ulong address, byte[] data)
	{
		int num = 6;
		int num2 = num;
		IntPtr intPtr2 = default(IntPtr);
		bool flag = default(bool);
		IntPtr intPtr = default(IntPtr);
		int num3 = default(int);
		ulong NumberOfBytesWritten = default(ulong);
		while (true)
		{
			switch (num2)
			{
			case 5:
				Marshal.Copy(data, 0, intPtr2, data.Length);
				if (Environment.Is64BitProcess)
				{
					num2 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 != 0)
					{
						num2 = 1;
					}
					break;
				}
				goto case 4;
			case 2:
				flag = eZ256sZBphwC8Vs8tIx.OsDZEwfAEw(handle, (IntPtr)(long)address, intPtr2, (IntPtr)data.Length, out intPtr);
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 == 0)
				{
					num2 = 1;
				}
				break;
			case 1:
			case 7:
				oEb01nBHcWaWane7bqQ(intPtr2);
				num2 = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd != 0)
				{
					num2 = 0;
				}
				break;
			default:
				if (!flag)
				{
					eZ256sZBphwC8Vs8tIx.H2dZPMgdFs((uint)num3);
				}
				intPtr = eivggxB6oeByLSLVLXm((long)NumberOfBytesWritten);
				num2 = 7;
				break;
			case 6:
				intPtr2 = YdFyYtBalhK1Mx0QFXV(data.Length);
				num2 = 5;
				break;
			case 3:
				if (flag)
				{
					return intPtr == (IntPtr)data.Length;
				}
				return false;
			case 4:
				NumberOfBytesWritten = 0uL;
				num3 = SpecialNativeMetAut.WriteProcessMemory64From32(handle, address, intPtr2, (ulong)data.Length, ref NumberOfBytesWritten);
				flag = num3 == 0;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_34d354a804a24a42981c3147e005d506 == 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	private static bool kmWZgI1asl(IntPtr P_0, ulong P_1, IntPtr P_2, UIntPtr P_3, ref UIntPtr P_4)
	{
		int num = 1;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			default:
				return eZ256sZBphwC8Vs8tIx.IiAZovPRES(P_0, eivggxB6oeByLSLVLXm((long)P_1), P_2, P_3, ref P_4);
			case 1:
				if (!DBhHEOB2C1eSZcgY6ZC())
				{
					ulong NumberOfBytesWritten = 0uL;
					int num3 = SpecialNativeMetAut.ReadProcessMemory64From32(P_0, P_1, P_2, (ulong)P_3, ref NumberOfBytesWritten);
					bool num4 = num3 == 0;
					if (!num4)
					{
						eZ256sZBphwC8Vs8tIx.H2dZPMgdFs((uint)num3);
					}
					P_4 = DQrcPfBlBTbGFXITvOF(NumberOfBytesWritten);
					return num4;
				}
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	public static ulong GetRemoteModuleHandle64Bit(IntPtr hProcess, string DllBaseName, int max_flink_count = 600)
	{
		int num = 25;
		InternalStructs64.LDR_DATA_TABLE_ENTRY64_SNAP lDR_DATA_TABLE_ENTRY64_SNAP = default(InternalStructs64.LDR_DATA_TABLE_ENTRY64_SNAP);
		IntPtr intPtr3 = default(IntPtr);
		ulong result = default(ulong);
		InternalStructs64.PROCESS_BASIC_INFORMATION64 ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
		ulong num5 = default(ulong);
		ulong flink = default(ulong);
		IntPtr intPtr2 = default(IntPtr);
		IntPtr intPtr4 = default(IntPtr);
		uint NumberOfBytesRead = default(uint);
		InternalStructs.PROCESS_BASIC_INFORMATION structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
		uint num10 = default(uint);
		uint num8 = default(uint);
		int num4 = default(int);
		IntPtr intPtr = default(IntPtr);
		int num3 = default(int);
		ulong num9 = default(ulong);
		ulong ldr = default(ulong);
		int num6 = default(int);
		uint bufferSize = default(uint);
		UIntPtr zero = default(UIntPtr);
		ulong value = default(ulong);
		int num7 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 20:
					lDR_DATA_TABLE_ENTRY64_SNAP = Marshal.PtrToStructure<InternalStructs64.LDR_DATA_TABLE_ENTRY64_SNAP>(intPtr3);
					if (DllBaseName == null)
					{
						num2 = 4;
						continue;
					}
					goto case 19;
				case 35:
					throw new Exception("couldnt read pLdrData. ERR CODE: " + Marshal.GetLastWin32Error());
				case 2:
				case 3:
				case 11:
					Marshal.FreeHGlobal(intPtr3);
					return result;
				case 7:
					if (ProcessInformation.PebBaseAddress == 0L)
					{
						goto IL_0233;
					}
					num5 = ProcessInformation.PebBaseAddress;
					num2 = 28;
					continue;
				case 4:
					result = lDR_DATA_TABLE_ENTRY64_SNAP.DllBase;
					goto case 2;
				case 19:
					flink = lDR_DATA_TABLE_ENTRY64_SNAP.InLoadOrderLinks.Flink;
					if (lDR_DATA_TABLE_ENTRY64_SNAP.BaseDllName.Length / 2 == Lxf0IbBm3unHtCFXYR1(DllBaseName))
					{
						intPtr2 = Marshal.AllocHGlobal(lDR_DATA_TABLE_ENTRY64_SNAP.BaseDllName.Length);
						num2 = 26;
						continue;
					}
					goto case 6;
				default:
					Marshal.FreeHGlobal(intPtr4);
					num2 = 35;
					continue;
				case 27:
					NumberOfBytesRead = 0u;
					num2 = 16;
					continue;
				case 12:
					Marshal.FreeHGlobal(intPtr2);
					num2 = 11;
					continue;
				case 18:
					if (eZ256sZBphwC8Vs8tIx.v1pZwe3vh4(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref structure, num10, ref num8) != 0)
					{
						goto IL_0356;
					}
					goto case 9;
				case 21:
					num10 = (uint)Marshal.SizeOf(structure);
					num2 = 23;
					continue;
				case 23:
					num8 = 0u;
					num2 = 11;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd018eb9e3324d478731c8ed1ddea6ff == 0)
					{
						num2 = 18;
					}
					continue;
				case 17:
					num5 = (ulong)(long)structure.PebBaseAddress;
					goto case 28;
				case 29:
					num4 = ICaJegBXTGioccjPcq4(typeof(InternalStructs64.LDR_DATA_TABLE_ENTRY64_SNAP));
					intPtr3 = Marshal.AllocHGlobal(num4);
					result = 0uL;
					num2 = 15;
					continue;
				case 13:
					intPtr = YdFyYtBalhK1Mx0QFXV(num3);
					num2 = 32;
					continue;
				case 6:
				case 10:
					if (flink != num9)
					{
						num2 = 12;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0ecd11186c6a42fcaf4127e3397d2103 == 0)
						{
							num2 = 30;
						}
						continue;
					}
					goto case 2;
				case 5:
					return 0uL;
				case 28:
					if (num5 != 0L)
					{
						ldr = InternalStructs64.GetLdr64(num5);
						num6 = Marshal.SizeOf(typeof(InternalStructs.ULONGRESULT));
						intPtr4 = Marshal.AllocHGlobal(num6);
						num2 = 31;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 16:
					if (SpecialNativeMetAut.NtQueryPBI64From32(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref ProcessInformation, bufferSize, ref NumberOfBytesRead) == 0)
					{
						goto case 7;
					}
					goto IL_0233;
				case 31:
					if (kmWZgI1asl(hProcess, ldr, intPtr4, DQrcPfBlBTbGFXITvOF((ulong)num6), ref zero))
					{
						value = Marshal.PtrToStructure<InternalStructs.ULONGRESULT>(intPtr4).Value;
						Marshal.FreeHGlobal(intPtr4);
						if (value == 0L)
						{
							num = 33;
							break;
						}
						if (!kmWZgI1asl(hProcess, ldr, intPtr4, (UIntPtr)(ulong)num6, ref zero))
						{
							Marshal.FreeHGlobal(intPtr4);
							throw new Exception((string?)EDcfrRB4sKJT8Ghoe5Y("couldnt read pLdrData. ERR CODE: ", ewCGadB1yQfLvaI7shl().ToString()));
						}
						num3 = ICaJegBXTGioccjPcq4(xi1BReBRhZLTa5AUFJL(typeof(InternalStructs64.PEB_LDR_DATA64).TypeHandle));
						num2 = 13;
						continue;
					}
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0bc8b267bfa54292a9e9e8a4dbf325d8 == 0)
					{
						num2 = 0;
					}
					continue;
				case 1:
					Marshal.FreeHGlobal(intPtr);
					throw new Exception((string?)EDcfrRB4sKJT8Ghoe5Y("couldnt read ldr64. ERR CODE: ", Marshal.GetLastWin32Error().ToString()));
				case 8:
					num9 = (uint)((int)ldr + (int)IdgLyxB5PwGHQpv8e5L(xi1BReBRhZLTa5AUFJL(typeof(InternalStructs64.PEB_LDR_DATA64).TypeHandle), "InLoadOrderModuleList"));
					num2 = 29;
					continue;
				case 30:
					if (num7 < max_flink_count)
					{
						num7++;
						if (kmWZgI1asl(hProcess, flink, intPtr3, (UIntPtr)(ulong)num4, ref zero))
						{
							goto case 20;
						}
						goto case 2;
					}
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 == 0)
					{
						num2 = 3;
					}
					continue;
				case 22:
					bufferSize = (uint)Marshal.SizeOf(ProcessInformation);
					num2 = 27;
					continue;
				case 24:
					num5 = 0uL;
					zero = UIntPtr.Zero;
					if (!DBhHEOB2C1eSZcgY6ZC())
					{
						ProcessInformation = default(InternalStructs64.PROCESS_BASIC_INFORMATION64);
						num2 = 22;
						continue;
					}
					structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d == 0)
					{
						num2 = 21;
					}
					continue;
				case 34:
					result = lDR_DATA_TABLE_ENTRY64_SNAP.DllBase;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9e71c73daa7044aaabfed909d2785f28 == 0)
					{
						num2 = 2;
					}
					continue;
				case 15:
					num7 = 0;
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_265064fda61f4798aee4a86bfe0838b9 != 0)
					{
						num2 = 6;
					}
					continue;
				case 25:
					if (NvBTk0BOGUTqTDmMrko(hProcess, IntPtr.Zero))
					{
						throw new Exception("The supplied hProcess is Null!");
					}
					num = 24;
					break;
				case 33:
					return 0uL;
				case 26:
					if (!kmWZgI1asl(hProcess, lDR_DATA_TABLE_ENTRY64_SNAP.BaseDllName.Buffer, intPtr2, xsyc3jBgkSo19aw81b1(lDR_DATA_TABLE_ENTRY64_SNAP.BaseDllName.Length), ref zero))
					{
						goto case 12;
					}
					goto case 14;
				case 32:
					if (kmWZgI1asl(hProcess, value, intPtr, (UIntPtr)(ulong)num3, ref zero))
					{
						InternalStructs64.PEB_LDR_DATA64 pEB_LDR_DATA = Marshal.PtrToStructure<InternalStructs64.PEB_LDR_DATA64>(intPtr);
						Marshal.FreeHGlobal(intPtr);
						flink = pEB_LDR_DATA.InLoadOrderModuleList.Flink;
						num2 = 8;
					}
					else
					{
						num2 = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
						{
							num2 = 0;
						}
					}
					continue;
				case 14:
				{
					object obj = CgOTJsBTmm6uXFZMp9K(intPtr2, lDR_DATA_TABLE_ENTRY64_SNAP.BaseDllName.Length / 2);
					Marshal.FreeHGlobal(intPtr2);
					if (((string)obj).ToLower() == (string?)e17jPOBIVgoBPRtAlr6(DllBaseName))
					{
						num2 = 34;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27e2f97a6a454f4198de39f3e988ae97 == 0)
						{
							num2 = 27;
						}
						continue;
					}
					goto case 6;
				}
				case 9:
					{
						if (!NvBTk0BOGUTqTDmMrko(structure.PebBaseAddress, IntPtr.Zero))
						{
							num2 = 17;
							continue;
						}
						goto IL_0356;
					}
					IL_0356:
					throw new Exception("couldnt read PBI from process!");
					IL_0233:
					throw new Exception("couldnt read PBI from process!");
				}
				break;
			}
		}
	}

	private static string vj6ZTopRxH(IntPtr P_0, ulong P_1)
	{
		string text = "";
		UIntPtr zero = UIntPtr.Zero;
		int num = 5;
		IntPtr intPtr = default(IntPtr);
		byte b = default(byte);
		while (true)
		{
			switch (num)
			{
			case 1:
			case 3:
				if (kmWZgI1asl(P_0, P_1, intPtr, (UIntPtr)1uL, ref zero))
				{
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3a8dbd52a6c8440d964257de89bc9c71 != 0)
					{
						num = 0;
					}
					break;
				}
				Marshal.FreeHGlobal(intPtr);
				num = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_833ce51a6cb04c33bf143f6377223088 != 0)
				{
					num = 2;
				}
				break;
			case 2:
				throw new Exception("couldnt read AnsiString. ERR CODE: " + ewCGadB1yQfLvaI7shl());
			default:
			{
				b = iR6fv1BQRHDSij6e1WV(intPtr);
				int num2 = 4;
				num = num2;
				break;
			}
			case 5:
				intPtr = Marshal.AllocHGlobal(1);
				num = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_21971cf0b6d74b44819a931d80f1ffb6 == 0)
				{
					num = 0;
				}
				break;
			case 4:
			{
				if (b == 0)
				{
					return text;
				}
				string text2 = text;
				char c = (char)b;
				text = (string)EDcfrRB4sKJT8Ghoe5Y(text2, c.ToString());
				P_1++;
				num = 3;
				break;
			}
			}
		}
	}

	public static ulong GetNtHeader64Addr(IntPtr hProcess, ulong hModule)
	{
		int num = Marshal.SizeOf(typeof(InternalStructs.IMAGE_DOS_HEADER));
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		UIntPtr zero = UIntPtr.Zero;
		int num2 = 2;
		InternalStructs.IMAGE_DOS_HEADER iMAGE_DOS_HEADER = default(InternalStructs.IMAGE_DOS_HEADER);
		while (true)
		{
			switch (num2)
			{
			case 2:
				if (!kmWZgI1asl(hProcess, hModule, intPtr, (UIntPtr)(ulong)num, ref zero))
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_472cc26fc48b4b2d902359cfa0358623 == 0)
					{
						num2 = 0;
					}
					break;
				}
				iMAGE_DOS_HEADER = Marshal.PtrToStructure<InternalStructs.IMAGE_DOS_HEADER>(intPtr);
				Marshal.FreeHGlobal(intPtr);
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a != 0)
				{
					num2 = 0;
				}
				break;
			default:
				oEb01nBHcWaWane7bqQ(intPtr);
				throw new Exception((string?)EDcfrRB4sKJT8Ghoe5Y("couldnt read DosHeader. ERR CODE: ", Marshal.GetLastWin32Error().ToString()));
			case 1:
				return hModule + (uint)iMAGE_DOS_HEADER.e_lfanew;
			}
		}
	}

	public static InternalStructs64.IMAGE_NT_HEADERS64 GetNtHeader64(IntPtr hProcess, ulong hModule)
	{
		UIntPtr zero = UIntPtr.Zero;
		int num = Marshal.SizeOf(typeof(InternalStructs64.IMAGE_NT_HEADERS64));
		int num2 = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 == 0)
		{
			num2 = 0;
		}
		while (true)
		{
			switch (num2)
			{
			default:
				throw new Exception("couldnt read NTHeader. ERR CODE: " + Marshal.GetLastWin32Error());
			case 1:
			{
				IntPtr intPtr = YdFyYtBalhK1Mx0QFXV(num);
				if (!kmWZgI1asl(hProcess, aMoScCBAQP8pGI7aCgU(hProcess, hModule), intPtr, (UIntPtr)(ulong)num, ref zero))
				{
					oEb01nBHcWaWane7bqQ(intPtr);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f31902c1853d48a99e965a3f995fd286 == 0)
					{
						num2 = 0;
					}
					break;
				}
				InternalStructs64.IMAGE_NT_HEADERS64 result = Marshal.PtrToStructure<InternalStructs64.IMAGE_NT_HEADERS64>(intPtr);
				oEb01nBHcWaWane7bqQ(intPtr);
				return result;
			}
			}
		}
	}

	public static ulong GetRemoteProcAddress64Bit(IntPtr hProcess, ulong hModule, string FunctionName)
	{
		int num = 27;
		uint[] array2 = default(uint[]);
		int num3 = default(int);
		IntPtr intPtr = default(IntPtr);
		int num9 = default(int);
		UIntPtr zero = default(UIntPtr);
		int num6 = default(int);
		IntPtr intPtr4 = default(IntPtr);
		int num11 = default(int);
		InternalStructs.IMAGE_EXPORT_DIRECTORY iMAGE_EXPORT_DIRECTORY = default(InternalStructs.IMAGE_EXPORT_DIRECTORY);
		InternalStructs.IMAGE_DATA_DIRECTORY iMAGE_DATA_DIRECTORY = default(InternalStructs.IMAGE_DATA_DIRECTORY);
		int num4 = default(int);
		int num10 = default(int);
		IntPtr intPtr2 = default(IntPtr);
		uint[] array4 = default(uint[]);
		string[] array3 = default(string[]);
		string dllBaseName = default(string);
		IntPtr intPtr3 = default(IntPtr);
		uint num7 = default(uint);
		ushort[] array = default(ushort[]);
		int i = default(int);
		byte b = default(byte);
		int num5 = default(int);
		ulong result = default(ulong);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 20:
					if (kmWZgI1asl(hProcess, hModule + array2[num3], intPtr, (UIntPtr)(ulong)num9, ref zero))
					{
						num2 = 10;
						continue;
					}
					oEb01nBHcWaWane7bqQ(intPtr);
					num = 38;
					break;
				case 44:
					num6++;
					num2 = 8;
					continue;
				default:
					Marshal.FreeHGlobal(intPtr4);
					num2 = 14;
					continue;
				case 31:
					num11 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions * ICaJegBXTGioccjPcq4(typeof(int));
					num2 = 5;
					continue;
				case 27:
				{
					if (hModule == 0L)
					{
						num2 = 21;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd1f64f8640b43beb7d8bb55f24da443 == 0)
						{
							num2 = 26;
						}
						continue;
					}
					zero = UIntPtr.Zero;
					InternalStructs64.IMAGE_NT_HEADERS64 ntHeader = GetNtHeader64(hProcess, hModule);
					int num8 = 0;
					iMAGE_DATA_DIRECTORY = ntHeader.OptionalHeader.DataDirectory[num8];
					if (iMAGE_DATA_DIRECTORY.Size != 0)
					{
						num2 = 45;
						continue;
					}
					goto IL_04e9;
				}
				case 16:
					num4 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfNames * ICaJegBXTGioccjPcq4(xi1BReBRhZLTa5AUFJL(typeof(int).TypeHandle));
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a620c6834f464ec6b7d7d8deb5e87221 != 0)
					{
						num2 = 1;
					}
					continue;
				case 14:
					num10 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions * ICaJegBXTGioccjPcq4(xi1BReBRhZLTa5AUFJL(typeof(short).TypeHandle));
					num2 = 19;
					continue;
				case 39:
					oEb01nBHcWaWane7bqQ(intPtr2);
					num9 = Lxf0IbBm3unHtCFXYR1(FunctionName) + 1;
					num = 28;
					break;
				case 11:
					array4[num6] = Marshal.PtrToStructure<InternalStructs.UINTRESULT>(intPtr4 + num6 * 4).Value;
					num = 44;
					break;
				case 22:
				{
					string text = array3[^1];
					if (!text.Contains("#"))
					{
						ulong remoteModuleHandle64Bit = GetRemoteModuleHandle64Bit(hProcess, dllBaseName);
						if (remoteModuleHandle64Bit != 0L)
						{
							return GetRemoteProcAddress64Bit(hProcess, remoteModuleHandle64Bit, text);
						}
						oEb01nBHcWaWane7bqQ(intPtr);
						num2 = 42;
						continue;
					}
					goto case 24;
				}
				case 35:
					oEb01nBHcWaWane7bqQ(intPtr4);
					num2 = 21;
					continue;
				case 19:
					intPtr3 = Marshal.AllocHGlobal(num10);
					if (kmWZgI1asl(hProcess, hModule + iMAGE_EXPORT_DIRECTORY.AddressOfNameOrdinals, intPtr3, DQrcPfBlBTbGFXITvOF((ulong)num10), ref zero))
					{
						num2 = 43;
						continue;
					}
					goto case 34;
				case 6:
					num7 = array4[array[num3]];
					num2 = 13;
					continue;
				case 17:
					dllBaseName = string.Join(".", array3.Take(array3.Length - 1).ToArray()) + ".dll";
					num2 = 22;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe == 0)
					{
						num2 = 18;
					}
					continue;
				case 24:
					Marshal.FreeHGlobal(intPtr);
					throw new Exception("Ordinal forwarder function is not supported at this time!");
				case 32:
					i = 0;
					num2 = 12;
					continue;
				case 38:
					throw new Exception((string?)EDcfrRB4sKJT8Ghoe5Y("couldnt read name buffer. ERR CODE: ", Marshal.GetLastWin32Error().ToString()));
				case 10:
					b = Marshal.ReadByte(RVmwTXBtqPcLh9nrsZA(intPtr, num9) - 2);
					if (Marshal.ReadByte(intPtr + num9 - 1) != 0)
					{
						goto IL_0302;
					}
					goto case 29;
				case 21:
					throw new Exception("couldnt read RVA table. ERR CODE: " + ewCGadB1yQfLvaI7shl());
				case 12:
					for (; i < (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions; i++)
					{
						array[i] = Marshal.PtrToStructure<InternalStructs.USHORTRESULT>(RVmwTXBtqPcLh9nrsZA(intPtr3, i * 2)).Value;
					}
					goto case 30;
				case 42:
					throw new Exception("Couldnt the Forwarder dll!");
				case 4:
				case 8:
					if (num6 >= (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions)
					{
						goto default;
					}
					goto case 11;
				case 3:
					intPtr2 = Marshal.AllocHGlobal(num4);
					num2 = 32;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7eea5fea1c65484982e26d7f6a0ceb69 != 0)
					{
						num2 = 36;
					}
					continue;
				case 5:
					intPtr4 = Marshal.AllocHGlobal(num11);
					num2 = 22;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e9dfee1e65d042e48cbd938650e0e4a5 != 0)
					{
						num2 = 23;
					}
					continue;
				case 37:
					num5++;
					num2 = 18;
					continue;
				case 29:
					if (b != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0302;
				case 9:
					throw new Exception("couldnt read NAME table. ERR CODE: " + ewCGadB1yQfLvaI7shl());
				case 45:
					if (iMAGE_DATA_DIRECTORY.VirtualAddress != 0)
					{
						int num12 = Marshal.SizeOf(typeof(InternalStructs.IMAGE_EXPORT_DIRECTORY));
						IntPtr intPtr5 = Marshal.AllocHGlobal(num12);
						if (!kmWZgI1asl(hProcess, hModule + iMAGE_DATA_DIRECTORY.VirtualAddress, intPtr5, (UIntPtr)(ulong)num12, ref zero))
						{
							oEb01nBHcWaWane7bqQ(intPtr5);
							throw new Exception("couldnt read IMAGE EXPORT DIRECTORY. ERR CODE: " + ewCGadB1yQfLvaI7shl());
						}
						iMAGE_EXPORT_DIRECTORY = Marshal.PtrToStructure<InternalStructs.IMAGE_EXPORT_DIRECTORY>(intPtr5);
						Marshal.FreeHGlobal(intPtr5);
						if (iMAGE_EXPORT_DIRECTORY.NumberOfNames != 0)
						{
							num2 = 31;
							continue;
						}
						return 0uL;
					}
					goto IL_04e9;
				case 41:
					Marshal.FreeHGlobal(intPtr);
					return result;
				case 25:
					if (num7 >= iMAGE_DATA_DIRECTORY.VirtualAddress)
					{
						num2 = 7;
						continue;
					}
					goto IL_0400;
				case 23:
					if (kmWZgI1asl(hProcess, hModule + iMAGE_EXPORT_DIRECTORY.AddressOfFunctions, intPtr4, (UIntPtr)(ulong)num11, ref zero))
					{
						array4 = new uint[iMAGE_EXPORT_DIRECTORY.NumberOfFunctions];
						num2 = 2;
					}
					else
					{
						num2 = 35;
					}
					continue;
				case 18:
				case 40:
					if (num5 < (int)iMAGE_EXPORT_DIRECTORY.NumberOfNames)
					{
						num2 = 27;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_22734a47d83541139171e7dc76c8ba33 != 0)
						{
							num2 = 33;
						}
						continue;
					}
					goto case 39;
				case 28:
					intPtr = Marshal.AllocHGlobal(num9);
					result = 0uL;
					num3 = 0;
					goto IL_04bf;
				case 1:
				case 33:
					array2[num5] = Marshal.PtrToStructure<InternalStructs.UINTRESULT>(intPtr2 + num5 * 4).Value;
					num = 37;
					break;
				case 30:
					Marshal.FreeHGlobal(intPtr3);
					num2 = 16;
					continue;
				case 7:
				{
					if (num7 >= iMAGE_DATA_DIRECTORY.VirtualAddress + iMAGE_DATA_DIRECTORY.Size)
					{
						goto IL_0400;
					}
					object obj = pvGjxqBzUud9qcq4jId(hProcess, hModule + num7);
					if (!KG4eL3jJcklRDhAu0Sm(obj, "."))
					{
						Marshal.FreeHGlobal(intPtr);
						throw new Exception("Couldnt the Forwarder info!");
					}
					array3 = (string[])Dm1kwnjNc26UnITgYNp(obj, new char[1] { '.' });
					num2 = 17;
					continue;
				}
				case 2:
					num6 = 0;
					num2 = 4;
					continue;
				case 36:
					if (kmWZgI1asl(hProcess, hModule + iMAGE_EXPORT_DIRECTORY.AddressOfNames, intPtr2, (UIntPtr)(ulong)num4, ref zero))
					{
						array2 = new uint[iMAGE_EXPORT_DIRECTORY.NumberOfNames];
						num5 = 0;
						num2 = 40;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 != 0)
						{
							num2 = 11;
						}
					}
					else
					{
						oEb01nBHcWaWane7bqQ(intPtr2);
						num2 = 9;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b == 0)
						{
							num2 = 3;
						}
					}
					continue;
				case 26:
					throw new Exception("couldnt read hModule is null or 0.");
				case 34:
					oEb01nBHcWaWane7bqQ(intPtr3);
					num2 = 15;
					continue;
				case 15:
					throw new Exception((string?)EDcfrRB4sKJT8Ghoe5Y("couldnt read ORD table. ERR CODE: ", ewCGadB1yQfLvaI7shl().ToString()));
				case 43:
					array = new ushort[iMAGE_EXPORT_DIRECTORY.NumberOfFunctions];
					num2 = 32;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 != 0)
					{
						num2 = 9;
					}
					continue;
				case 13:
					{
						if (!((string?)KLyiyrBn34RGpiBcOa2(intPtr) == FunctionName))
						{
							goto IL_0302;
						}
						goto case 25;
					}
					IL_0302:
					num3++;
					goto IL_04bf;
					IL_04bf:
					if (num3 >= array2.Length)
					{
						num2 = 10;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_95cdf70b94d54ad281e1bb9345539ee3 == 0)
						{
							num2 = 41;
						}
						continue;
					}
					goto case 20;
					IL_04e9:
					return 0uL;
					IL_0400:
					result = hModule + num7;
					goto case 41;
				}
				break;
			}
		}
	}

	public Utils64()
	{
		J5GYInjZEQyNmBSh2UY();
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_41e44edf6ce64e0eb8cbad8566262841 != 0)
		{
			num = 0;
		}
		switch (num)
		{
		case 0:
			break;
		}
	}

	internal static long BxW96rBsPRJJCoHVEQI(IntPtr P_0)
	{
		return (long)P_0;
	}

	internal static IntPtr YdFyYtBalhK1Mx0QFXV(int P_0)
	{
		return Marshal.AllocHGlobal(P_0);
	}

	internal static UIntPtr DQrcPfBlBTbGFXITvOF(ulong P_0)
	{
		return (UIntPtr)P_0;
	}

	internal static void oEb01nBHcWaWane7bqQ(IntPtr P_0)
	{
		Marshal.FreeHGlobal(P_0);
	}

	internal static bool re0o3BBvYUFgZ0S6ppj()
	{
		return NNwYyXB7Cu3rI8PQAC9 == null;
	}

	internal static Utils64 RkVQopB9tqxcvvIiDjP()
	{
		return NNwYyXB7Cu3rI8PQAC9;
	}

	internal static IntPtr eivggxB6oeByLSLVLXm(long P_0)
	{
		return (IntPtr)P_0;
	}

	internal static bool DBhHEOB2C1eSZcgY6ZC()
	{
		return Environment.Is64BitProcess;
	}

	internal static bool NvBTk0BOGUTqTDmMrko(IntPtr P_0, IntPtr P_1)
	{
		return P_0 == P_1;
	}

	internal static int ewCGadB1yQfLvaI7shl()
	{
		return Marshal.GetLastWin32Error();
	}

	internal static object EDcfrRB4sKJT8Ghoe5Y(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static Type xi1BReBRhZLTa5AUFJL(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static int ICaJegBXTGioccjPcq4(Type P_0)
	{
		return Marshal.SizeOf(P_0);
	}

	internal static IntPtr IdgLyxB5PwGHQpv8e5L(Type P_0, object P_1)
	{
		return Marshal.OffsetOf(P_0, (string)P_1);
	}

	internal static int Lxf0IbBm3unHtCFXYR1(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static UIntPtr xsyc3jBgkSo19aw81b1(uint P_0)
	{
		return (UIntPtr)P_0;
	}

	internal static object CgOTJsBTmm6uXFZMp9K(IntPtr P_0, int P_1)
	{
		return Marshal.PtrToStringUni(P_0, P_1);
	}

	internal static object e17jPOBIVgoBPRtAlr6(object P_0)
	{
		return ((string)P_0).ToLower();
	}

	internal static byte iR6fv1BQRHDSij6e1WV(IntPtr P_0)
	{
		return Marshal.ReadByte(P_0);
	}

	internal static ulong aMoScCBAQP8pGI7aCgU(IntPtr hProcess, ulong hModule)
	{
		return GetNtHeader64Addr(hProcess, hModule);
	}

	internal static IntPtr RVmwTXBtqPcLh9nrsZA(IntPtr P_0, int P_1)
	{
		return P_0 + P_1;
	}

	internal static object KLyiyrBn34RGpiBcOa2(IntPtr P_0)
	{
		return Marshal.PtrToStringAnsi(P_0);
	}

	internal static object pvGjxqBzUud9qcq4jId(IntPtr P_0, ulong P_1)
	{
		return vj6ZTopRxH(P_0, P_1);
	}

	internal static bool KG4eL3jJcklRDhAu0Sm(object P_0, object P_1)
	{
		return ((string)P_0).Contains((string)P_1);
	}

	internal static object Dm1kwnjNc26UnITgYNp(object P_0, object P_1)
	{
		return ((string)P_0).Split((char[]?)P_1);
	}

	internal static void J5GYInjZEQyNmBSh2UY()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}
}
