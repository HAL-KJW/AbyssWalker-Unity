using UnityEngine;

namespace CombatLab
{
    public sealed class LabTarget : MonoBehaviour
    {
        [SerializeField] private Vector3 travel;
        [SerializeField, Min(0)] private float frequency = .17f;
        private Vector3 center;
        public string Label { get; private set; }
        private void Awake() { center = transform.position; Label = name; }

        public void Place(float time)
        {
            if (travel != Vector3.zero)
                transform.position = center + travel * Mathf.Sin(time * frequency * Mathf.PI * 2);
        }
    }
}
