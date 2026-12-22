using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace RamboGame.Input
{
    /// <summary>
    /// Normalized input wrapper supporting both Unity 6 Input System and Legacy Input Manager.
    /// Keeps all gameplay scripts free of hard-coded KeyCode checks.
    /// </summary>
    public class InputReader : MonoBehaviour
    {
        public float MoveX { get; private set; }
        public float AimY { get; private set; }
        public bool CrouchHeld { get; private set; }
        public bool AimLockHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool FirePressed { get; private set; }
        public bool FireHeld { get; private set; }
        public bool GrenadePressed { get; private set; }
        public bool MeleePressed { get; private set; }
        public bool WeaponSwitchPressed { get; private set; }
        public bool PausePressed { get; private set; }

        private void Update()
        {
            ReadInputs();
        }

        private void ReadInputs()
        {
            float moveX = 0f;
            float aimY = 0f;
            bool crouch = false;
            bool aimLock = false;
            bool jumpDown = false;
            bool jumpHeld = false;
            bool fireDown = false;
            bool fireHeld = false;
            bool grenadeDown = false;
            bool meleeDown = false;
            bool switchDown = false;
            bool pauseDown = false;

#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) aimY += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed)
                {
                    aimY -= 1f;
                    crouch = true;
                }

                aimLock = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                jumpDown = kb.spaceKey.wasPressedThisFrame || kb.zKey.wasPressedThisFrame;
                jumpHeld = kb.spaceKey.isPressed || kb.zKey.isPressed;
                fireDown = kb.jKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame || kb.leftCtrlKey.wasPressedThisFrame;
                fireHeld = kb.jKey.isPressed || kb.xKey.isPressed || kb.leftCtrlKey.isPressed;
                grenadeDown = kb.kKey.wasPressedThisFrame || kb.gKey.wasPressedThisFrame;
                meleeDown = kb.lKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame;
                switchDown = kb.qKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame;
                pauseDown = kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame;
            }

            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame) fireDown = true;
                if (mouse.leftButton.isPressed) fireHeld = true;
                if (mouse.rightButton.wasPressedThisFrame) grenadeDown = true;
            }

            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 stick = pad.leftStick.ReadValue();
                Vector2 dpad = pad.dpad.ReadValue();
                float gx = Mathf.Abs(dpad.x) > 0.2f ? dpad.x : (Mathf.Abs(stick.x) > 0.2f ? stick.x : 0f);
                float gy = Mathf.Abs(dpad.y) > 0.2f ? dpad.y : (Mathf.Abs(stick.y) > 0.2f ? stick.y : 0f);

                if (Mathf.Abs(gx) > 0.2f) moveX = Mathf.Sign(gx);
                if (Mathf.Abs(gy) > 0.2f) aimY = Mathf.Sign(gy);
                if (gy < -0.5f) crouch = true;

                if (pad.leftShoulder.isPressed) aimLock = true;
                if (pad.buttonSouth.wasPressedThisFrame) jumpDown = true;
                if (pad.buttonSouth.isPressed) jumpHeld = true;
                if (pad.buttonWest.wasPressedThisFrame || pad.rightTrigger.wasPressedThisFrame) fireDown = true;
                if (pad.buttonWest.isPressed || pad.rightTrigger.isPressed) fireHeld = true;
                if (pad.buttonEast.wasPressedThisFrame || pad.rightShoulder.wasPressedThisFrame) grenadeDown = true;
                if (pad.buttonNorth.wasPressedThisFrame) meleeDown = true;
                if (pad.selectButton.wasPressedThisFrame) switchDown = true;
                if (pad.startButton.wasPressedThisFrame) pauseDown = true;
            }
#else
            if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;
            if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow)) moveX += 1f;
            if (UnityEngine.Input.GetKey(KeyCode.W) || UnityEngine.Input.GetKey(KeyCode.UpArrow)) aimY += 1f;
            if (UnityEngine.Input.GetKey(KeyCode.S) || UnityEngine.Input.GetKey(KeyCode.DownArrow))
            {
                aimY -= 1f;
                crouch = true;
            }

            aimLock = UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift);
            jumpDown = UnityEngine.Input.GetKeyDown(KeyCode.Space) || UnityEngine.Input.GetKeyDown(KeyCode.Z);
            jumpHeld = UnityEngine.Input.GetKey(KeyCode.Space) || UnityEngine.Input.GetKey(KeyCode.Z);
            fireDown = UnityEngine.Input.GetKeyDown(KeyCode.J) || UnityEngine.Input.GetKeyDown(KeyCode.X) || UnityEngine.Input.GetKeyDown(KeyCode.LeftControl) || UnityEngine.Input.GetMouseButtonDown(0);
            fireHeld = UnityEngine.Input.GetKey(KeyCode.J) || UnityEngine.Input.GetKey(KeyCode.X) || UnityEngine.Input.GetKey(KeyCode.LeftControl) || UnityEngine.Input.GetMouseButton(0);
            grenadeDown = UnityEngine.Input.GetKeyDown(KeyCode.K) || UnityEngine.Input.GetKeyDown(KeyCode.G) || UnityEngine.Input.GetMouseButtonDown(1);
            meleeDown = UnityEngine.Input.GetKeyDown(KeyCode.L) || UnityEngine.Input.GetKeyDown(KeyCode.E);
            switchDown = UnityEngine.Input.GetKeyDown(KeyCode.Q) || UnityEngine.Input.GetKeyDown(KeyCode.Tab);
            pauseDown = UnityEngine.Input.GetKeyDown(KeyCode.Escape) || UnityEngine.Input.GetKeyDown(KeyCode.P);
#endif

            MoveX = Mathf.Clamp(moveX, -1f, 1f);
            AimY = Mathf.Clamp(aimY, -1f, 1f);
            CrouchHeld = crouch;
            AimLockHeld = aimLock;
            JumpPressed = jumpDown;
            JumpHeld = jumpHeld;
            FirePressed = fireDown;
            FireHeld = fireHeld;
            GrenadePressed = grenadeDown;
            MeleePressed = meleeDown;
            WeaponSwitchPressed = switchDown;
            PausePressed = pauseDown;
        }
    }
}
