using Unity.Cinemachine;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Conway.TopViewCamera
{
    public class CameraControl : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] Transform CameraTarget;
        [SerializeField] CinemachineOrbitalFollow OrbitalFollow;

        [Header("Movement")]
        [SerializeField] float moveSpeed = 20f;
        [SerializeField] AnimationCurve moveSpeedZoomCurve = AnimationCurve.Linear(0f, 0.5f, 1f, 1f);
        [SerializeField] float acceleration = 10f;
        [SerializeField] float deceleration = 10f;
        [Space(10)]
        [SerializeField] float sprintSpeedMultiplier = 3f;
        [Space(10)]
        [SerializeField] float edgeScrollingMargin = 15f;
        [Space(10)]
        [SerializeField] Vector4 borders = new Vector4(-6, -6, 6, 6);

        Vector3 velocity = Vector3.zero;

        [Header("Orbit")]
        [SerializeField] float orbitSensitivity = 0.5f;
        [SerializeField] float orbitSmoothing = 5f;

        [Header("Zoom")]
        [SerializeField] float zoomSpeed = 0.5f;
        [SerializeField] float zoomSmoothing = 5f;

        public float ZoomLevel
        {
            get
            {
                InputAxis axis = OrbitalFollow.RadialAxis;

                return Mathf.InverseLerp(axis.Range.x, axis.Range.y, axis.Value);
            }
        }

        float currentZoomSpeed;

        #region Input

        Vector2 moveInput;
        Vector2 lookInput;
        Vector2 scrollInput;
        Vector2 edgeScrollInput;
        bool middleClick = false;
        bool sprintInput = false;

        void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
        }

        void OnLook(InputValue value)
        {
            lookInput = value.Get<Vector2>();
        }

        void OnScrollWheel(InputValue value)
        {
            scrollInput = value.Get<Vector2>();
        }

        void OnMiddleClick(InputValue value)
        {
            middleClick = value.isPressed;
        }

        void OnSprint(InputValue value)
        {
            sprintInput = value.isPressed;
        }

        #endregion

        #region UnityMethods

        private void LateUpdate()
        {
            float deltaT = Time.unscaledDeltaTime;

            if (!Application.isEditor)
            {
                UpdateEdgeScrolling();
            }

            UpdateOrbit(deltaT);
            UpdateMovement(deltaT);
            UpdateZoom(deltaT);
        }

        #endregion

        #region ControlMethods

        void UpdateMovement(float deltaT)
        {
            Vector3 fwd = Camera.main.transform.forward;
            fwd.y = 0;
            fwd.Normalize();

            Vector3 right = Camera.main.transform.right;
            right.y = 0;
            right.Normalize();

            Vector3 input = new Vector3(moveInput.x + edgeScrollInput.x, 0, moveInput.y + edgeScrollInput.y);
            input.Normalize();

            float zoomMultiplier = moveSpeedZoomCurve.Evaluate(ZoomLevel);

            Vector3 targetVelocity = new Vector3(input.x, 0, input.z) * moveSpeed * zoomMultiplier;
            if (sprintInput) targetVelocity *= sprintSpeedMultiplier;

            if (input.sqrMagnitude > 0.01f)
            {
                velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * deltaT);
            }
            else
            {
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, deceleration * deltaT);
            }
            Vector3 deltaX = velocity * deltaT;

            CameraTarget.position += fwd * deltaX.z + right * deltaX.x;

            float x = Mathf.Clamp(CameraTarget.position.x, borders.x, borders.z);
            float z = Mathf.Clamp(CameraTarget.position.z, borders.y, borders.w);
            CameraTarget.position = new Vector3(x, 0, z);

        }

        void UpdateOrbit(float deltaT)
        {
            if (!middleClick) return;

            Vector2 orbitInput = lookInput * orbitSensitivity;

            InputAxis horizontal = OrbitalFollow.HorizontalAxis;
            InputAxis vertical = OrbitalFollow.VerticalAxis;

            horizontal.Value = Mathf.Lerp(horizontal.Value, horizontal.Value + orbitInput.x, orbitSmoothing * deltaT);
            vertical.Value = Mathf.Lerp(vertical.Value, vertical.Value - orbitInput.y, orbitSmoothing * deltaT);

            // horizontal.Value = Mathf.Clamp(horizontal.Value, horizontal.Range.x, horizontal.Range.y);
            vertical.Value = Mathf.Clamp(vertical.Value, vertical.Range.x, vertical.Range.y);

            OrbitalFollow.HorizontalAxis = horizontal;
            OrbitalFollow.VerticalAxis = vertical;
        }

        void UpdateZoom(float deltaT)
        {
            InputAxis axis = OrbitalFollow.RadialAxis;

            float targetZoomSpeed = 0f;
            if (Mathf.Abs(scrollInput.y) >= 0.01f) targetZoomSpeed = zoomSpeed * scrollInput.y;

            currentZoomSpeed = Mathf.Lerp(currentZoomSpeed, targetZoomSpeed, zoomSmoothing * deltaT);

            axis.Value -= currentZoomSpeed;
            axis.Value = Mathf.Clamp(axis.Value, axis.Range.x, axis.Range.y);

            OrbitalFollow.RadialAxis = axis;
        }

        void UpdateEdgeScrolling()
        {
            if (middleClick)
            {
                edgeScrollInput = Vector2.zero;
                return;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();
            if (mousePosition.x <= edgeScrollingMargin)
            {
                edgeScrollInput.x = -1f;
            }
            else if (mousePosition.x >= Screen.width - edgeScrollingMargin)
            {
                edgeScrollInput.x = 1f;
            } 
            else
            {
                edgeScrollInput.x = 0f;
            }

            if (mousePosition.y <= edgeScrollingMargin)
            {
                edgeScrollInput.y = -1f;
            }
            else if (mousePosition.y >= Screen.height - edgeScrollingMargin)
            {
                edgeScrollInput.y = 1f;
            }
            else
            {
                edgeScrollInput.y = 0f;
            }
        }

        #endregion

    }
}