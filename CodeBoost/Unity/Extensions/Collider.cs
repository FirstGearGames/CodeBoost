#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using UnityEngine;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Calculates world-space shapes for three-dimensional physics queries.
    /// </summary>
    public static class ColliderExtensions
    {
        /// <summary>
        /// Computes the world center and scaled half extents of a box for an overlap query.
        /// </summary>
        /// <param name="boxCollider">The source box.</param>
        /// <param name="center">The world position of the box center.</param>
        /// <param name="halfExtents">Half the scaled size along each box axis.</param>
        public static void GetBoxOverlapShape(this BoxCollider boxCollider, out Vector3 center, out Vector3 halfExtents)
        {
            Transform cachedTransform = boxCollider.transform;

            // DO NOT USE UNITY'S VECTOR OPERATIONS IN HOT PATHS, UNITY DOESN'T OPTIMISE THEM

            center = cachedTransform.TransformPoint(boxCollider.center);

            Vector3 lossyScale = cachedTransform.lossyScale;

            Vector3 size = boxCollider.size;

            float x = size.x * 0.5f * lossyScale.x;
            float y = size.y * 0.5f * lossyScale.y;
            float z = size.z * 0.5f * lossyScale.z;

            halfExtents = new(x, y, z);
        }

        /// <summary>
        /// The former name of <see cref="GetBoxOverlapShape"/>.
        /// </summary>
        [System.Obsolete("GetBoxOverlapParams was renamed to GetBoxOverlapShape; use GetBoxOverlapShape instead.")]
        public static void GetBoxOverlapParams(this BoxCollider boxCollider, out Vector3 center, out Vector3 halfExtents) => boxCollider.GetBoxOverlapShape(out center, out halfExtents);

        /// <summary>
        /// Computes the world-space end spheres of a capsule for a cast.
        /// </summary>
        /// <param name="capsuleCollider">The source capsule.</param>
        /// <param name="point1">The center of the first end sphere.</param>
        /// <param name="point2">The center of the opposite end sphere.</param>
        /// <param name="radius">The scaled radius shared by both spheres.</param>
        public static void GetCapsuleCastShape(this CapsuleCollider capsuleCollider, out Vector3 point1, out Vector3 point2, out float radius)
        {
            Transform cachedTransform = capsuleCollider.transform;

            Vector3 lossyScale = cachedTransform.lossyScale;

            // Use System.Math instead of UnityEngine.Mathf because it's much faster.

            float absX = System.Math.Abs(lossyScale.x);
            float absY = System.Math.Abs(lossyScale.y);
            float absZ = System.Math.Abs(lossyScale.z);

            float height;

            Vector3 direction;

            switch (capsuleCollider.direction)
            {
                case 1:
                {
                    radius = capsuleCollider.radius * System.Math.Max(absX, absZ);

                    height = capsuleCollider.height * absY;

                    direction = Vector3.up;

                    break;
                }

                case 2:
                {
                    radius = capsuleCollider.radius * System.Math.Max(absX, absY);

                    height = capsuleCollider.height * absZ;

                    direction = Vector3.forward;

                    break;
                }

                default:
                {
                    // Falling back to X is Unity's default behaviour.

                    radius = capsuleCollider.radius * System.Math.Max(absY, absZ);

                    height = capsuleCollider.height * absX;

                    direction = Vector3.right;

                    break;
                }
            }

            Vector3 center = cachedTransform.TransformPoint(capsuleCollider.center);

            Vector3 offset = height < radius * 2.0f ? Vector3.zero : cachedTransform.TransformDirection(direction * (height * 0.5f - radius));

            // DO NOT USE UNITY'S  VECTOR OPERATIONS IN HOT PATHS, UNITY DOESN'T OPTIMISE THEM

            float x1 = center.x + offset.x;
            float y1 = center.y + offset.y;
            float z1 = center.z + offset.z;

            float x2 = center.x - offset.x;
            float y2 = center.y - offset.y;
            float z2 = center.z - offset.z;

            point1 = new(x1, y1, z1);

            point2 = new(x2, y2, z2);
        }

        /// <summary>
        /// The former name of <see cref="GetCapsuleCastShape"/>.
        /// </summary>
        [System.Obsolete("GetCapsuleCastParams was renamed to GetCapsuleCastShape; use GetCapsuleCastShape instead.")]
        public static void GetCapsuleCastParams(this CapsuleCollider capsuleCollider, out Vector3 point1, out Vector3 point2, out float radius) => capsuleCollider.GetCapsuleCastShape(out point1, out point2, out radius);

        /// <summary>
        /// Computes a sphere for an overlap query.
        /// </summary>
        /// <param name="sphereCollider">The source sphere.</param>
        /// <param name="center">The world position of the sphere center.</param>
        /// <param name="radius">The radius scaled by the largest absolute scale component.</param>
        public static void GetSphereOverlapShape(this SphereCollider sphereCollider, out Vector3 center, out float radius)
        {
            Transform cachedTransform = sphereCollider.transform;

            center = cachedTransform.TransformPoint(sphereCollider.center);

            Vector3 lossyScale = cachedTransform.lossyScale;

            // Use System.Math instead of UnityEngine.Mathf because it's much faster.

            float x = System.Math.Abs(lossyScale.x);
            float y = System.Math.Abs(lossyScale.y);
            float z = System.Math.Abs(lossyScale.z);

            // Two calls of Math.Max are faster than a single Mathf.Max call because Math.Max doesn't allocate memory and doesn't use loops.

            radius = sphereCollider.radius * System.Math.Max(System.Math.Max(x, y), z);
        }

        /// <summary>
        /// The former name of <see cref="GetSphereOverlapShape"/>.
        /// </summary>
        [System.Obsolete("GetSphereOverlapParams was renamed to GetSphereOverlapShape; use GetSphereOverlapShape instead.")]
        public static void GetSphereOverlapParams(this SphereCollider sphereCollider, out Vector3 center, out float radius) => sphereCollider.GetSphereOverlapShape(out center, out radius);
    }

    /// <summary>
    /// Calculates world-space shapes for two-dimensional overlap queries.
    /// </summary>
    public static class Collider2DExtensions
    {
        /// <summary>
        /// Computes the world center and scaled half extents of a two-dimensional box.
        /// </summary>
        /// <param name="boxCollider">The source box.</param>
        /// <param name="center">The transformed collider offset.</param>
        /// <param name="halfExtents">Half the scaled size along each box axis.</param>
        public static void GetBox2DOverlapShape(this BoxCollider2D boxCollider, out Vector3 center, out Vector3 halfExtents)
        {
            Transform cachedTransform = boxCollider.transform;

            // DO NOT USE UNITY'S VECTOR OPERATIONS IN HOT PATHS, UNITY DOESN'T OPTIMISE THEM

            center = cachedTransform.TransformPoint(boxCollider.offset);

            Vector3 lossyScale = cachedTransform.lossyScale;

            Vector3 size = boxCollider.size;

            float x = size.x * 0.5f * lossyScale.x;
            float y = size.y * 0.5f * lossyScale.y;
            float z = size.z * 0.5f * lossyScale.z;

            halfExtents = new(x, y, z);
        }

        /// <summary>
        /// The former name of <see cref="GetBox2DOverlapShape"/>.
        /// </summary>
        [System.Obsolete("GetBox2DOverlapParams was renamed to GetBox2DOverlapShape; use GetBox2DOverlapShape instead.")]
        public static void GetBox2DOverlapParams(this BoxCollider2D boxCollider, out Vector3 center, out Vector3 halfExtents) => boxCollider.GetBox2DOverlapShape(out center, out halfExtents);

        /// <summary>
        /// Computes the world center and scaled radius of a circle for an overlap query.
        /// </summary>
        /// <param name="circleCollider">The source circle.</param>
        /// <param name="center">The transformed collider offset.</param>
        /// <param name="radius">The scaled circle radius.</param>
        public static void GetCircleOverlapShape(this CircleCollider2D circleCollider, out Vector3 center, out float radius)
        {
            Transform cachedTransform = circleCollider.transform;
            Vector3 offset = new(circleCollider.offset.x, circleCollider.offset.y, circleCollider.transform.position.z);
            center = cachedTransform.TransformPoint(offset);

            Vector3 lossyScale = cachedTransform.lossyScale;

            // Use System.Math instead of UnityEngine.Mathf because it's much faster.

            float x = System.Math.Abs(lossyScale.x);
            float y = System.Math.Abs(lossyScale.y);
            float z = System.Math.Abs(lossyScale.z);

            // Two calls of Math.Max are faster than a single Mathf.Max call because Math.Max doesn't allocate memory and doesn't use loops.

            radius = circleCollider.radius * System.Math.Max(System.Math.Max(x, y), z);
        }

        /// <summary>
        /// The former name of <see cref="GetCircleOverlapShape"/>.
        /// </summary>
        [System.Obsolete("GetCircleOverlapParams was renamed to GetCircleOverlapShape; use GetCircleOverlapShape instead.")]
        public static void GetCircleOverlapParams(this CircleCollider2D circleCollider, out Vector3 center, out float radius) => circleCollider.GetCircleOverlapShape(out center, out radius);
    }
}

#endif