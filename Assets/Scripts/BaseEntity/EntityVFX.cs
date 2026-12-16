using System.Collections;
using UnityEngine;

namespace BaseEntity
{
    public class EntityVFX : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private Material _originalMaterial;
        private Coroutine _onDamageVFXCoroutine;
    
        [Header("On Taking Damage VFX")]
        [SerializeField] private Material onDamageMaterial;
        [SerializeField] private float onDamageVFXDuration = .2f;
        
        [Header("On Doing Damage VFX")]
        [SerializeField] private GameObject hitVFXPrefab;
        [SerializeField] private Color hitColor = Color.white;
        
        

        private void Awake()
        {
            this._spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
            this._originalMaterial = this._spriteRenderer.material;
        }

        public void CreateOnHitVFX(Transform target)
        {
            if (this.hitVFXPrefab == null)
            {
                Debug.LogWarning("No hit VFX prefab assigned");
                return;
            }
            
            var hitVFX =Instantiate(this.hitVFXPrefab, target.position, Quaternion.identity);
            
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
