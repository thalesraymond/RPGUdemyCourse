using UnityEngine;

public class VFXAutoController : MonoBehaviour
{
    [SerializeField] private bool autoDestroy = true;
    [SerializeField] private float destroyDelay = 1.0f;
    
    [Header("Random Position Setup")]
    [SerializeField] private bool randomOffset = true;
    [SerializeField] private bool randomRotation = true;
    [SerializeField] private float xMinOffset = -.3f;
    [SerializeField] private float xMaxOffset = .3f;
    [Space]
    [SerializeField] private float yMinOffset = -.3f;
    [SerializeField] private float yMaxOffset = .3f;

    private void Start()
    {
        this.ApplyRandomOffset();
        this.ApplyRandomRotation();
        
        if (this.autoDestroy)
            Destroy(this.gameObject, this.destroyDelay);
    }

    private void ApplyRandomOffset()
    {
        if(!this.randomOffset)
            return;
        
        var xOffset = Random.Range(this.xMinOffset, this.xMaxOffset);
        var yOffset = Random.Range(this.yMinOffset, this.yMaxOffset);

        this.transform.position += new Vector3(xOffset, yOffset, 0);
    }

    private void ApplyRandomRotation()
    {
        if (!this.randomRotation)
            return;
        
        var rotation = Random.Range(0, 360);
        this.transform.rotation = Quaternion.Euler(0, 0, rotation);
    }
}
