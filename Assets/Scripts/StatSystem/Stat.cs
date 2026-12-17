using System;
using UnityEngine;

namespace StatSystem
{
    [Serializable]
    public class Stat
    {
        [SerializeField] public float baseValue;

        public float GetValue()
        {
            return this.baseValue;
        }
    }
}
