using UnityEngine;

// https://stackoverflow.com/questions/52179975/make-child-unaffected-by-parents-rotation-unity
public class IgnoreParentRotation : MonoBehaviour
{
    [SerializeField] private bool _compensatesAllParents;

    Quaternion lastParentRotation;

    private void Start()
    {
        lastParentRotation = _compensatesAllParents ? transform.parent.rotation : transform.parent.localRotation;
    }

    private void Update()
    {
        transform.localRotation *= Quaternion.Inverse(_compensatesAllParents ? transform.parent.rotation : transform.parent.localRotation) * lastParentRotation;
        lastParentRotation = _compensatesAllParents ? transform.parent.rotation : transform.parent.localRotation;
    }
}
