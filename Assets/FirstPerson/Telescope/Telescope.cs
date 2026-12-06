using UnityEngine;

namespace CBD.FirstPerson
{
    [DisallowMultipleComponent]
    public sealed class Telescope : HighlightedInteractable
    {
        [Header("Fixed viewpoint")]
        public Transform observationPoint;
        [Tooltip("Local Euler angles added to the observation point's rotation.")]
        public Vector3 initialViewingDirection;
        [Range(1,150)] public float fieldOfView = 38;
        [Tooltip("Degrees per mouse pixel."), Min(0)] public float sensitivity = 0.09f;
        [Header("Optional limits relative to the initial view")]
        public bool limitHorizontal;
        public Vector2 horizontalLimits = new Vector2(-90,90);
        public bool limitVertical;
        public Vector2 verticalLimits = new Vector2(-60,60);

        public Quaternion InitialRotation => observationPoint.rotation * Quaternion.Euler(initialViewingDirection);
        public override bool CanInteract(GameObject player) => isActiveAndEnabled && observationPoint &&
            player.TryGetComponent<FixedObservation>(out var mode) && mode.Available;
        public override void Interact(GameObject player)
        {
            if (CanInteract(player)) player.GetComponent<FixedObservation>().Enter(this);
        }

        void OnDrawGizmosSelected()
        {
            if (!observationPoint) return;
            var point = observationPoint.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position,point);
            Gizmos.DrawWireSphere(point,0.14f);
            var previous = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(point,InitialRotation,Vector3.one);
            Gizmos.DrawFrustum(Vector3.zero,fieldOfView,1.4f,0.12f,1.6f);
            Gizmos.matrix = previous;
        }
    }
}
