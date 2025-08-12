using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerFSM : MonoBehaviour, IDamageable, IAnimatorAttack
    {
        private IState _currentState;
        public Player player;

        private Vector2 _moveInput;
        private Vector2 _mouseLookInput;
        private bool _jumpInput;
        private bool _attackInput;
        private bool _parryInput;

        public GroundCast groundCast;
        public PlayerInput playerInput;
        public PlayerJump playerJump;
        public PlayerAttack playerAttack;

        public ActorAnimator playerAnimator;

        public Rigidbody playerRigidbody;
        public float attackRange = 5f;
        public LayerMask enemyLayer;

        public void Start()
        {
            playerRigidbody = GetComponent<Rigidbody>();
            playerAnimator.Initialize(GetComponent<Animator>());
            playerAttack.Initialize(this);

            InputInit();

            ChangeState(new IdleState(this));
        }

        void InputInit()
        {
            //무브
            playerInput.actions["Move"].performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
            playerInput.actions["Move"].canceled += ctx => _moveInput = Vector2.zero;
            //마우스
            playerInput.actions["Look"].performed += ctx => _mouseLookInput = ctx.ReadValue<Vector2>();
            playerInput.actions["Look"].canceled += ctx => _mouseLookInput = Vector2.zero;
            //점프
            playerInput.actions["Jump"].performed += ctx => _jumpInput = true;
            playerInput.actions["Jump"].canceled += ctx => _jumpInput = false;
            //어택
            playerInput.actions["Attack"].performed += ctx => _attackInput = true;
            playerInput.actions["Attack"].canceled += ctx => _attackInput = false;
            //패리
            playerInput.actions["Parry"].performed += ctx => _parryInput = true;
            playerInput.actions["Parry"].canceled += ctx => _parryInput = false;
        }

        void Update()
        {
            if (_currentState != null)
            {
                _currentState.UpdateState();
            }

            if (!(_currentState is DamagedState))
            {
                if (_jumpInput && groundCast.GetIsGrounded())
                {
                    playerJump.EnterJump();
                }

                if (_attackInput && !playerAnimator.animator.GetCurrentAnimatorStateInfo(1).IsName("Attack"))
                {
                    playerAttack.Attack(player.data.power);
                }

                if (_parryInput && !(_currentState is ParryState))
                {
                    ChangeState(new ParryState(this));
                }
            }
        }

        public void ChangeState(IState newState)
        {
            if (_currentState != null)
            {
                _currentState.ExitState();
            }

            _currentState = newState;

            if (_currentState != null)
            {
                _currentState.EnterState();
            }
        }

        public Vector2 GetMoveInput()
        {
            return _moveInput;
        }

        public Vector2 GetMouseInput()
        {
            return _mouseLookInput;
        }

        public bool GetParryInput()
        {
            return _parryInput;
        }

        public void TakeDamage(float damage, Transform other)
        {
            if (_currentState is ParryState)
            {
                ChangeState(new DamagedState(this, true, other));
            }
            else
            {
                ChangeState(new DamagedState(this, false, other));
            }
        }

        public void OnAnimatorAttack()
        {
            playerAttack.GiveDamage(enemyLayer, attackRange);
        }
    }
}