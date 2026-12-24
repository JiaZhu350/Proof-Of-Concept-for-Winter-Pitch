using UnityEngine;

public class Katana : MonoBehaviour
{
    [SerializeField] private float _relativeHeight = 0.5f;
    
    [Header("Slash Parameters")]
    [SerializeField] private float _xExtent = 2.0f;
    [SerializeField] private float _yExtent = 1.0f;   
    [SerializeField] private float _zExtent = 1.5f;

    // Update is called once per frame
    void Update()
    {
        
    }

    void Attack()
    {
        Physics.BoxCastAll(transform.position, new Vector3(_xExtent/2,_yExtent/2,_zExtent/2), Vector3.forward);
        
    }
}
