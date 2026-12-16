using System;
using System.Collections;
using UnityEngine;

namespace BaseEntity
{
    public class Entity : MonoBehaviour
    {
        public event Action OnFlipped;
        
        protected StateMachine StateMachine { get; private set; }
    
        [Header("Base Movement Settings")]
        [SerializeField] public float moveSpeed = 5f;
    
        [Header("Base Ground Detection")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckDistance = 0.1f;
        [SerializeField] protected LayerMask groundLayer;
        
        [Header("Base Wall Detection")]
        [SerializeField] private float wallCheckDistance = 0.1f;
        [SerializeField] private Transform primaryWallCheck;
        [SerializeField] private Transform secondaryWallCheck;
        public bool IsBodyFullyTouchingWall { get; private set; }
        public bool IsTouchingWall { get; private set; }

        public int FacingDirection { get; private set; } = 1;
    
        public Rigidbody2D RigidBody2D { get; private set; }
        public Animator Animator { get; private set; }
    
        private bool _isKnockbackActive;
        private Coroutine _knockbackCoroutine;

        public bool IsGrounded { get; private set; }
    
        protected EntityHealth EntityHealth { get; private set; }
        public bool IsDead => this.EntityHealth != null && this.EntityHealth.IsDead;
    
        protected virtual void Awake()
        {
            this.StateMachine = new StateMachine();
            this.Animator = this.GetComponentInChildren<Animator>();
            this.RigidBody2D = this.GetComponent<Rigidbody2D>();
            this.EntityHealth = this.GetComponent<EntityHealth>();
        }

        protected virtual void Update()
        {
            this.SetIsGrounded();
            this.SetIsTouchingWall();
        
            // Update the current state
            this.StateMachine.UpdateActiveState();
        }

        protected virtual void Start()
        {
            // Base 
        }
    
        private void SetIsGrounded()
        {
            var hit = Physics2D.Raycast(this.groundCheck.position, 
                Vector2.down, 
                this.groundCheckDistance, 
                this.groundLayer);
            
            this.IsGrounded = hit.collider;
        }
    
        private void SetIsTouchingWall()
        {
            var direction = this.FacingDirection > 0 ? Vector2.right : Vector2.left;
            
            var hit = Physics2D.Raycast(this.primaryWallCheck.position, 
                direction * this.wallCheckDistance, 
                this.wallCheckDistance, 
                this.groundLayer);
            
            var hitSecondary = Physics2D.Raycast(this.secondaryWallCheck.position, 
                direction * this.wallCheckDistance, 
                this.wallCheckDistance, 
                this.groundLayer);
            
            this.IsTouchingWall = hit.collider is not null || hitSecondary.collider is not null;
            
            this.IsBodyFullyTouchingWall = hit.collider is not null && hitSecondary.collider is not null;
        }
    
        public void SetVelocity(Vector2 velocity)
        {
            if(this._isKnockbackActive)
                return;

            this.RigidBody2D.linearVelocity = velocity;
            
            this.HandleRotate(this.RigidBody2D.linearVelocity.x);
        }
        
        public void SetHorizontalVelocity(float velocity)
        {
            if(this._isKnockbackActive)
                return;

            this.RigidBody2D.linearVelocity = new Vector2(velocity, this.RigidBody2D.linearVelocity.y);
        }

        public void HandleRotate(float xDirection)
        {
            switch (xDirection)
            {
                case 0:
                    return;
                case > 0 when this.FacingDirection != 1:
                case < 0 when this.FacingDirection != -1:
                    this.Flip();
                    break;
            }
        }

        public void Flip()
        {
            this.transform.Rotate(0,180,0);
            
            this.FacingDirection *= -1;
            
            this.OnFlipped?.Invoke();
        }
    
        public void CalCurrentStateAnimationTrigger()
        {
            this.StateMachine.CurrentState.CallAnimationTrigger();
        }

        public void ReceiveKnockback(Vector2 force, float duration)
        {
            this.CancelKnockback();

            this._knockbackCoroutine = this.StartCoroutine(this.ReceiveKnockbackCoroutine(force, duration));
        }

        public void CancelKnockback()
        {
            if (this._knockbackCoroutine != null)
            {
                this.StopCoroutine(this._knockbackCoroutine);
                this._knockbackCoroutine = null;
            }

            this._isKnockbackActive = false;
        }

        private IEnumerator ReceiveKnockbackCoroutine(Vector2 force, float duration)
        {   
            this._isKnockbackActive = true;
        
            this.RigidBody2D.linearVelocity = force;
        
            yield return new WaitForSeconds(duration);
        
            this._isKnockbackActive = false;
            this._knockbackCoroutine = null;
        
            this.RigidBody2D.linearVelocity = Vector2.zero;
        }
    
    
    
        protected virtual void OnDrawGizmosSelected()
        {
            if (this.groundCheck == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawSphere(this.groundCheck.position, 0.01f);
            Gizmos.DrawLine(
                this.groundCheck.position,
                this.groundCheck.position
                + Vector3.down * this.groundCheckDistance
            );
            
            if (this.primaryWallCheck == null || this.secondaryWallCheck == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(this.primaryWallCheck.position, 0.01f);
            Gizmos.DrawLine(
                this.primaryWallCheck.position,
                this.primaryWallCheck.position
                + Vector3.right * this.wallCheckDistance * this.FacingDirection
            );
            
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(this.secondaryWallCheck.position, 0.01f);
            Gizmos.DrawLine(
                this.secondaryWallCheck.position,
                this.secondaryWallCheck.position
                + Vector3.right * this.wallCheckDistance * this.FacingDirection
            );
        }
    
    

    }
}
