using BaseEntity;
using SharedBehavioursInterfaces;
using StatSystem;
using UnityEngine;

public class Chest : MonoBehaviour, IDamageable
{
    private static readonly int Open = Animator.StringToHash("open");

    private bool _isOpened;
    private Animator _animator;
    private Rigidbody2D _rigidbody2D;
    private EntityVFX _entityVFX;
    
    [SerializeField] private Vector2 openVelocity = new(0, 3);

    private void Awake()
    {
        this._animator = this.GetComponentInChildren<Animator>();
        this._rigidbody2D = this.GetComponent<Rigidbody2D>();
        this._entityVFX = this.GetComponent<EntityVFX>();
    }

    public bool TakeDamage(PhysicalDamage damage, ElementalDamage elementalDamage, Transform attacker)
    {
        if (this._isOpened) return false;
        this._isOpened = true;
        
        this._animator.SetBool(Open, true);
        this._rigidbody2D.linearVelocity = this.openVelocity;
        this._entityVFX.PlayOnDamageVFX();
        
        //drop items
        return true;
    }
}
