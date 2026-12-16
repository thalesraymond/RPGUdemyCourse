using System;
using BaseEntity;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UIMiniHealthBar : MonoBehaviour
    {
        private Entity _entity;
        private EntityHealth _entityHealth;
        private Slider _slider;

        private void Awake()
        {
            this._entity = this.GetComponentInParent<Entity>();
            this._entityHealth = this._entity.GetComponent<EntityHealth>();
            this._slider = this.GetComponent<Slider>();
        }

        private void Start()
        {
            this._slider.value = this._entityHealth.CurrentHealth / this._entityHealth.MaxHealth;
        }

        private void OnEnable()
        {
            this._entity.OnFlipped += this.OnFlipped;
            this._entityHealth.OnHealthChanged += this.OnHealthChanged;
        }

        private void OnDisable()
        {
            this._entity.OnFlipped -= this.OnFlipped;
            this._entityHealth.OnHealthChanged -= this.OnHealthChanged;
        }

        private void OnFlipped() => this.transform.rotation = Quaternion.identity;

        private void OnHealthChanged(float currentHealth, float maxHealth)
        {
            this._slider.value = currentHealth / maxHealth;
        }
    }
}
