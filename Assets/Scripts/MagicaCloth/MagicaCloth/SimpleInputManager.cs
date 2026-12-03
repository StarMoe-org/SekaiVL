using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace MagicaCloth
{
	public class SimpleInputManager : CreateSingleton<SimpleInputManager>
	{
		private const int MaxFinger = 3;

		public float tapRadiusCm = 0.5f;

		public float flickRangeCm = 0.01f;

		public float flickCheckSpeed = 1f;

		public float mouseWheelSpeed = 5f;

		private int mainFingerId = -1;

		private int subFingerId = -1;

		private global::UnityEngine.Vector2[] downPos;

		private global::UnityEngine.Vector2[] lastPos;

		private global::UnityEngine.Vector2[] flickDownPos;

		private float[] flickDownTime;

		private float lastTime;

		private bool mobilePlatform;

		private bool[] mouseDown;

		private global::UnityEngine.Vector2[] mouseOldMovePos;

		private float screenDpi;

		private float screenDpc;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> OnTouchDown;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> OnTouchMove;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> OnDoubleTouchMove;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> OnTouchUp;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> OnTouchMoveCancel;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> OnTouchTap;

		public static global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> OnTouchFlick;

		public static global::UnityEngine.Events.UnityAction<float, float> OnTouchPinch;

		public static global::UnityEngine.Events.UnityAction OnBackButton;

		public static float ScreenDpi => CreateSingleton<SimpleInputManager>.Instance.screenDpi;

		public static float ScreenDpc => CreateSingleton<SimpleInputManager>.Instance.screenDpc;

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			CreateSingleton<SimpleInputManager>.InitMember();
		}

		protected override void InitSingleton()
		{
			float dpi = global::UnityEngine.Screen.dpi;
			screenDpi = ((dpi != 0f) ? dpi : 96f);
			screenDpc = ((dpi != 0f) ? dpi : 96f) / 2.54f;
			downPos = new global::UnityEngine.Vector2[3];
			lastPos = new global::UnityEngine.Vector2[3];
			flickDownPos = new global::UnityEngine.Vector2[3];
			flickDownTime = new float[3];
			mouseDown = new bool[3];
			mouseOldMovePos = new global::UnityEngine.Vector2[3];
			AllResetTouchInfo();
			mobilePlatform = global::UnityEngine.Application.isMobilePlatform;
		}

		private void Update()
		{
			if (mobilePlatform)
			{
				UpdateMobile();
			}
			else
			{
				UpdateMouse();
			}
		}

		private void CalcScreenDpi()
		{
			float dpi = global::UnityEngine.Screen.dpi;
			screenDpi = ((dpi != 0f) ? dpi : 96f);
			screenDpc = ((dpi != 0f) ? dpi : 96f) / 2.54f;
		}

		private void AllResetTouchInfo()
		{
			bool[] array = mouseDown;
			mainFingerId = -1;
			subFingerId = -1;
			int num = array.Length;
			long num2 = 0L;
			int num3 = -32;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num3 + 32L)] = false;
				if (num2 + 1L == 3L)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public int GetTouchCount()
		{
			return global::UnityEngine.Input.touchCount;
		}

		public bool IsUI()
		{
			bool flag = mobilePlatform;
			global::UnityEngine.EventSystems.EventSystem current = global::UnityEngine.EventSystems.EventSystem.current;
			if (flag)
			{
				return current.IsPointerOverGameObject(global::UnityEngine.Input.GetTouch(0).fingerId);
			}
			return current.IsPointerOverGameObject();
		}

		private void UpdateMobile()
		{
			int touchCount = global::UnityEngine.Input.touchCount;
			if (touchCount != 0)
			{
				if (touchCount < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					global::UnityEngine.Touch touch = global::UnityEngine.Input.GetTouch(num);
					int fingerId = touch.fingerId;
					global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> unityAction;
					if (fingerId <= 1)
					{
						if (touch.phase != global::UnityEngine.TouchPhase.Began)
						{
							if (touch.phase == global::UnityEngine.TouchPhase.Moved)
							{
								if ((uint)mainFingerId >> 31 << 31 == 0)
								{
									if ((uint)subFingerId >> 31 << 31 == 0)
									{
										float num2 = global::UnityEngine.Vector2.zero.x;
										float num3 = global::UnityEngine.Vector2.zero.y;
										int num4 = 0;
										int num5 = 0;
										float num6 = num3;
										float num7 = num2;
										float num8 = num3;
										float num9 = num3;
										float num10 = num2;
										float num11 = num2;
										while (true)
										{
											global::UnityEngine.Touch touch2 = global::UnityEngine.Input.GetTouch(num4);
											if (mainFingerId == touch2.fingerId)
											{
												global::UnityEngine.Vector2 position = touch2.position;
												global::UnityEngine.Vector2 deltaPosition = touch2.deltaPosition;
												float y = position.y;
												float x = position.x;
												float y2 = deltaPosition.y;
												num10 = deltaPosition.x;
												num8 = y2;
												num2 = x;
												num3 = y;
											}
											else
											{
												if (subFingerId != touch2.fingerId)
												{
													goto IL_030a;
												}
												global::UnityEngine.Vector2 position2 = touch2.position;
												global::UnityEngine.Vector2 deltaPosition2 = touch2.deltaPosition;
												float y3 = position2.y;
												float x2 = position2.x;
												float y4 = deltaPosition2.y;
												num11 = deltaPosition2.x;
												num9 = y4;
												num7 = x2;
												num6 = y3;
											}
											num5++;
											IL_030a:
											if (touchCount == num4 + 1)
											{
												break;
											}
											num4++;
										}
										if (num5 == 2)
										{
											float num12 = screenDpc;
											float deltaTime = global::UnityEngine.Time.deltaTime;
											int width = global::UnityEngine.Screen.width;
											int height = global::UnityEngine.Screen.height;
											float deltaTime2 = global::UnityEngine.Time.deltaTime;
											OnTouchPinch?.Invoke(((float)global::System.Math.Sqrt((num3 - num6) * (num3 - num6) + (num2 - num7) * (num2 - num7)) - (float)global::System.Math.Sqrt((num3 - num8 - (num6 - num9)) * (num3 - num8 - (num6 - num9)) + (num2 - num10 - (num7 - num11)) * (num2 - num10 - (num7 - num11)))) / (float)(height + width) * 0.5f / deltaTime2, ((float)global::System.Math.Sqrt((num3 - num6) * (num3 - num6) + (num2 - num7) * (num2 - num7)) - (float)global::System.Math.Sqrt((num3 - num8 - (num6 - num9)) * (num3 - num8 - (num6 - num9)) + (num2 - num10 - (num7 - num11)) * (num2 - num10 - (num7 - num11)))) / num12 / deltaTime);
										}
										if (fingerId == 0)
										{
											global::UnityEngine.Vector2 position3 = touch.position;
											global::UnityEngine.Vector2[] array = lastPos;
											float x3 = array[0].x;
											float y5 = array[0].y;
											float num13 = screenDpc;
											float deltaTime3 = global::UnityEngine.Time.deltaTime;
											int width2 = global::UnityEngine.Screen.width;
											int height2 = global::UnityEngine.Screen.height;
											float deltaTime4 = global::UnityEngine.Time.deltaTime;
											OnDoubleTouchMove?.Invoke(0, touch.position, new global::UnityEngine.Vector2
											{
												x = (position3.x - x3) / (float)width2 / deltaTime4,
												y = (position3.y - y5) / (float)height2 / deltaTime4
											}, new global::UnityEngine.Vector2
											{
												x = (position3.x - x3) / num13 / deltaTime3,
												y = (position3.y - y5) / num13 / deltaTime3
											});
											lastPos[0] = touch.position;
										}
										goto IL_0dc2;
									}
									if (fingerId == 0)
									{
										global::UnityEngine.Vector2 position4 = touch.position;
										global::UnityEngine.Vector2[] array2 = lastPos;
										float x4 = array2[0].x;
										float y6 = array2[0].y;
										float num14 = screenDpc;
										float deltaTime5 = global::UnityEngine.Time.deltaTime;
										int width3 = global::UnityEngine.Screen.width;
										int height3 = global::UnityEngine.Screen.height;
										float deltaTime6 = global::UnityEngine.Time.deltaTime;
										OnTouchMove?.Invoke(0, touch.position, new global::UnityEngine.Vector2
										{
											x = (position4.x - x4) / (float)width3 / deltaTime6,
											y = (position4.y - y6) / (float)height3 / deltaTime6
										}, new global::UnityEngine.Vector2
										{
											x = (position4.x - x4) / num14 / deltaTime5,
											y = (position4.y - y6) / num14 / deltaTime5
										});
										global::UnityEngine.Vector2[] array3 = flickDownPos;
										global::UnityEngine.Vector2 vector = array3[0];
										global::UnityEngine.Vector2 position5 = touch.position;
										if (array3.Length == 0)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array3[0] = new global::UnityEngine.Vector2
										{
											x = (vector.x + position5.x) * 0.5f,
											y = (vector.y + position5.y) * 0.5f
										};
										flickDownTime[0] = global::UnityEngine.Time.time;
									}
								}
								lastPos[fingerId] = touch.position;
							}
							else if (touch.phase == global::UnityEngine.TouchPhase.Ended)
							{
								if (fingerId != 0)
								{
									subFingerId = -1;
									goto IL_0dc2;
								}
								global::UnityEngine.Vector2[] array4 = downPos;
								mainFingerId = -1;
								subFingerId = -1;
								float x5 = array4[0].x;
								float y7 = array4[0].y;
								global::UnityEngine.Vector2 position6 = touch.position;
								float num15 = screenDpc;
								float num16 = tapRadiusCm;
								if (!((float)global::System.Math.Sqrt((x5 - position6.x) * (x5 - position6.x) + (y7 - position6.y) * (y7 - position6.y)) / num15 <= num16))
								{
									if (downPos.Length == 0)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::UnityEngine.Vector2 position7 = touch.position;
									global::UnityEngine.Vector2[] array5 = flickDownPos;
									if (array5.Length == 0)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									float[] array6 = flickDownTime;
									if (array6.Length == 0)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									bool flag = CheckFlic(0, position7, position7, array5[0], array6[0]);
								}
								else
								{
									OnTouchTap?.Invoke(0, touch.position);
								}
								unityAction = OnTouchUp;
								if (unityAction != null)
								{
									goto IL_0d9d;
								}
							}
							else if (touch.phase == global::UnityEngine.TouchPhase.Canceled)
							{
								if (fingerId != 0)
								{
									subFingerId = -1;
									goto IL_0dc2;
								}
								mainFingerId = -1;
								subFingerId = -1;
								unityAction = OnTouchMoveCancel;
								if (unityAction != null)
								{
									goto IL_0d9d;
								}
							}
						}
						else if (!IsUI())
						{
							downPos[fingerId] = touch.position;
							lastPos[fingerId] = touch.position;
							flickDownPos[fingerId] = touch.position;
							if (fingerId != 0)
							{
								subFingerId = fingerId;
							}
							else
							{
								float[] array7 = flickDownTime;
								mainFingerId = 0;
								float time = global::UnityEngine.Time.time;
								if (array7.Length == 0)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array7[fingerId] = time;
								unityAction = OnTouchDown;
								if (unityAction != null)
								{
									goto IL_0d9d;
								}
							}
						}
					}
					IL_0dc2:
					if (num + 1 == touchCount)
					{
						break;
					}
					num++;
					continue;
					IL_0d9d:
					unityAction(0, touch.position);
					goto IL_0dc2;
				}
			}
			else
			{
				AllResetTouchInfo();
				if (global::UnityEngine.Application.platform == global::UnityEngine.RuntimePlatform.Android && global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Escape) && lastTime + 0.2f < global::UnityEngine.Time.time)
				{
					lastTime = global::UnityEngine.Time.time;
					OnBackButton?.Invoke();
				}
			}
		}

		private global::UnityEngine.Vector2 CalcScreenRatioVector(global::UnityEngine.Vector2 vec)
		{
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			return new global::UnityEngine.Vector2
			{
				x = vec.x / (float)width,
				y = vec.y / (float)height
			};
		}

		private bool CheckFlic(int fid, global::UnityEngine.Vector2 oldpos, global::UnityEngine.Vector2 nowpos, global::UnityEngine.Vector2 downpos, float flicktime)
		{
			float num = screenDpc;
			float num2 = flickRangeCm;
			if ((float)global::System.Math.Sqrt((nowpos.x - downpos.x) * (nowpos.x - downpos.x) + (nowpos.y - downpos.y) * (nowpos.y - downpos.y)) / num > num2)
			{
				float time = global::UnityEngine.Time.time;
				float num3 = flickCheckSpeed;
				if (!(global::System.Math.Abs((nowpos.x - downpos.x) / num / (time - flicktime)) >= num3) && !(global::System.Math.Abs((nowpos.y - downpos.y) / num / (time - flicktime)) >= num3))
				{
					return false;
				}
				global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onTouchFlick = OnTouchFlick;
				if (onTouchFlick != null)
				{
					int width = global::UnityEngine.Screen.width;
					int height = global::UnityEngine.Screen.height;
					onTouchFlick(fid, nowpos, new global::UnityEngine.Vector2
					{
						x = (nowpos.x - downpos.x) / (float)width / (time - flicktime),
						y = (nowpos.y - downpos.y) / (float)height / (time - flicktime)
					}, new global::UnityEngine.Vector2
					{
						x = (nowpos.x - downpos.x) / num / (time - flicktime),
						y = (nowpos.y - downpos.y) / num / (time - flicktime)
					});
				}
				return true;
			}
			return false;
		}

		private void UpdateMouse()
		{
			if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Backspace))
			{
				OnBackButton?.Invoke();
				return;
			}
			int num = 0;
			long num2 = 0L;
			int num3 = -32;
			while (true)
			{
				if (global::UnityEngine.Input.GetMouseButtonDown(num))
				{
					if (IsUI())
					{
						goto IL_0ab6;
					}
					bool[] array = mouseDown;
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num2 * 8L + 36L == 36L && !array[(nint)(num3 + 32L)])
					{
						flickDownTime[0] = global::UnityEngine.Time.time;
						array = mouseDown;
					}
					if ((uint)num2 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num3 + 32L)] = true;
					global::UnityEngine.Vector2[] array2 = downPos;
					global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
					array2[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = mousePosition.x,
						y = mousePosition.y
					};
					global::UnityEngine.Vector2[] array3 = mouseOldMovePos;
					global::UnityEngine.Vector3 mousePosition2 = global::UnityEngine.Input.mousePosition;
					array3[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = mousePosition2.x,
						y = mousePosition2.y
					};
					if (num2 * 8L + 36L == 36L)
					{
						global::UnityEngine.Vector2[] array4 = flickDownPos;
						global::UnityEngine.Vector3 mousePosition3 = global::UnityEngine.Input.mousePosition;
						array4[0] = new global::UnityEngine.Vector2
						{
							x = mousePosition3.x,
							y = mousePosition3.y
						};
					}
					global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> onTouchDown = OnTouchDown;
					if (onTouchDown != null)
					{
						global::UnityEngine.Vector3 mousePosition4 = global::UnityEngine.Input.mousePosition;
						onTouchDown(num, new global::UnityEngine.Vector2
						{
							x = mousePosition4.x,
							y = mousePosition4.y
						});
					}
				}
				if (global::UnityEngine.Input.GetMouseButtonUp(num))
				{
					bool[] array5 = mouseDown;
					if ((uint)num2 >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array5[(nint)(num3 + 32L)])
					{
						array5[(nint)(num3 + 32L)] = false;
						if (num2 * 8L + 36L == 36L)
						{
							if (mouseOldMovePos.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector3 mousePosition5 = global::UnityEngine.Input.mousePosition;
							global::UnityEngine.Vector2[] array6 = flickDownPos;
							if (array6.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							float[] array7 = flickDownTime;
							if (array7.Length == 0)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							bool flag = CheckFlic(downpos: array6[0], flicktime: array7[0], fid: 0, oldpos: default, nowpos: new global::UnityEngine.Vector2
							{
								x = mousePosition5.x,
								y = mousePosition5.y
							});
						}
						mouseOldMovePos[(nint)num2] = global::UnityEngine.Vector2.zero;
						global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> onTouchUp = OnTouchUp;
						if (onTouchUp != null)
						{
							global::UnityEngine.Vector3 mousePosition6 = global::UnityEngine.Input.mousePosition;
							onTouchUp(num, new global::UnityEngine.Vector2
							{
								x = mousePosition6.x,
								y = mousePosition6.y
							});
						}
						global::UnityEngine.Vector2[] array8 = downPos;
						float x = array8[0].x;
						float y = array8[0].y;
						global::UnityEngine.Vector3 mousePosition7 = global::UnityEngine.Input.mousePosition;
						float num4 = screenDpc;
						float num5 = tapRadiusCm;
						if ((float)global::System.Math.Sqrt((x - mousePosition7.x) * (x - mousePosition7.x) + (y - mousePosition7.y) * (y - mousePosition7.y)) / num4 <= num5)
						{
							global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2> onTouchTap = OnTouchTap;
							if (onTouchTap != null)
							{
								global::UnityEngine.Vector3 mousePosition8 = global::UnityEngine.Input.mousePosition;
								onTouchTap(num, new global::UnityEngine.Vector2
								{
									x = mousePosition8.x,
									y = mousePosition8.y
								});
							}
						}
					}
				}
				bool[] array9 = mouseDown;
				if ((uint)num2 >= (uint)array9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array9[(nint)(num3 + 32L)])
				{
					global::UnityEngine.Vector3 mousePosition9 = global::UnityEngine.Input.mousePosition;
					global::UnityEngine.Vector3 mousePosition10 = global::UnityEngine.Input.mousePosition;
					global::UnityEngine.Vector2[] array10 = mouseOldMovePos;
					float x2 = array10[(nint)num2].x;
					float y2 = array10[(nint)num2].y;
					if (!((mousePosition9.x - x2) * (mousePosition9.x - x2) + (mousePosition10.y - y2) * (mousePosition10.y - y2) < 9.9999994E-11f))
					{
						float num6 = screenDpc;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onTouchMove = OnTouchMove;
						if (onTouchMove != null)
						{
							global::UnityEngine.Vector3 mousePosition11 = global::UnityEngine.Input.mousePosition;
							int width = global::UnityEngine.Screen.width;
							int height = global::UnityEngine.Screen.height;
							float deltaTime2 = global::UnityEngine.Time.deltaTime;
							onTouchMove(num, new global::UnityEngine.Vector2
							{
								x = mousePosition11.x,
								y = mousePosition11.y
							}, new global::UnityEngine.Vector2
							{
								x = (mousePosition9.x - x2) / (float)width / deltaTime2,
								y = (mousePosition10.y - y2) / (float)height / deltaTime2
							}, new global::UnityEngine.Vector2
							{
								x = (mousePosition9.x - x2) / num6 / deltaTime,
								y = (mousePosition10.y - y2) / num6 / deltaTime
							});
						}
					}
					global::UnityEngine.Vector2[] array11 = mouseOldMovePos;
					global::UnityEngine.Vector3 mousePosition12 = global::UnityEngine.Input.mousePosition;
					array11[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = mousePosition12.x,
						y = mousePosition12.y
					};
					global::UnityEngine.Vector2[] array12 = flickDownPos;
					global::UnityEngine.Vector2 vector = array12[(nint)num2];
					array12[(nint)num2] = new global::UnityEngine.Vector2
					{
						x = (mousePosition9.x + vector.x) * 0.5f,
						y = (mousePosition10.y + vector.y) * 0.5f
					};
					flickDownTime[(nint)num2] = global::UnityEngine.Time.time;
				}
				IL_0ab6:
				if (num2 * 8L + 44L == 60L)
				{
					break;
				}
				num++;
				num2++;
				num3++;
			}
			float axis = global::UnityEngine.Input.GetAxis("Mouse ScrollWheel");
			if (global::System.Math.Abs(axis) > 0.01f)
			{
				float num7 = mouseWheelSpeed;
				float deltaTime3 = global::UnityEngine.Time.deltaTime;
				int width2 = global::UnityEngine.Screen.width;
				int height2 = global::UnityEngine.Screen.height;
				float deltaTime4 = global::UnityEngine.Time.deltaTime;
				OnTouchPinch?.Invoke(axis * num7 / (float)(height2 + width2) * 0.5f / deltaTime4, axis * num7 / deltaTime3);
			}
		}
	}
}
