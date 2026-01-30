using UnityEngine;

namespace ReadyPlayerMe.Samples.QuickStart
{
    [RequireComponent(typeof(ThirdPersonMovement), typeof(PlayerInput))]
    public class ThirdPersonController : MonoBehaviour
    {
        private const float FALL_TIMEOUT = 0.15f;

        private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");
        public int JumpHash = Animator.StringToHash("JumpTrigger");
        private static readonly int FreeFallHash = Animator.StringToHash("FreeFall");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

        private Animator animator;
        private GameObject avatar;
        private ThirdPersonMovement thirdPersonMovement;
        private PlayerInput playerInput;

        private float fallTimeoutDelta;

        [SerializeField] [Tooltip("Useful to toggle input detection in editor")]
        private bool inputEnabled = true;

        [Header("Mobile Input (WebGL on phones/tablets)")]
        [Tooltip("Optional mobile input provider used when running on mobile platforms. If left null, it will be auto-assigned from the scene at runtime.")]
        private MobileInput mobileInput;

        [SerializeField] [Tooltip("Force using mobile controls even in editor (for testing).")]
        private bool forceMobileInEditor;

        private bool isInitialized;
        private bool isMobileRuntime = false;

        public float yAxisInput;
        public bool isMouseMovement;

        private void Init()
        {
            thirdPersonMovement = GetComponent<ThirdPersonMovement>();
            playerInput = GetComponent<PlayerInput>();
            playerInput.OnJumpPress += OnJump;

            // Auto-find MobileInput in the scene if not wired via prefab.
            if (mobileInput == null)
            {
                mobileInput = FindObjectOfType<MobileInput>();
            }

            // Decide at runtime which input path we should use.
            isMobileRuntime = Application.isMobilePlatform;
#if UNITY_EDITOR
            if (forceMobileInEditor)
            {
                isMobileRuntime = true;
            }
#endif
            
            Debug.Log($"[ThirdPersonController] Platform: {Application.platform}, IsMobile: {isMobileRuntime}");

#if UNITY_EDITOR
            if (!isMobileRuntime)
            {
                Debug.Log("[ThirdPersonController] To test mobile controls in the Editor, check 'Force Mobile In Editor' on the ThirdPersonController component.");
            }
#endif

            if (mobileInput != null)
            {
                mobileInput.gameObject.SetActive(isMobileRuntime);
            }

            isInitialized = true;
        }

        public void Setup(GameObject target, RuntimeAnimatorController runtimeAnimatorController)
        {
            if (!isInitialized)
            {
                Init();
            }

            avatar = target;
            thirdPersonMovement.Setup(avatar);
            animator = avatar.GetComponent<Animator>();
            animator.runtimeAnimatorController = runtimeAnimatorController;
            animator.applyRootMotion = false;
        }

        private void Update()
        {
            if (avatar == null)
            {
                return;
            }

            if (inputEnabled)
            {
                if (isMobileRuntime && mobileInput != null)
                {
                    // Mobile / touch controls (e.g. WebGL on phones / tablets)
                    var xAxisInput = mobileInput.Horizontal;
                    var verticalInput = mobileInput.Vertical;
                    thirdPersonMovement.Move(xAxisInput, verticalInput);

                    // Simple example: always walk; you can add a separate "run" button later.
                    thirdPersonMovement.SetIsRunning(false);

                    if (mobileInput.JumpPressed)
                    {
                        OnJump();
                    }
                }
                else
                {
                    // Desktop / keyboard controls
                    playerInput.CheckInput();
                    var xAxisInput = playerInput.AxisHorizontal;
                    var verticalInput = isMouseMovement ? yAxisInput : playerInput.AxisVertical;
                    thirdPersonMovement.Move(xAxisInput, verticalInput);
                    thirdPersonMovement.SetIsRunning(playerInput.IsHoldingLeftShift);
                }
            }

            UpdateAnimator();
        }

        private void UpdateAnimator()
        {
            var isGrounded = thirdPersonMovement.IsGrounded();
            animator.SetFloat(MoveSpeedHash, thirdPersonMovement.CurrentMoveSpeed);
            animator.SetBool(IsGroundedHash, isGrounded);
            if (isGrounded)
            {
                fallTimeoutDelta = FALL_TIMEOUT;
                animator.SetBool(FreeFallHash, false);
            }
            else
            {
                if (fallTimeoutDelta >= 0.0f)
                {
                    fallTimeoutDelta -= Time.deltaTime;
                }
                else
                {
                    animator.SetBool(FreeFallHash, true);
                }
            }
        }

        private void OnJump()
        {
            if (thirdPersonMovement.TryJump())
            {
                animator.SetTrigger(JumpHash);
            }
        }
    }
}
