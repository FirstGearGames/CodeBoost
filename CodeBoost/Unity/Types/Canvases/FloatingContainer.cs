#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;
using System.Runtime.CompilerServices;
using CodeBoost.Unity.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CodeBoost.Unity.Types.Canvases
{
    public class FloatingContainer : CanvasGroupFader
    {
        /// <summary>
        /// The RectTransform to move.
        /// </summary>
        [Tooltip("RectTransform to move.")]
        [SerializeField]
        [TabGroup("Components")]
        protected RectTransform RectTransform;
        /// <summary>
        /// True to use edge avoidance.
        /// </summary>
        [Tooltip("True to use edge avoidance.")]
        [SerializeField]
        [TabGroup("Sizing")]
        protected bool UseEdgeAvoidance = true;
        /// <summary>
        /// The amount to avoid screen edges by when being moved.
        /// </summary>
        [Tooltip("How much to avoid screen edges when being moved.")]
        [SerializeField]
        [TabGroup("Sizing")]
        [ShowIf(nameof(UseEdgeAvoidance), true)]
        protected Vector2 EdgeAvoidance;

        /// <summary>
        /// The desired position.
        /// </summary>
        private Vector3 _positionGoal;
        /// <summary>
        /// The desired rotation.
        /// </summary>
        private Quaternion _rotationGoal;
        /// <summary>
        /// The desired scale.
        /// </summary>
        private Vector3 _scaleGoal = Vector3.one;
        /// <summary>
        /// The amount of edge avoidance to use.
        /// </summary>
        private Vector2? _edgeAvoidance;

        /// <summary>
        /// Makes a GameObject a child of this object and sets its local transform values to default.
        /// </summary>
        /// <param name = "child"> GameObject to add. </param>
        public void AddChild(GameObject child)
        {
            if (child is null)
                return;

            Transform childTransform = child.transform;
            childTransform.SetParent(transform);
            childTransform.localPosition = Vector3.zero;
            childTransform.localRotation = Quaternion.identity;
            childTransform.localScale = Vector3.one;
        }

        /// <summary>
        /// The former name of <see cref="AddChild"/>.
        /// </summary>
        /// <param name = "go"> GameObject to add. </param>
        [Obsolete("AttachGameObject was renamed to AddChild; use AddChild instead.")]
        public void AttachGameObject(GameObject go) => AddChild(go);

        /// <summary>
        /// Shows the container.
        /// </summary>
        /// <param name = "position"> Position to use. </param>
        /// <param name = "rotation"> Rotation to use. </param>
        /// <param name = "scale"> Scale to use. </param>
        /// <param name = "pivot"> Pivot for rectTransform. </param>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        public virtual void Show(Vector3 position, Quaternion rotation, Vector3 scale, Vector2 pivot, Vector2? edgeAvoidanceOverride = null)
        {
            SetEdgeAvoidance(edgeAvoidanceOverride, false);
            SetPivot(pivot, false);
            SetPositionRotationAndScale(position, rotation, scale);
            base.Show();
        }

        /// <summary>
        /// Shows the container.
        /// </summary>
        /// <param name = "position"> Position to use. </param>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        public virtual void Show(Vector3 position, Vector2? edgeAvoidanceOverride = null)
        {
            Show(position, Quaternion.identity, Vector3.one, RectTransform.pivot);
        }

        /// <summary>
        /// Shows the container.
        /// </summary>
        /// <param name = "position"> Position to use. </param>
        /// <param name = "rotation"> Rotation to use. </param>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        public virtual void Show(Vector3 position, Quaternion rotation, Vector2? edgeAvoidanceOverride = null)
        {
            Show(position, rotation, Vector3.one, RectTransform.pivot);
        }

        /// <summary>
        /// Shows the container.
        /// </summary>
        /// <param name = "startingPoint"> Transform to use for position, rotation, and scale. </param>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        public virtual void Show(Transform startingPoint, Vector2? edgeAvoidanceOverride = null)
        {
            if (startingPoint is null)
            {
                Debug.LogError("A null Transform cannot be used as the starting point.");
                return;
            }

            Show(startingPoint.position, startingPoint.rotation, startingPoint.localScale, RectTransform.pivot);
        }

        /// <summary>
        /// The former name of <see cref="SetPivot"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "pivot"> New pivot. </param>
        /// <param name = "move"> True to move the RectTransform after updating. </param>
        [Obsolete("UpdatePivot was renamed to SetPivot; override or call SetPivot instead.")]
        public virtual void UpdatePivot(Vector2 pivot, bool move = true)
        {
            RectTransform.pivot = pivot;
            if (move)
                Move();
        }

        /// <summary>
        /// The former name of <see cref="SetPosition"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "move"> True to move towards new position. </param>
        [Obsolete("UpdatePosition was renamed to SetPosition; override or call SetPosition instead.")]
        public virtual void UpdatePosition(Vector3 position, bool move = true)
        {
            _positionGoal = position;
            if (move)
                Move();
        }

        /// <summary>
        /// The former name of <see cref="SetRotation"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "rotation"> Next rotation. </param>
        [Obsolete("UpdateRotation was renamed to SetRotation; override or call SetRotation instead.")]
        public virtual void UpdateRotation(Quaternion rotation, bool move = true)
        {
            _rotationGoal = rotation;
            if (move)
                Move();
        }

        /// <summary>
        /// The former name of <see cref="SetScale"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "scale"> Next scale. </param>
        /// <param name = "move"> True to move the RectTransform after updating. </param>
        [Obsolete("UpdateScale was renamed to SetScale; override or call SetScale instead.")]
        public virtual void UpdateScale(Vector3 scale, bool move = true)
        {
            _scaleGoal = scale;
            if (move)
                Move();
        }

        /// <summary>
        /// The former name of <see cref="SetPositionAndRotation"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "rotation"> Next rotation. </param>
        /// <param name = "move"> True to move the RectTransform after updating. </param>
        [Obsolete("UpdatePositionAndRotation was renamed to SetPositionAndRotation; override or call SetPositionAndRotation instead.")]
        public virtual void UpdatePositionAndRotation(Vector3 position, Quaternion rotation, bool move = true)
        {
            SetPosition(position, false);
            SetRotation(rotation, false);
            if (move)
                Move();
        }

        /// <summary>
        /// The former name of <see cref="SetPositionRotationAndScale"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "rotation"> Next rotation. </param>
        /// <param name = "scale"> Next scale. </param>
        /// <param name = "move"> True to move the RectTransform after updating. </param>
        [Obsolete("UpdatePositionRotationAndScale was renamed to SetPositionRotationAndScale; override or call SetPositionRotationAndScale instead.")]
        public virtual void UpdatePositionRotationAndScale(Vector3 position, Quaternion rotation, Vector3 scale, bool move = true)
        {
            SetPositionAndRotation(position, rotation, false);
            SetScale(scale, false);
            Move();
        }

        /// <summary>
        /// The former name of <see cref="SetEdgeAvoidance"/>, which calls it, so an override written against it still runs.
        /// </summary>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        /// <param name = "move"> True to move the RectTransform after updating. </param>
        [Obsolete("UpdateEdgeAvoidance was renamed to SetEdgeAvoidance; override or call SetEdgeAvoidance instead.")]
        public virtual void UpdateEdgeAvoidance(Vector2? edgeAvoidanceOverride = null, bool move = true)
        {
            _edgeAvoidance = edgeAvoidanceOverride.HasValue ? edgeAvoidanceOverride.Value : EdgeAvoidance;
            if (move)
                Move();
        }

        /// <summary>
        /// Sets the RectTransform pivot.
        /// </summary>
        /// <param name = "pivot"> New pivot. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetPivot(Vector2 pivot, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdatePivot(pivot, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets a new position.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetPosition(Vector3 position, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdatePosition(position, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets a new rotation.
        /// </summary>
        /// <param name = "rotation"> Next rotation. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetRotation(Quaternion rotation, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdateRotation(rotation, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets a new scale.
        /// </summary>
        /// <param name = "scale"> Next scale. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetScale(Vector3 scale, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdateScale(scale, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets a new position and rotation.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "rotation"> Next rotation. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetPositionAndRotation(Vector3 position, Quaternion rotation, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdatePositionAndRotation(position, rotation, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets a new position, rotation, and scale.
        /// </summary>
        /// <param name = "position"> Next position. </param>
        /// <param name = "rotation"> Next rotation. </param>
        /// <param name = "scale"> Next scale. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetPositionRotationAndScale(Vector3 position, Quaternion rotation, Vector3 scale, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdatePositionRotationAndScale(position, rotation, scale, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Sets how much edge avoidance to use. When null, the serialized values are used.
        /// </summary>
        /// <param name = "edgeAvoidanceOverride"> How far to keep the RectTransform from the edge. If null serialized avoidance will be used. </param>
        /// <param name = "move"> True to move the RectTransform after setting. </param>
        public virtual void SetEdgeAvoidance(Vector2? edgeAvoidanceOverride = null, bool move = true)
        {
            // Runs an override of the old name until it moves here.
#pragma warning disable CS0618
            UpdateEdgeAvoidance(edgeAvoidanceOverride, move);
#pragma warning restore CS0618
        }

        /// <summary>
        /// Moves to the configured goals.
        /// </summary>
        protected virtual void Move()
        {
            // Update scale first so edge avoidance takes it into consideration.
            RectTransform.localScale = _scaleGoal;

            Vector2 position = _positionGoal;
            if (UseEdgeAvoidance)
            {
                Vector2 avoidance = _edgeAvoidance.HasValue ? _edgeAvoidance.Value : EdgeAvoidance;
                position = RectTransform.GetOnScreenPosition(_positionGoal, avoidance);
            }

            RectTransform.SetPositionAndRotation(position, _rotationGoal);
        }
    }
}

#endif