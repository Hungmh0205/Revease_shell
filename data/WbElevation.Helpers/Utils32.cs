using System;
using System.Linq;
using System.Runtime.InteropServices;
using Si44GQZjOZUo8y5CaTo;

namespace WbElevation.Helpers;

public static class Utils32
{
	internal static Utils32 Gv955ZBYbQMXNVg1eKx;

	public static string GetProcessDesktopName32(IntPtr hProcess)
	{
		if (eDAq3eBrAjcU2vjLUbS(hProcess, IntPtr.Zero))
		{
			return null;
		}
		InternalStructs.PROCESS_BASIC_INFORMATION structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
		uint num = (uint)Marshal.SizeOf(structure);
		int num2 = 3;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c != 0)
		{
			num2 = 6;
		}
		IntPtr intPtr2 = default(IntPtr);
		IntPtr intPtr = default(IntPtr);
		int num4 = default(int);
		UIntPtr zero = default(UIntPtr);
		InternalStructs32.RTL_USER_PROCESS_PARAMETERS32 rTL_USER_PROCESS_PARAMETERS = default(InternalStructs32.RTL_USER_PROCESS_PARAMETERS32);
		uint num5 = default(uint);
		IntPtr rTL = default(IntPtr);
		IntPtr intPtr3 = default(IntPtr);
		int num3 = default(int);
		while (true)
		{
			switch (num2)
			{
			case 7:
				if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, intPtr2, intPtr, (UIntPtr)(ulong)num4, ref zero))
				{
					num2 = 9;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 == 0)
					{
						num2 = 8;
					}
					continue;
				}
				break;
			case 9:
				rTL_USER_PROCESS_PARAMETERS = Marshal.PtrToStructure<InternalStructs32.RTL_USER_PROCESS_PARAMETERS32>(intPtr);
				nLHE6bBog5nlSYFoJ72(intPtr);
				num2 = 8;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 != 0)
				{
					num2 = 2;
				}
				continue;
			case 12:
				if (eZ256sZBphwC8Vs8tIx.sMyZejkm8J(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref structure, num, ref num5) != 0)
				{
					return null;
				}
				if (structure.PebBaseAddress == IntPtr.Zero)
				{
					int num6 = 5;
					num2 = num6;
				}
				else
				{
					rTL = InternalStructs32.GetRTL32(structure.PebBaseAddress);
					num2 = 4;
				}
				continue;
			case 6:
				num5 = 0u;
				num2 = 11;
				continue;
			case 10:
				Marshal.FreeHGlobal(intPtr3);
				return null;
			case 11:
				zero = UIntPtr.Zero;
				num2 = 12;
				continue;
			default:
			{
				IntPtr intPtr4 = Rm7NkRB0NBdZEijNMDR(num3);
				if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, rTL, intPtr4, (UIntPtr)(ulong)num3, ref zero))
				{
					nLHE6bBog5nlSYFoJ72(intPtr4);
					return null;
				}
				intPtr2 = (IntPtr)Marshal.PtrToStructure<InternalStructs.UINTRESULT>(intPtr4).Value;
				nLHE6bBog5nlSYFoJ72(intPtr4);
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd018eb9e3324d478731c8ed1ddea6ff == 0)
				{
					num2 = 1;
				}
				continue;
			}
			case 3:
				intPtr = Marshal.AllocHGlobal(num4);
				num2 = 7;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_41e44edf6ce64e0eb8cbad8566262841 == 0)
				{
					num2 = 4;
				}
				continue;
			case 5:
				return null;
			case 8:
				intPtr3 = Marshal.AllocHGlobal(rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length);
				if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Buffer, intPtr3, aHR8tpBqnqOKeLtXjO8(rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length), ref zero))
				{
					string result = Marshal.PtrToStringUni(intPtr3, rTL_USER_PROCESS_PARAMETERS.DesktopInfo.Length / 2);
					Marshal.FreeHGlobal(intPtr3);
					return result;
				}
				num2 = 10;
				continue;
			case 1:
				num4 = Marshal.SizeOf<InternalStructs32.RTL_USER_PROCESS_PARAMETERS32>();
				num2 = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1f921a523c5f41988c1bb05e57e0b410 != 0)
				{
					num2 = 2;
				}
				continue;
			case 4:
				num3 = Marshal.SizeOf(typeof(InternalStructs.UINTRESULT));
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_07570a67f7c34657baabba61a1113d08 == 0)
				{
					num2 = 0;
				}
				continue;
			case 2:
				break;
			}
			break;
		}
		Marshal.FreeHGlobal(intPtr);
		return null;
	}

	public static uint GetRemoteModuleHandle32Bit(IntPtr hProcess, string DllBaseName, int max_flink_count = 600)
	{
		int num = 23;
		IntPtr intPtr4 = default(IntPtr);
		InternalStructs32.LDR_DATA_TABLE_ENTRY32_SNAP lDR_DATA_TABLE_ENTRY32_SNAP = default(InternalStructs32.LDR_DATA_TABLE_ENTRY32_SNAP);
		IntPtr intPtr2 = default(IntPtr);
		IntPtr intPtr3 = default(IntPtr);
		int num6 = default(int);
		UIntPtr zero = default(UIntPtr);
		IntPtr intPtr5 = default(IntPtr);
		InternalStructs.PROCESS_BASIC_INFORMATION structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
		int num8 = default(int);
		IntPtr intPtr6 = default(IntPtr);
		uint result = default(uint);
		uint num7 = default(uint);
		uint num9 = default(uint);
		uint flink = default(uint);
		uint num5 = default(uint);
		uint num4 = default(uint);
		IntPtr intPtr = default(IntPtr);
		int num3 = default(int);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 27:
				{
					string text = Marshal.PtrToStringUni(intPtr4, lDR_DATA_TABLE_ENTRY32_SNAP.BaseDllName.Length / 2);
					nLHE6bBog5nlSYFoJ72(intPtr4);
					if (FnZyM3BCm4kULOfFHl9(text.ToLower(), ANRSwaBEAi1lR6HjHCK(DllBaseName)))
					{
						goto case 10;
					}
					goto case 14;
				}
				case 2:
					throw new Exception("couldnt read pLdrData. ERR CODE: " + Marshal.GetLastWin32Error());
				case 22:
					throw new Exception("The supplied hProcess is Null!");
				case 24:
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, intPtr2, intPtr3, gZFroHBevgdcNJANuKV((ulong)num6), ref zero))
					{
						intPtr5 = (IntPtr)Marshal.PtrToStructure<InternalStructs.UINTRESULT>(intPtr3).Value;
						Marshal.FreeHGlobal(intPtr3);
						num2 = 5;
						continue;
					}
					nLHE6bBog5nlSYFoJ72(intPtr3);
					throw new Exception((string?)Q2L8kqBw9oHsUGJRmVr("couldnt read pLdrData. ERR CODE: ", Marshal.GetLastWin32Error().ToString()));
				case 23:
					if (!(hProcess == IntPtr.Zero))
					{
						structure = default(InternalStructs.PROCESS_BASIC_INFORMATION);
						num2 = 19;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_54d89d72fec241e2bcded5d11fad4741 != 0)
						{
							num2 = 17;
						}
					}
					else
					{
						num2 = 22;
					}
					continue;
				case 3:
					throw new Exception("couldnt read ldr32. ERR CODE: " + Marshal.GetLastWin32Error());
				case 13:
					throw new Exception("couldnt read PBI. ERR CODE: " + num8);
				default:
					nLHE6bBog5nlSYFoJ72(intPtr6);
					num2 = 3;
					continue;
				case 10:
					result = lDR_DATA_TABLE_ENTRY32_SNAP.DllBase;
					num2 = 12;
					continue;
				case 11:
					num8 = eZ256sZBphwC8Vs8tIx.sMyZejkm8J(hProcess, InternalStructs.PROCESSINFOCLASS.ProcessBasicInformation, ref structure, num7, ref num9);
					if (num8 == 0)
					{
						if (eDAq3eBrAjcU2vjLUbS(structure.PebBaseAddress, IntPtr.Zero))
						{
							return 0u;
						}
						intPtr2 = sAuyGvBk5ID8t4pj52j(structure.PebBaseAddress);
						num2 = 16;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 == 0)
						{
							num2 = 16;
						}
						continue;
					}
					goto case 13;
				case 5:
					if (eDAq3eBrAjcU2vjLUbS(intPtr5, IntPtr.Zero))
					{
						return 0u;
					}
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, intPtr2, intPtr3, (UIntPtr)(ulong)num6, ref zero))
					{
						int num10 = cUyY0WBV8lejvRdfC7k(w7Gx6nBPwHseO0giBwJ(typeof(InternalStructs32.PEB_LDR_DATA32).TypeHandle));
						intPtr6 = Marshal.AllocHGlobal(num10);
						if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, intPtr5, intPtr6, gZFroHBevgdcNJANuKV((ulong)num10), ref zero))
						{
							InternalStructs32.PEB_LDR_DATA32 pEB_LDR_DATA = Marshal.PtrToStructure<InternalStructs32.PEB_LDR_DATA32>(intPtr6);
							Marshal.FreeHGlobal(intPtr6);
							flink = pEB_LDR_DATA.InLoadOrderModuleList.Flink;
							num2 = 8;
						}
						else
						{
							num2 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_89c7070af56a4aa08a61eabe6a1d6035 == 0)
							{
								num2 = 0;
							}
						}
					}
					else
					{
						Marshal.FreeHGlobal(intPtr3);
						num2 = 2;
					}
					continue;
				case 21:
					if (lDR_DATA_TABLE_ENTRY32_SNAP.BaseDllName.Length / 2 != zmmcMlBdwWMZyjmQWlO(DllBaseName))
					{
						goto case 14;
					}
					intPtr4 = Marshal.AllocHGlobal(lDR_DATA_TABLE_ENTRY32_SNAP.BaseDllName.Length);
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)lDR_DATA_TABLE_ENTRY32_SNAP.BaseDllName.Buffer, intPtr4, aHR8tpBqnqOKeLtXjO8(lDR_DATA_TABLE_ENTRY32_SNAP.BaseDllName.Length), ref zero))
					{
						goto case 27;
					}
					goto case 7;
				case 20:
					if (DllBaseName == null)
					{
						result = lDR_DATA_TABLE_ENTRY32_SNAP.DllBase;
						num2 = 25;
					}
					else
					{
						flink = lDR_DATA_TABLE_ENTRY32_SNAP.InLoadOrderLinks.Flink;
						num2 = 21;
					}
					continue;
				case 4:
					num9 = 0u;
					num2 = 18;
					continue;
				case 14:
				case 26:
					if (flink != num5)
					{
						num2 = 9;
						continue;
					}
					goto case 1;
				case 7:
					Marshal.FreeHGlobal(intPtr4);
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_898275628a3b43838501573598b6b1fd != 0)
					{
						num2 = 1;
					}
					continue;
				case 18:
					zero = UIntPtr.Zero;
					num2 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
					{
						num2 = 11;
					}
					continue;
				case 19:
					num7 = (uint)Marshal.SizeOf(structure);
					num2 = 4;
					continue;
				case 9:
					if (num4 >= max_flink_count)
					{
						num2 = 13;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_08155fd7a61e4e32942ac779c904a78e == 0)
						{
							num2 = 15;
						}
						continue;
					}
					num4++;
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)flink, intPtr, (UIntPtr)(ulong)num3, ref zero))
					{
						lDR_DATA_TABLE_ENTRY32_SNAP = Marshal.PtrToStructure<InternalStructs32.LDR_DATA_TABLE_ENTRY32_SNAP>(intPtr);
						num2 = 20;
						continue;
					}
					goto case 1;
				case 16:
					num6 = cUyY0WBV8lejvRdfC7k(w7Gx6nBPwHseO0giBwJ(typeof(InternalStructs.UINTRESULT).TypeHandle));
					intPtr3 = Rm7NkRB0NBdZEijNMDR(num6);
					num = 24;
					break;
				case 8:
					num5 = (uint)((int)intPtr2 + YeL3NiBDnT2CEjsMRxo(cJV3qwBWp2afe6wgjJ2(w7Gx6nBPwHseO0giBwJ(typeof(InternalStructs32.PEB_LDR_DATA32).TypeHandle), "InLoadOrderModuleList")));
					num3 = Marshal.SizeOf(w7Gx6nBPwHseO0giBwJ(typeof(InternalStructs32.LDR_DATA_TABLE_ENTRY32_SNAP).TypeHandle));
					num = 17;
					break;
				case 17:
					intPtr = Marshal.AllocHGlobal(num3);
					result = 0u;
					num4 = 0u;
					num2 = 26;
					continue;
				case 6:
					return result;
				case 1:
				case 12:
				case 15:
				case 25:
					nLHE6bBog5nlSYFoJ72(intPtr);
					num2 = 2;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
					{
						num2 = 6;
					}
					continue;
				}
				break;
			}
		}
	}

	private static string I1gZmcjZ4n(IntPtr P_0, IntPtr P_1)
	{
		string text = "";
		UIntPtr zero = UIntPtr.Zero;
		int num = 3;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 == 0)
		{
			num = 3;
		}
		IntPtr intPtr = default(IntPtr);
		byte b = default(byte);
		while (true)
		{
			switch (num)
			{
			case 3:
				intPtr = Rm7NkRB0NBdZEijNMDR(1);
				num = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 == 0)
				{
					num = 2;
				}
				break;
			case 4:
				if (b != 0)
				{
					string text2 = text;
					char c = (char)b;
					text = text2 + c;
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_81c45de01cdf4248b3316a1b18e0a4cd == 0)
					{
						num = 1;
					}
					break;
				}
				return text;
			default:
			{
				if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(P_0, P_1, intPtr, (UIntPtr)1uL, ref zero))
				{
					Marshal.FreeHGlobal(intPtr);
					throw new Exception((string?)Q2L8kqBw9oHsUGJRmVr("couldnt read AnsiString. ERR CODE: ", CfCvmaByyYR3WJA4AhD().ToString()));
				}
				b = Marshal.ReadByte(intPtr);
				int num2 = 4;
				num = num2;
				break;
			}
			case 1:
				P_1 = Da1bCRBxfC1gOQxqrMX(P_1, 1);
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_83c591c4e6b746a69296a1bf7af9b499 != 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	public static bool WriteBytesToProcess32(IntPtr handle, IntPtr address, byte[] data)
	{
		IntPtr intPtr = Rm7NkRB0NBdZEijNMDR(data.Length);
		Marshal.Copy(data, 0, intPtr, data.Length);
		IntPtr intPtr2;
		bool num = eZ256sZBphwC8Vs8tIx.OsDZEwfAEw(handle, address, intPtr, (IntPtr)data.Length, out intPtr2);
		Marshal.FreeHGlobal(intPtr);
		if (!num)
		{
			int num2 = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_dbe92a4d709649ae94af33da55439deb == 0)
			{
				num2 = 0;
			}
			switch (num2)
			{
			case 1:
				break;
			default:
				return false;
			}
		}
		return eDAq3eBrAjcU2vjLUbS(intPtr2, (IntPtr)data.Length);
	}

	public static uint GetNtHeader32Addr(IntPtr hProcess, uint hModule)
	{
		int num = 3;
		int num2 = num;
		int num3 = default(int);
		IntPtr intPtr = default(IntPtr);
		InternalStructs.IMAGE_DOS_HEADER iMAGE_DOS_HEADER = default(InternalStructs.IMAGE_DOS_HEADER);
		while (true)
		{
			switch (num2)
			{
			case 3:
				num3 = cUyY0WBV8lejvRdfC7k(typeof(InternalStructs.IMAGE_DOS_HEADER));
				num2 = 2;
				break;
			case 1:
				throw new Exception("couldnt read DosHeader. ERR CODE: " + Marshal.GetLastWin32Error());
			default:
				nLHE6bBog5nlSYFoJ72(intPtr);
				return hModule + (uint)iMAGE_DOS_HEADER.e_lfanew;
			case 2:
			{
				intPtr = Marshal.AllocHGlobal(num3);
				UIntPtr zero = UIntPtr.Zero;
				if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)hModule, intPtr, gZFroHBevgdcNJANuKV((ulong)num3), ref zero))
				{
					iMAGE_DOS_HEADER = Marshal.PtrToStructure<InternalStructs.IMAGE_DOS_HEADER>(intPtr);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75b364a9cc84cb6bf86157be33c465a == 0)
					{
						num2 = 0;
					}
				}
				else
				{
					Marshal.FreeHGlobal(intPtr);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bc8c911f8f2346de9dd3c373f7362709 == 0)
					{
						num2 = 1;
					}
				}
				break;
			}
			}
		}
	}

	public static InternalStructs32.IMAGE_NT_HEADERS32 GetNtHeader32(IntPtr hProcess, uint hModule)
	{
		int num = 2;
		int num2 = num;
		int num3 = default(int);
		UIntPtr zero = default(UIntPtr);
		while (true)
		{
			switch (num2)
			{
			case 1:
				num3 = Marshal.SizeOf(typeof(InternalStructs32.IMAGE_NT_HEADERS32));
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_48b49a19c588467ea8af58d6e35e3a2e == 0)
				{
					num2 = 0;
				}
				continue;
			case 2:
				zero = UIntPtr.Zero;
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8a169cd933d7455b80de4a451953602a == 0)
				{
					num2 = 0;
				}
				continue;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(num3);
			if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)GetNtHeader32Addr(hProcess, hModule), intPtr, gZFroHBevgdcNJANuKV((ulong)num3), ref zero))
			{
				nLHE6bBog5nlSYFoJ72(intPtr);
				throw new Exception("couldnt read NTHeader. ERR CODE: " + CfCvmaByyYR3WJA4AhD());
			}
			InternalStructs32.IMAGE_NT_HEADERS32 result = Marshal.PtrToStructure<InternalStructs32.IMAGE_NT_HEADERS32>(intPtr);
			nLHE6bBog5nlSYFoJ72(intPtr);
			return result;
		}
	}

	public static uint GetRemoteProcAddress32Bit(IntPtr hProcess, uint hModule, string FunctionName)
	{
		int num = 40;
		IntPtr intPtr = default(IntPtr);
		int num5 = default(int);
		int num8 = default(int);
		IntPtr intPtr3 = default(IntPtr);
		InternalStructs.IMAGE_EXPORT_DIRECTORY iMAGE_EXPORT_DIRECTORY = default(InternalStructs.IMAGE_EXPORT_DIRECTORY);
		int num9 = default(int);
		InternalStructs.IMAGE_DATA_DIRECTORY iMAGE_DATA_DIRECTORY = default(InternalStructs.IMAGE_DATA_DIRECTORY);
		UIntPtr zero = default(UIntPtr);
		int num13 = default(int);
		IntPtr intPtr4 = default(IntPtr);
		IntPtr intPtr2 = default(IntPtr);
		uint result = default(uint);
		ushort[] array4 = default(ushort[]);
		IntPtr intPtr5 = default(IntPtr);
		uint[] array3 = default(uint[]);
		uint[] array2 = default(uint[]);
		uint num12 = default(uint);
		int num11 = default(int);
		int num3 = default(int);
		string dllBaseName = default(string);
		string text = default(string);
		int num4 = default(int);
		byte b = default(byte);
		int num6 = default(int);
		string[] array = default(string[]);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 26:
					intPtr = Marshal.AllocHGlobal(num5);
					num2 = 20;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cdfe9de390644242b1462b6aba1f9268 == 0)
					{
						num2 = 17;
					}
					continue;
				case 16:
					num8++;
					num2 = 12;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb != 0)
					{
						num2 = 9;
					}
					continue;
				default:
					nLHE6bBog5nlSYFoJ72(intPtr3);
					num2 = 7;
					continue;
				case 38:
					Marshal.FreeHGlobal(intPtr3);
					num2 = 29;
					continue;
				case 22:
					Marshal.FreeHGlobal(intPtr);
					if (iMAGE_EXPORT_DIRECTORY.NumberOfNames != 0)
					{
						num2 = 11;
						continue;
					}
					goto case 2;
				case 23:
					num9 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfNames * cUyY0WBV8lejvRdfC7k(typeof(int));
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f0a1122ff6a749eab0be76c7836c0d59 != 0)
					{
						num2 = 0;
					}
					continue;
				case 20:
					if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, yuCWajBhPEIdR0cQt0A(hModule + iMAGE_DATA_DIRECTORY.VirtualAddress), intPtr, gZFroHBevgdcNJANuKV((ulong)num5), ref zero))
					{
						num2 = 24;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_898275628a3b43838501573598b6b1fd == 0)
						{
							num2 = 7;
						}
					}
					else
					{
						iMAGE_EXPORT_DIRECTORY = Marshal.PtrToStructure<InternalStructs.IMAGE_EXPORT_DIRECTORY>(intPtr);
						num2 = 22;
					}
					continue;
				case 32:
				case 35:
					if (num13 >= (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions)
					{
						num2 = 14;
						continue;
					}
					goto case 28;
				case 43:
					if (iMAGE_DATA_DIRECTORY.Size == 0 || iMAGE_DATA_DIRECTORY.VirtualAddress == 0)
					{
						return 0u;
					}
					num5 = Marshal.SizeOf(w7Gx6nBPwHseO0giBwJ(typeof(InternalStructs.IMAGE_EXPORT_DIRECTORY).TypeHandle));
					num2 = 22;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d141720b702640f2ae2fd074ceaf7beb == 0)
					{
						num2 = 26;
					}
					continue;
				case 36:
					Marshal.FreeHGlobal(intPtr4);
					num2 = 5;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 != 0)
					{
						num2 = 6;
					}
					continue;
				case 27:
					Marshal.FreeHGlobal(intPtr2);
					num2 = 22;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a87654cc340049c4956efba28ed423ae != 0)
					{
						num2 = 31;
					}
					continue;
				case 21:
					num13 = 0;
					num2 = 35;
					continue;
				case 13:
					result = 0u;
					num2 = 33;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 == 0)
					{
						num2 = 31;
					}
					continue;
				case 6:
					throw new Exception("couldnt read ORD table. ERR CODE: " + CfCvmaByyYR3WJA4AhD());
				case 28:
					array4[num13] = Marshal.PtrToStructure<InternalStructs.USHORTRESULT>(Da1bCRBxfC1gOQxqrMX(intPtr4, num13 * 2)).Value;
					num13++;
					num2 = 32;
					continue;
				case 31:
					return result;
				case 12:
					if (num8 >= (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions)
					{
						Marshal.FreeHGlobal(intPtr5);
						num2 = 41;
						continue;
					}
					array3[num8] = Marshal.PtrToStructure<InternalStructs.UINTRESULT>(intPtr5 + num8 * 4).Value;
					num2 = 7;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_41e44edf6ce64e0eb8cbad8566262841 != 0)
					{
						num2 = 16;
					}
					continue;
				case 4:
					intPtr3 = Rm7NkRB0NBdZEijNMDR(num9);
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)(hModule + iMAGE_EXPORT_DIRECTORY.AddressOfNames), intPtr3, (UIntPtr)(ulong)num9, ref zero))
					{
						array2 = new uint[iMAGE_EXPORT_DIRECTORY.NumberOfNames];
						num2 = 18;
						continue;
					}
					goto default;
				case 17:
					result = hModule + num12;
					num2 = 27;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_472cc26fc48b4b2d902359cfa0358623 == 0)
					{
						num2 = 1;
					}
					continue;
				case 33:
					num11 = 0;
					num2 = 9;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 != 0)
					{
						num2 = 3;
					}
					continue;
				case 7:
					throw new Exception("couldnt read NAME table. ERR CODE: " + Marshal.GetLastWin32Error());
				case 25:
				{
					InternalStructs32.IMAGE_NT_HEADERS32 ntHeader = GetNtHeader32(hProcess, hModule);
					int num10 = 0;
					iMAGE_DATA_DIRECTORY = ntHeader.OptionalHeader.DataDirectory[num10];
					num2 = 43;
					continue;
				}
				case 39:
					throw new Exception("couldnt read hModule is null or 0.");
				case 34:
					nLHE6bBog5nlSYFoJ72(intPtr2);
					throw new Exception("Ordinal forwarder function is not supported at this time!");
				case 10:
					array2[num3] = Marshal.PtrToStructure<InternalStructs.UINTRESULT>(Da1bCRBxfC1gOQxqrMX(intPtr3, num3 * 4)).Value;
					num3++;
					goto case 5;
				case 5:
					if (num3 < (int)iMAGE_EXPORT_DIRECTORY.NumberOfNames)
					{
						num2 = 10;
						continue;
					}
					goto case 38;
				case 3:
				{
					uint remoteModuleHandle32Bit = GetRemoteModuleHandle32Bit(hProcess, dllBaseName);
					if (remoteModuleHandle32Bit == 0)
					{
						nLHE6bBog5nlSYFoJ72(intPtr2);
						throw new Exception("Couldnt the Forwarder dll!");
					}
					return GetRemoteProcAddress32Bit(hProcess, remoteModuleHandle32Bit, text);
				}
				case 9:
				case 42:
					if (num11 >= array2.Length)
					{
						goto case 27;
					}
					if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)(hModule + array2[num11]), intPtr2, gZFroHBevgdcNJANuKV((ulong)num4), ref zero))
					{
						Marshal.FreeHGlobal(intPtr2);
						throw new Exception((string?)Q2L8kqBw9oHsUGJRmVr("couldnt read name buffer. ERR CODE: ", Marshal.GetLastWin32Error().ToString()));
					}
					b = Marshal.ReadByte(intPtr2 + num4 - 2);
					if (AeZ1rcBbsw8LbIDfEmc(rqDWhiBFXnhkLMomfL5(Da1bCRBxfC1gOQxqrMX(intPtr2, num4), 1)) == 0)
					{
						num = 8;
						break;
					}
					goto IL_07e3;
				case 19:
					if (eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, (IntPtr)(hModule + iMAGE_EXPORT_DIRECTORY.AddressOfNameOrdinals), intPtr4, gZFroHBevgdcNJANuKV((ulong)num6), ref zero))
					{
						array4 = new ushort[iMAGE_EXPORT_DIRECTORY.NumberOfFunctions];
						num2 = 7;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cfb2a9c9b9124094b466734214b8cc10 != 0)
						{
							num2 = 21;
						}
					}
					else
					{
						num2 = 36;
					}
					continue;
				case 29:
					num4 = zmmcMlBdwWMZyjmQWlO(FunctionName) + 1;
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0cba34d5b965485a904db017511b8e9b == 0)
					{
						num2 = 1;
					}
					continue;
				case 15:
					num12 = array3[array4[num11]];
					if (Marshal.PtrToStringAnsi(intPtr2) == FunctionName)
					{
						if (num12 >= iMAGE_DATA_DIRECTORY.VirtualAddress)
						{
							if (num12 >= iMAGE_DATA_DIRECTORY.VirtualAddress + iMAGE_DATA_DIRECTORY.Size)
							{
								num2 = 17;
								continue;
							}
							string text2 = I1gZmcjZ4n(hProcess, (IntPtr)(hModule + num12));
							if (!text2.Contains("."))
							{
								nLHE6bBog5nlSYFoJ72(intPtr2);
								throw new Exception("Couldnt the Forwarder info!");
							}
							array = text2.Split(new char[1] { '.' });
							dllBaseName = (string)Q2L8kqBw9oHsUGJRmVr(jY7eD4BcEVLPXHn8MXj(".", array.Take(array.Length - 1).ToArray()), ".dll");
							num2 = 13;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a != 0)
							{
								num2 = 30;
							}
							continue;
						}
						goto case 17;
					}
					goto IL_07e3;
				case 40:
					if (hModule != 0)
					{
						zero = UIntPtr.Zero;
						num2 = 10;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_938cb90b2e4f4c8b886168c43f551b4d == 0)
						{
							num2 = 25;
						}
					}
					else
					{
						num2 = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_07570a67f7c34657baabba61a1113d08 != 0)
						{
							num2 = 39;
						}
					}
					continue;
				case 2:
					return 0u;
				case 11:
				{
					int num7 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions * cUyY0WBV8lejvRdfC7k(w7Gx6nBPwHseO0giBwJ(typeof(int).TypeHandle));
					intPtr5 = Rm7NkRB0NBdZEijNMDR(num7);
					if (!eZ256sZBphwC8Vs8tIx.IiAZovPRES(hProcess, yuCWajBhPEIdR0cQt0A(hModule + iMAGE_EXPORT_DIRECTORY.AddressOfFunctions), intPtr5, (UIntPtr)(ulong)num7, ref zero))
					{
						Marshal.FreeHGlobal(intPtr5);
						num2 = 37;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a1e8f5474e7a4cc88e7b7e56eb832d22 == 0)
						{
							num2 = 5;
						}
						continue;
					}
					array3 = new uint[iMAGE_EXPORT_DIRECTORY.NumberOfFunctions];
					num8 = 0;
					goto case 12;
				}
				case 41:
					num6 = (int)iMAGE_EXPORT_DIRECTORY.NumberOfFunctions * Marshal.SizeOf(typeof(short));
					intPtr4 = Marshal.AllocHGlobal(num6);
					num2 = 19;
					continue;
				case 14:
					Marshal.FreeHGlobal(intPtr4);
					num2 = 23;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0cba34d5b965485a904db017511b8e9b != 0)
					{
						num2 = 16;
					}
					continue;
				case 30:
					text = array[^1];
					if (!text.Contains("#"))
					{
						num2 = 3;
						continue;
					}
					goto case 34;
				case 8:
					if (b != 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_07e3;
				case 1:
					intPtr2 = Rm7NkRB0NBdZEijNMDR(num4);
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_32a0acd33c194fc19bcf3385586eaf76 != 0)
					{
						num2 = 13;
					}
					continue;
				case 24:
					Marshal.FreeHGlobal(intPtr);
					throw new Exception((string?)Q2L8kqBw9oHsUGJRmVr("couldnt read IMAGE EXPORT DIRECTORY. ERR CODE: ", CfCvmaByyYR3WJA4AhD().ToString()));
				case 18:
					num3 = 0;
					num = 5;
					break;
				case 37:
					{
						throw new Exception((string?)Q2L8kqBw9oHsUGJRmVr("couldnt read RVA table. ERR CODE: ", CfCvmaByyYR3WJA4AhD().ToString()));
					}
					IL_07e3:
					num11++;
					num2 = 37;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bc8c911f8f2346de9dd3c373f7362709 == 0)
					{
						num2 = 42;
					}
					continue;
				}
				break;
			}
		}
	}

	internal static bool eDAq3eBrAjcU2vjLUbS(IntPtr P_0, IntPtr P_1)
	{
		return P_0 == P_1;
	}

	internal static IntPtr Rm7NkRB0NBdZEijNMDR(int P_0)
	{
		return Marshal.AllocHGlobal(P_0);
	}

	internal static void nLHE6bBog5nlSYFoJ72(IntPtr P_0)
	{
		Marshal.FreeHGlobal(P_0);
	}

	internal static UIntPtr aHR8tpBqnqOKeLtXjO8(uint P_0)
	{
		return (UIntPtr)P_0;
	}

	internal static bool ktkhxcBf82sNJMIc0VY()
	{
		return Gv955ZBYbQMXNVg1eKx == null;
	}

	internal static Utils32 znVqAPB3J3P619QfPMU()
	{
		return Gv955ZBYbQMXNVg1eKx;
	}

	internal static IntPtr sAuyGvBk5ID8t4pj52j(IntPtr addr)
	{
		return InternalStructs32.GetLdr32(addr);
	}

	internal static Type w7Gx6nBPwHseO0giBwJ(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	internal static int cUyY0WBV8lejvRdfC7k(Type P_0)
	{
		return Marshal.SizeOf(P_0);
	}

	internal static UIntPtr gZFroHBevgdcNJANuKV(ulong P_0)
	{
		return (UIntPtr)P_0;
	}

	internal static object Q2L8kqBw9oHsUGJRmVr(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static IntPtr cJV3qwBWp2afe6wgjJ2(Type P_0, object P_1)
	{
		return Marshal.OffsetOf(P_0, (string)P_1);
	}

	internal static int YeL3NiBDnT2CEjsMRxo(IntPtr P_0)
	{
		return (int)P_0;
	}

	internal static int zmmcMlBdwWMZyjmQWlO(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static object ANRSwaBEAi1lR6HjHCK(object P_0)
	{
		return ((string)P_0).ToLower();
	}

	internal static bool FnZyM3BCm4kULOfFHl9(object P_0, object P_1)
	{
		return (string?)P_0 == (string?)P_1;
	}

	internal static int CfCvmaByyYR3WJA4AhD()
	{
		return Marshal.GetLastWin32Error();
	}

	internal static IntPtr Da1bCRBxfC1gOQxqrMX(IntPtr P_0, int P_1)
	{
		return P_0 + P_1;
	}

	internal static IntPtr yuCWajBhPEIdR0cQt0A(long P_0)
	{
		return (IntPtr)P_0;
	}

	internal static IntPtr rqDWhiBFXnhkLMomfL5(IntPtr P_0, int P_1)
	{
		return P_0 - P_1;
	}

	internal static byte AeZ1rcBbsw8LbIDfEmc(IntPtr P_0)
	{
		return Marshal.ReadByte(P_0);
	}

	internal static object jY7eD4BcEVLPXHn8MXj(object P_0, object P_1)
	{
		return string.Join((string?)P_0, (string?[])P_1);
	}
}
