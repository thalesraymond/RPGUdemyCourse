using System.Collections;
using UnityEngine;

namespace BaseEntity
{
    public class EntityVFX : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private Material _originalMaterial;
        private Coroutine _onDamageVFXCoroutine;
        private Entity _entity;
    
        [Header("On Taking Damage VFX")]
        [SerializeField] private Material onDamageMaterial;
        [SerializeField] private float onDamageVFXDuration = .2f;
        
        [Header("On Doing Damage VFX")]
        [SerializeField] private GameObject hitVFXPrefab;
        [SerializeField] private Color hitColor = Color.white;
        [SerializeField] private GameObject critHitVfx;
        

        private void Awake()
        {
            this._spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
            this._originalMaterial = this._spriteRenderer.material;
            this._entity = this.GetComponent<Entity>();
        }

        public void CreateOnHitVFX(Transform target, bool isCrit)
        {
            if (this.hitVFXPrefab == null)
            {
                Debug.LogWarning("No hit VFX prefab assigned");
                return;
            }
            
            if(this.critHitVfx == null)
            {
                Debug.LogWarning("No crit hit VFX prefab assigned");
                return;
            }
            
            
            var hitVFX = isCrit 
                ? Instantiate(this.critHitVfx, target.position, this._entity.transform.rotation) 
                : Instantiate(this.hitVFXPrefab, target.position, this._entity.transform.rotation);
            
            if (!isCrit)
                hitVFX.GetComponentInChildren<SpriteRenderer>().color = this.hitColor;
        }
    
        private IEnumerator OnDamageVFXCoroutine()
        {
            this._spriteRenderer.material = this.onDamageMaterial;
        
            yield return new WaitForSeconds(this.onDamageVFXDuration);
        
            this._spriteRenderer.material = this._originalMaterial;
            this._onDamageVFXCoroutine = null;
        }

        public void PlayOnDamageVFX()
        {
            if(this._onDamageVFXCoroutine != null) 
                this.StopCoroutine(this._onDamageVFXCoroutine);
            
            this._onDamageVFXCoroutine = this.StartCoroutine(this.OnDamageVFXCoroutine());
        }
    }
}
