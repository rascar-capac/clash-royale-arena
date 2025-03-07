using Borodar.FarlandSkies.LowPoly;
using UnityEngine;

public class CloudsRotator : MonoBehaviour
{
    [SerializeField] private SkyboxController _controller;
    [SerializeField] private float _revolutionPeriod = 10f;

    private float rotation;

    private void Update()
    {
        rotation += Time.deltaTime * 360f / _revolutionPeriod;
        rotation = Mathf.Repeat(rotation, 360f);
        _controller.CloudsRotation = rotation;
    }
}
