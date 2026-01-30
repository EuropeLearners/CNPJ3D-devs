using UnityEngine;

namespace ReadyPlayerMe.Samples.QuickStart
{
    /// <summary>
    /// Simple input provider for mobile / touch controls.
    /// Hook this up to your on-screen joystick and buttons.
    /// </summary>
    public class MobileInput : MonoBehaviour
    {
        /// <summary>
        /// Horizontal axis from virtual joystick (-1 to 1).
        /// </summary>
        public float Horizontal { get; set; }

        /// <summary>
        /// Vertical axis from virtual joystick (-1 to 1).
        /// </summary>
        public float Vertical { get; set; }

        /// <summary>
        /// Set to true when jump button is pressed this frame.
        /// Consumed by the controller each Update.
        /// </summary>
        public bool JumpPressed { get; private set; }

        /// <summary>
        /// Called by the UI joystick with a normalized direction.
        /// </summary>
        public void OnJoystickChanged(Vector2 value)
        {
            Horizontal = value.x;
            Vertical = value.y;
        }

        /// <summary>
        /// Call this from your jump button OnClick.
        /// </summary>
        public void OnJumpButtonDown()
        {
            JumpPressed = true;
        }

        private void LateUpdate()
        {
            // Consume jump once per frame so it's edge-triggered.
            JumpPressed = false;
        }
    }
}

