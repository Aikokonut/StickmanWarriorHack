using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace VG.Utilites
{
	[RequireComponent(typeof(Animator))]
	public class WayPointAgent : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class DoInterruptLogic__d__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int __1__state;

			private object __2__current;

			public WayPointAgent __4__this;

			public IEnumerator coroutine;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			[DebuggerHidden]
			public DoInterruptLogic__d__24(int __1__state)
			{
				this.__1__state = __1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				WayPointAgent wayPointAgent = __4__this;
				int num = __1__state;
				switch (num)
				{
				case 1:
					__1__state = -1;
					if (!string.IsNullOrEmpty(wayPointAgent._interruptedState))
					{
						wayPointAgent.Animator.SetBool(wayPointAgent._interruptedState, value: true);
					}
					wayPointAgent.StartCoroutine("UpdateAgent");
					break;
				case 0:
					__1__state = -1;
					wayPointAgent.StopCoroutine("UpdateAgent");
					if (!string.IsNullOrEmpty(wayPointAgent._interruptedState))
					{
						wayPointAgent.Animator.SetBool(wayPointAgent._interruptedState, value: false);
					}
					__2__current = wayPointAgent.StartCoroutine(coroutine);
					__1__state = 1;
					break;
				}
				return num == 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				NotSupportedException ex = new NotSupportedException();
				throw ex;
			}
		}

		[CompilerGenerated]
		private sealed class UpdateAgent__d__23 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int __1__state;

			private object __2__current;

			public WayPointAgent __4__this;

			private float transitionTime__5__2;

			private Vector3 prevPos__5__3;

			private float time__5__4;

			private float rotateSpeedX__5__5;

			private float rotateSpeedY__5__6;

			private float rotateSpeedZ__5__7;

			private float startTime__5__8;

			private WayPointTrigger trigger__5__9;

			private float triggerTime__5__10;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			[DebuggerHidden]
			public UpdateAgent__d__23(int __1__state)
			{
				this.__1__state = __1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				WayPointAgent wayPointAgent = __4__this;
				int num2 = __1__state;
				WayPointBehavior wayPointBehavior;
				float seconds;
				if (num2 > 1)
				{
					if (num2 == 2)
					{
						__1__state = -1;
						goto IL_049d;
					}
					if (num2 == 3)
					{
						float num3 = time__5__4;
						float num4 = triggerTime__5__10;
						__1__state = -1;
						if (!(num3 < num4))
						{
							time__5__4 = num3 - num4;
							wayPointAgent.Animator.SetTrigger(trigger__5__9.Name);
							trigger__5__9 = default;
							WayPointBehavior currentBehavior = wayPointAgent._currentBehavior;
							if (currentBehavior == null)
							{
								goto IL_09b4;
							}
							wayPointBehavior = currentBehavior;
							goto IL_0859;
						}
						seconds = num3;
						goto IL_098f;
					}
					if (num2 != 4)
					{
						return false;
					}
					__1__state = -1;
					wayPointAgent.Animator.SetBool(wayPointAgent._currentBehavior.InState, value: false);
					prevPos__5__3 = default;
				}
				else
				{
					float num8;
					if (num2 != 0)
					{
						if (num2 != 1)
						{
							return false;
						}
						__1__state = -1;
						if (0f < Time.deltaTime)
						{
							Vector3 position = wayPointAgent.transform.position;
							float num5 = position.y - prevPos__5__3.y;
							float num6 = position.x - prevPos__5__3.x;
							float num7 = position.z - prevPos__5__3.z;
							num8 = (float)Math.Sqrt(num7 * num7 + (num6 * num6 + num5 * num5)) / Time.deltaTime;
							prevPos__5__3 = default;
						}
						else
						{
							prevPos__5__3 = default;
							if ((object)wayPointAgent == null)
							{
								goto IL_09b4;
							}
							num8 = 0f;
						}
					}
					else
					{
						__1__state = -1;
						if (wayPointAgent._currentPoint.Behaviors.Count >= 1)
						{
							ReadOnlyCollection<WayPointBehavior> behaviors = wayPointAgent._currentPoint.Behaviors;
							wayPointAgent._currentBehavior = behaviors[UnityEngine.Random.Range(0, behaviors.Count)];
						}
						else
						{
							wayPointAgent._currentBehavior = null;
						}
						float num9 = wayPointAgent._currentBehavior?.TransitionTime ?? 0f;
						transitionTime__5__2 = num9;
						wayPointAgent.IsMoving = true;
						num8 = 0f;
					}
					Vector3 position2 = wayPointAgent.transform.position;
					float num10 = position2.y - wayPointAgent._targetPosition.y;
					float num11 = position2.x - wayPointAgent._targetPosition.x;
					float num12 = position2.z - wayPointAgent._targetPosition.z;
					if (wayPointAgent._accuracy + num8 * transitionTime__5__2 * 0.5f < (float)Math.Sqrt(num12 * num12 + (num11 * num11 + num10 * num10)))
					{
						wayPointAgent.LookAt(wayPointAgent._targetPosition, num8);
						Vector3 position3 = wayPointAgent.transform.position;
						prevPos__5__3 = position3;
						WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();
						__2__current = waitForEndOfFrame;
						__1__state = 1;
						return true;
					}
					wayPointAgent._interruptedState = null;
					wayPointAgent.IsMoving = false;
					if (wayPointAgent._currentPoint.Parameters.Count >= 1)
					{
						foreach (WayPointParameter current in wayPointAgent._currentPoint.Parameters)
						{
							wayPointAgent.Animator.SetFloat(current.Name, current.Value);
						}
					}
					if (!string.IsNullOrEmpty(wayPointAgent._lastOutStateName))
					{
						wayPointAgent.Animator.SetBool(wayPointAgent._lastOutStateName, value: false);
					}
					WayPointBehavior currentBehavior3 = wayPointAgent._currentBehavior;
					if (currentBehavior3 != null)
					{
						time__5__4 = UnityEngine.Random.Range(currentBehavior3.MinStateTime, currentBehavior3.MaxStateTime);
						wayPointAgent.Animator.SetBool(wayPointAgent._currentBehavior.InState, value: true);
						wayPointAgent.Animator.Update(0f);
						rotateSpeedY__5__6 = 0f;
						rotateSpeedZ__5__7 = 0f;
						rotateSpeedX__5__5 = 0f;
						prevPos__5__3 = Vector3.zero;
						startTime__5__8 = Time.time;
						goto IL_049d;
					}
				}
				int count = wayPointAgent._currentPoint.PointPaths.Count;
				byte result = (byte)count;
				if (count != 0)
				{
					ReadOnlyCollection<WayPointPath> pointPaths = wayPointAgent._currentPoint.PointPaths;
					WayPointPath path = pointPaths[UnityEngine.Random.Range(0, pointPaths.Count)];
					string[] outStates = path.OutStates;
					string outState = (outStates == null || outStates.Length == 0) ? wayPointAgent._defaultOutState : outStates[UnityEngine.Random.Range(0, outStates.Length)];
					wayPointAgent._interruptedState = wayPointAgent._lastOutStateName = outState;
					wayPointAgent.Animator.SetBool(wayPointAgent._lastOutStateName, value: true);
					wayPointAgent._currentPoint = wayPointAgent.GetNextPoint(wayPointAgent._currentPoint);
					Vector3 newPosition = wayPointAgent.GetNewPosition(wayPointAgent._currentPoint);
					wayPointAgent._targetPosition = newPosition;
					wayPointAgent.StartCoroutine("UpdateAgent");
					return false;
				}
				return result != 0;
				IL_098f:
				WaitForSeconds waitForSeconds = new WaitForSeconds(seconds);
				__2__current = waitForSeconds;
				int num14 = 4;
				goto IL_09a4;
				IL_049d:
				if (Time.time - startTime__5__8 < transitionTime__5__2)
				{
					Transform transform = wayPointAgent.transform;
					Vector3 position4 = wayPointAgent.transform.position;
					float num15 = transitionTime__5__2;
					Vector3 targetPosition = wayPointAgent._targetPosition;
					Vector3 position5 = Vector3.SmoothDamp(position4, targetPosition, ref prevPos__5__3, num15 * 0.5f, 1f / 0f, Time.deltaTime);
					transform.position = position5;
					Vector3 eulerAngles = wayPointAgent.transform.eulerAngles;
					WayPoint currentPoint = wayPointAgent._currentPoint;
					WayPoint wayPoint;
					float x;
					if (currentPoint.SetRotationX)
					{
						float num16 = transitionTime__5__2;
						float rotationX = currentPoint.RotationX;
						float deltaTime = Time.deltaTime;
						float num17 = rotationX - eulerAngles.x;
						float num18 = num17 + (float)Math.Floor(num17 / 360f) * -360f;
						float num19;
						if (num18 < 0f)
						{
							num19 = 0f;
						}
						else
						{
							num19 = ((!(360f < num18)) ? num18 : 360f);
						}
						float num20 = Mathf.SmoothDamp(eulerAngles.x, eulerAngles.x + ((!(180f < num19)) ? num19 : (num19 + -360f)), ref rotateSpeedX__5__5, num16 * 0.5f, 1f / 0f, deltaTime);
						wayPoint = wayPointAgent._currentPoint;
						x = num20;
					}
					else
					{
						wayPoint = currentPoint;
						x = eulerAngles.x;
					}
					WayPoint wayPoint2;
					float y;
					if (wayPoint.SetRotationY)
					{
						float num21 = transitionTime__5__2;
						float rotationY = wayPoint.RotationY;
						float deltaTime2 = Time.deltaTime;
						float num22 = rotationY - eulerAngles.y;
						float num23 = num22 + (float)Math.Floor(num22 / 360f) * -360f;
						float num24;
						if (num23 < 0f)
						{
							num24 = 0f;
						}
						else
						{
							num24 = ((!(360f < num23)) ? num23 : 360f);
						}
						float num25 = Mathf.SmoothDamp(eulerAngles.y, eulerAngles.y + ((!(180f < num24)) ? num24 : (num24 + -360f)), ref rotateSpeedY__5__6, num21 * 0.5f, 1f / 0f, deltaTime2);
						wayPoint2 = wayPointAgent._currentPoint;
						y = num25;
					}
					else
					{
						wayPoint2 = wayPoint;
						y = eulerAngles.y;
					}
					float z;
					if (wayPoint2.SetRotationZ)
					{
						float num26 = transitionTime__5__2;
						float rotationZ = wayPoint2.RotationZ;
						float deltaTime3 = Time.deltaTime;
						float num27 = rotationZ - eulerAngles.z;
						float num28 = num27 + (float)Math.Floor(num27 / 360f) * -360f;
						float num29;
						if (num28 < 0f)
						{
							num29 = 0f;
						}
						else
						{
							num29 = ((!(360f < num28)) ? num28 : 360f);
						}
						float num30 = Mathf.SmoothDamp(eulerAngles.z, eulerAngles.z + ((!(180f < num29)) ? num29 : (num29 + -360f)), ref rotateSpeedZ__5__7, num26 * 0.5f, 1f / 0f, deltaTime3);
						z = num30;
					}
					else
					{
						z = eulerAngles.z;
					}
					Vector3 eulerAngles2 = new Vector3(x, y, z);
					wayPointAgent.transform.eulerAngles = eulerAngles2;
					WaitForEndOfFrame waitForEndOfFrame2 = new WaitForEndOfFrame();
					__2__current = waitForEndOfFrame2;
					num14 = 2;
					goto IL_09a4;
				}
				WayPointBehavior currentBehavior4 = wayPointAgent._currentBehavior;
				if (currentBehavior4.Triggers.Length == 0)
				{
					seconds = time__5__4;
					goto IL_098f;
				}
				wayPointBehavior = currentBehavior4;
				goto IL_0859;
				IL_09a4:
				__1__state = num14;
				return true;
				IL_0859:
				WayPointTrigger[] triggers = wayPointBehavior.Triggers;
				float minDelay = triggers[UnityEngine.Random.Range(0, triggers.Length)].MinDelay;
				float maxDelay = triggers[UnityEngine.Random.Range(0, triggers.Length)].MaxDelay;
				trigger__5__9._name = triggers[UnityEngine.Random.Range(0, triggers.Length)].Name;
				trigger__5__9._minDelay = minDelay;
				trigger__5__9._maxDelay = maxDelay;
				WaitForSeconds waitForSeconds2 = new WaitForSeconds(triggerTime__5__10 = UnityEngine.Random.Range(trigger__5__9.MinDelay, trigger__5__9.MaxDelay));
				__2__current = waitForSeconds2;
				num14 = 3;
				goto IL_09a4;
				IL_09b4:
				throw new NullReferenceException();
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				NotSupportedException ex = new NotSupportedException();
				throw ex;
			}
		}

		[SerializeField]
		private WayPoint _startPoint;

		[SerializeField]
		private string _defaultOutState;

		[SerializeField]
		private float _rotationSpeed = 1f;

		[SerializeField]
		private float _accuracy = 0.1f;

		[SerializeField]
		private bool _lockXPosition;

		[SerializeField]
		private bool _lockYPosition;

		[SerializeField]
		private bool _lockZPosition;

		private WayPoint _currentPoint;

		private WayPointBehavior _currentBehavior;

		private float _yVelocity;

		private Vector3 _targetPosition;

		private string _lastOutStateName;

		private string _interruptedState;

		protected Animator Animator { get; private set; }

		protected bool IsMoving { get; private set; }

		protected virtual void Awake()
		{
			Animator = GetComponent<Animator>();
			_currentPoint = _startPoint;
			Transform transform = this.transform;
			transform.position = (_targetPosition = GetNewPosition(_currentPoint));
		}

		protected virtual void Start()
		{
			if (_startPoint.WayPointCollection != null)
			{
				StartCoroutine("UpdateAgent");
			}
		}

		protected virtual void Update()
		{
			if (_rotationSpeed <= 0f)
			{
				_rotationSpeed = 0.1f;
			}
			float accuracy = _accuracy;
			if (accuracy <= 0f)
			{
				_accuracy = 0.01f;
			}
			WayPointBehavior currentBehavior = _currentBehavior;
			if (currentBehavior != null)
			{
				CurrentWayBehaviorUpdate(currentBehavior);
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (_startPoint != null)
			{
				_startPoint.IsStartPoint = true;
			}
		}

		protected virtual WayPoint GetNextPoint(WayPoint currentPoint)
		{
			ReadOnlyCollection<WayPointPath> pointPaths = currentPoint.PointPaths;
			WayPointPath path = pointPaths[UnityEngine.Random.Range(0, pointPaths.Count)];
			return path.WayPoint;
		}

		private void SetOutState(WayPoint currentPoint)
		{
			ReadOnlyCollection<WayPointPath> pointPaths = currentPoint.PointPaths;
			WayPointPath path = pointPaths[UnityEngine.Random.Range(0, pointPaths.Count)];
			string[] outStates = path.OutStates;
			string outState = (outStates == null || outStates.Length == 0) ? _defaultOutState : outStates[UnityEngine.Random.Range(0, outStates.Length)];
			_interruptedState = (_lastOutStateName = outState);
		}

		protected virtual void CurrentWayBehaviorUpdate(WayPointBehavior currentBehavior)
		{
		}

		protected void InterruptLogic(IEnumerator coroutine, bool setNextPoint = false)
		{
			if (setNextPoint && !IsMoving && _currentPoint.PointPaths.Count >= 1)
			{
				SetOutState(_currentPoint);
				Animator.SetBool(_lastOutStateName, value: true);
				_currentPoint = GetNextPoint(_currentPoint);
				_targetPosition = GetNewPosition(_currentPoint);
			}
			StartCoroutine(DoInterruptLogic(coroutine));
		}

		private void LookAt(Vector3 targetPos, float speed)
		{
			float rotationSpeed = _rotationSpeed;
			Vector3 position = this.transform.position;
			float num = position.y - _targetPosition.y;
			float num2 = position.x - _targetPosition.x;
			float num3 = position.z - _targetPosition.z;
			float num4 = (float)Math.Sqrt(num3 * num3 + (num2 * num2 + num * num));
			float rotationSpeed2 = _rotationSpeed;
			float num5 = ((!(num4 < speed / (rotationSpeed * 0.32f))) ? rotationSpeed2 : (rotationSpeed2 / num4 / 0.1f));
			Vector3 position2 = this.transform.position;
			Vector3 forward = new Vector3(targetPos.x - position2.x, targetPos.y - position2.y, targetPos.z - position2.z);
			Quaternion b = Quaternion.LookRotation(forward);
			Transform transform = this.transform;
			Quaternion rotation = this.transform.rotation;
			Quaternion rotation2 = Quaternion.Slerp(rotation, b, num5 * Time.deltaTime);
			transform.rotation = rotation2;
		}

		[IteratorStateMachine(typeof(UpdateAgent__d__23))]
		private IEnumerator UpdateAgent()
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			UpdateAgent__d__23 obj = new UpdateAgent__d__23(0);
			obj.__4__this = this;
			return obj;
		}

		[IteratorStateMachine(typeof(DoInterruptLogic__d__24))]
		private IEnumerator DoInterruptLogic(IEnumerator coroutine)
		{
			//yield-return decompiler failed: Unable to find 'return true' for yield return
			DoInterruptLogic__d__24 obj = new DoInterruptLogic__d__24(0);
			obj.__4__this = this;
			obj.coroutine = coroutine;
			return obj;
		}

		private Vector3 GetNewPosition(WayPoint point)
		{
			float x;
			if (_lockXPosition)
			{
				x = transform.position.x;
			}
			else
			{
				Vector3 position = point.transform.position;
				float x2 = point.Zone.x;
				x = position.x + UnityEngine.Random.Range(0f - x2, x2) * 0.5f;
			}
			float y;
			if (_lockYPosition)
			{
				y = transform.position.y;
			}
			else
			{
				Vector3 position2 = point.transform.position;
				float y2 = point.Zone.y;
				y = position2.y + UnityEngine.Random.Range(0f - y2, y2) * 0.5f;
			}
			float z;
			if (_lockZPosition)
			{
				z = transform.position.z;
			}
			else
			{
				Vector3 position3 = point.transform.position;
				float z2 = point.Zone.z;
				z = position3.z + UnityEngine.Random.Range(0f - z2, z2) * 0.5f;
			}
			return new Vector3(x, y, z);
		}
	}
}
