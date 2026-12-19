using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    public class StarterAssetsInputs : MonoBehaviour
    {
        [Header("Character Input Values")]
        public Vector2 move;
        public Vector2 look;
        public bool jump;
        public bool sprint;

        [Header("Movement Settings")]
        public bool analogMovement;

        [Header("Mouse Cursor Settings")]
        public bool cursorLocked = true;
        public bool cursorInputForLook = true;

        private bool m_IgnoreInput;

        private void Start()
        {
            SetStandaloneFocus(Application.isFocused);
        }

        private void OnDisable()
        {
            SetStandaloneFocus(false);
        }

#if ENABLE_INPUT_SYSTEM
        private void Update()
        {
            if (!Application.isFocused)
            {
                return;
            }

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                SetStandaloneFocus(false);
            }
            else if (Mouse.current?.leftButton.wasPressedThisFrame == true)
            {
                SetStandaloneFocus(true);
            }
        }

        public void OnMove(InputValue value)
        {
            if (m_IgnoreInput)
            {
                MoveInput(Vector2.zero);
                return;
            }

            MoveInput(value.Get<Vector2>());
        }

        public void OnLook(InputValue value)
        {
            if (m_IgnoreInput)
            {
                LookInput(Vector2.zero);
                return;
            }

            if(cursorInputForLook)
            {
                LookInput(value.Get<Vector2>());
            }
        }

        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed && !m_IgnoreInput);
        }

        public void OnSprint(InputValue value)
        {
            SprintInput(value.isPressed && !m_IgnoreInput);
        }
#endif


        public void MoveInput(Vector2 newMoveDirection)
        {
            move = newMoveDirection;
        }

        public void LookInput(Vector2 newLookDirection)
        {
            look = newLookDirection;
        }

        public void JumpInput(bool newJumpState)
        {
            jump = newJumpState;
        }

        public void SprintInput(bool newSprintState)
        {
            sprint = newSprintState;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SetStandaloneFocus(hasFocus);
        }

        private void SetStandaloneFocus(bool hasFocus)
        {
            m_IgnoreInput = !hasFocus;
            SetCursorState(hasFocus && cursorLocked);

            if (!hasFocus)
            {
                MoveInput(Vector2.zero);
                LookInput(Vector2.zero);
                JumpInput(false);
                SprintInput(false);
            }
        }

        private void SetCursorState(bool newState)
        {
            Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
        }
    }

}
