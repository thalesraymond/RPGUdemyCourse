using BaseEntity;
using SharedBehavioursInterfaces;
using UnityEngine;

public class Chest : MonoBehaviour, IDamageable
{
    private static readonly int Open = Animator.StringToHash("open");

    private Animator Animator => this.GetComponentInChildren<Animator>();
    private Rigidbody2D Rigidbody2D => this.GetComponent<Rigidbody2D>();
    private EntityVFX EntityVFX => this.GetComponent<EntityVFX>();
    
    [SerializeField] private Vector2 openVelocity = new(0, 3);
    


    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damage, Transform attacker)
    {
        this.Animator.SetBool(Open, true);
        this.Rigidbody2D.linearVelocity = this.openVelocity;
        this.EntityVFX.PlayOnDamageVFX();
        
        //drop items
    }
}
