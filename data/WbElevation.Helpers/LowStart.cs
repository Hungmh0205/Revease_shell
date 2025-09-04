using System;
using System.Runtime.InteropServices;

namespace WbElevation.Helpers;

public static class LowStart
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct VYwZRG8EsaWClhfHuKJ
	{
		public int SS08CGPlDA;

		public string peO8yywpuu;

		public string cnS8xtKxWc;

		public string wcg8hI8c1F;

		public uint jYv8FfsGKq;

		public uint vZw8bBKjg4;

		public uint Syk8c6Eljy;

		public uint x9X87HLiht;

		public uint EVk8vtfVZC;

		public uint yjQ89RW2v3;

		public uint WiL8sfBfmp;

		public uint p398acE0BI;

		public short gjG8l8NLPd;

		public short plf8HsxM07;

		public IntPtr z3e863rFXr;

		public IntPtr W0u820loDN;

		public IntPtr l6v8OH6yHk;

		public IntPtr xiC81eLmmg;
	}

	private struct jqwKKb84WT3vbYxW2Cy
	{
		public IntPtr tQ48RRIjAo;

		public IntPtr iFG8XH8amf;

		public uint yqG85Lj2S6;

		public uint K9E8mQPAUp;
	}

	private struct aC3BSq8gRF0mQdbfqer
	{
		public FfhyH48IjR7f8YpVAJM q8U8THhjEE;
	}

	private struct FfhyH48IjR7f8YpVAJM
	{
		public IntPtr Y6Y8QhaFnl;

		public int GYk8AbVwDr;
	}

	private static LowStart bEoweUjue7K9MjhO5C6;

	[DllImport("advapi32.dll", EntryPoint = "SaferCreateLevel", SetLastError = true)]
	private static extern bool fqRZIZ6kw0(uint P_0, uint P_1, uint P_2, out IntPtr P_3, IntPtr P_4);

	[DllImport("advapi32.dll", EntryPoint = "SaferComputeTokenFromLevel", SetLastError = true)]
	private static extern bool xKXZQhfQRl(IntPtr P_0, IntPtr P_1, out IntPtr P_2, uint P_3, IntPtr P_4);

	[DllImport("advapi32.dll", EntryPoint = "SaferCloseLevel", SetLastError = true)]
	private static extern bool HUfZA305tJ(IntPtr P_0);

	[DllImport("advapi32.dll", EntryPoint = "ConvertStringSidToSid", SetLastError = true)]
	private static extern bool YDpZteJiB4(string P_0, out IntPtr P_1);

	[DllImport("advapi32.dll", EntryPoint = "SetTokenInformation", SetLastError = true)]
	private static extern bool IgRZnr69X8(IntPtr P_0, int P_1, IntPtr P_2, int P_3);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateProcessAsUser", SetLastError = true)]
	private static extern bool wQNZzMDfeQ(IntPtr P_0, string P_1, string P_2, IntPtr P_3, IntPtr P_4, bool P_5, uint P_6, IntPtr P_7, string P_8, ref VYwZRG8EsaWClhfHuKJ P_9, out jqwKKb84WT3vbYxW2Cy P_10);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	private static extern bool XjnuJhQlCP(IntPtr P_0);

	private static int XXhuNJPleO(IntPtr P_0)
	{
		return Marshal.ReadByte(P_0, 1) * 4 + 8;
	}

	public static bool StartBrowserWithLowIntegrity(string desktopName, string commandLine, out int processId)
	{
		processId = 0;
		bool result = default(bool);
		try
		{
			IntPtr intPtr2;
			int num;
			if (fqRZIZ6kw0(1u, 131072u, 0u, out var intPtr, IntPtr.Zero))
			{
				if (!xKXZQhfQRl(intPtr, IntPtr.Zero, out intPtr2, 0u, IntPtr.Zero))
				{
					num = 8;
					goto IL_0044;
				}
				goto IL_01b4;
			}
			result = false;
			goto end_IL_0023;
			IL_02cf:
			IntPtr intPtr3 = default(IntPtr);
			aC3BSq8gRF0mQdbfqer structure = new aC3BSq8gRF0mQdbfqer
			{
				q8U8THhjEE = new FfhyH48IjR7f8YpVAJM
				{
					Y6Y8QhaFnl = intPtr3,
					GYk8AbVwDr = 32
				}
			};
			int num2 = Marshal.SizeOf<aC3BSq8gRF0mQdbfqer>() + ikdSe0jMY00btooyq22(intPtr3);
			IntPtr intPtr4 = FQI0UAjK0oa6S9iohV3(num2);
			Marshal.StructureToPtr(structure, intPtr4, fDeleteOld: false);
			num = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 != 0)
			{
				num = 0;
			}
			goto IL_0044;
			IL_01b4:
			HUfZA305tJ(intPtr);
			if (!YDpZteJiB4("S-1-16-8192", out intPtr3))
			{
				XjnuJhQlCP(intPtr2);
				num = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_898275628a3b43838501573598b6b1fd == 0)
				{
					num = 3;
				}
				goto IL_0044;
			}
			goto IL_02cf;
			IL_0044:
			VYwZRG8EsaWClhfHuKJ vYwZRG8EsaWClhfHuKJ2 = default(VYwZRG8EsaWClhfHuKJ);
			VYwZRG8EsaWClhfHuKJ vYwZRG8EsaWClhfHuKJ = default(VYwZRG8EsaWClhfHuKJ);
			while (true)
			{
				int num4;
				switch (num)
				{
				case 9:
					break;
				case 14:
					vYwZRG8EsaWClhfHuKJ2.gjG8l8NLPd = 0;
					num = 11;
					continue;
				case 10:
					vYwZRG8EsaWClhfHuKJ2.cnS8xtKxWc = desktopName;
					num = 5;
					continue;
				case 13:
					vYwZRG8EsaWClhfHuKJ2.SS08CGPlDA = Marshal.SizeOf<VYwZRG8EsaWClhfHuKJ>();
					num = 9;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a7ae1cef57e24e9d94d8494b0bc32582 == 0)
					{
						num = 10;
					}
					continue;
				case 11:
					vYwZRG8EsaWClhfHuKJ = vYwZRG8EsaWClhfHuKJ2;
					num4 = 2;
					goto IL_0040;
				case 7:
					goto IL_01b4;
				case 3:
					result = false;
					break;
				case 12:
					break;
				case 1:
					result = false;
					num = 12;
					continue;
				default:
					goto IL_01e0;
				case 8:
					HUfZA305tJ(intPtr);
					result = false;
					num4 = 9;
					goto IL_0040;
				case 5:
					vYwZRG8EsaWClhfHuKJ2.p398acE0BI = 1u;
					num4 = 14;
					goto IL_0040;
				case 6:
					h6FIHpjScrOmCf2RMvt(intPtr4);
					XjnuJhQlCP(intPtr2);
					num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cc93cdf3dc534c3dab3dc33b179b0d49 != 0)
					{
						num = 1;
					}
					continue;
				case 4:
					goto IL_02cf;
				case 2:
					{
						jqwKKb84WT3vbYxW2Cy jqwKKb84WT3vbYxW2Cy;
						bool num3 = wQNZzMDfeQ(intPtr2, null, commandLine, IntPtr.Zero, IntPtr.Zero, _0020: false, 16u, IntPtr.Zero, null, ref vYwZRG8EsaWClhfHuKJ, out jqwKKb84WT3vbYxW2Cy);
						if (num3)
						{
							processId = (int)jqwKKb84WT3vbYxW2Cy.yqG85Lj2S6;
							XjnuJhQlCP(jqwKKb84WT3vbYxW2Cy.tQ48RRIjAo);
							XjnuJhQlCP(jqwKKb84WT3vbYxW2Cy.iFG8XH8amf);
						}
						XjnuJhQlCP(intPtr2);
						result = num3;
						break;
					}
					IL_0040:
					num = num4;
					continue;
				}
				break;
				IL_01e0:
				if (!IgRZnr69X8(intPtr2, 25, intPtr4, num2))
				{
					num = 6;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 == 0)
					{
						num = 5;
					}
					continue;
				}
				Marshal.FreeHGlobal(intPtr4);
				vYwZRG8EsaWClhfHuKJ2 = default(VYwZRG8EsaWClhfHuKJ);
				num = 13;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_94a30ecfe108445793116c16689f40cf == 0)
				{
					num = 4;
				}
			}
			end_IL_0023:;
		}
		catch (Exception)
		{
			result = false;
			int num5 = 0;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bce4b204c5eb439e85306ab3613964ca != 0)
			{
				num5 = 0;
			}
			switch (num5)
			{
			case 0:
				break;
			}
		}
		return result;
	}

	internal static bool h2Yv4QjiwJvHn7bRM00()
	{
		return bEoweUjue7K9MjhO5C6 == null;
	}

	internal static LowStart PLeGdhj8cK3PuTO2Zw8()
	{
		return bEoweUjue7K9MjhO5C6;
	}

	internal static int ikdSe0jMY00btooyq22(IntPtr P_0)
	{
		return XXhuNJPleO(P_0);
	}

	internal static IntPtr FQI0UAjK0oa6S9iohV3(int P_0)
	{
		return Marshal.AllocHGlobal(P_0);
	}

	internal static void h6FIHpjScrOmCf2RMvt(IntPtr P_0)
	{
		Marshal.FreeHGlobal(P_0);
	}
}
