using UnityEngine;

public class MainMenuCamera : MonoBehaviour
{
    [SerializeField] private float _animSpeed;
    private float _angleY = 0f;

    void Awake()
    {
        _angleY = Random.Range(0, 359);
    }

    void Update()
    {
        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, _angleY, transform.rotation.eulerAngles.z);
        _angleY += Time.deltaTime * _animSpeed;
        if(_angleY >= 360) _angleY = _angleY - 360;
    }
}