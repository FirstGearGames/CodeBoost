#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System.Collections.Generic;
using UnityEngine;

namespace CodeBoost.Unity.Types
{
    /// <summary>
    /// Recycles instances of prefabs: a returned instance is deactivated and parked, and a later rent of its prefab reactivates it
    /// instead of instantiating a new one. Each rent mirrors the matching <see cref="Object.Instantiate(Object)"/> overload.
    /// </summary>
    /// <remarks>
    /// <para>
    /// One pool serves the whole game through the static methods, made on the first rent as a "Prefab Pool" object under the
    /// <see cref="DontDestroyOnLoadRoot"/>. Only the reference to it is static: the parked instances and everything the pool tracks
    /// live on that object, so they go with it when play ends or Unity shuts down.
    /// </para>
    /// <para>
    /// The pool runs the delayed returns each frame, and destroys pools left idle and instances parked longer than the expiration
    /// duration. Reactivating a parked instance runs its OnEnable but not its Awake, so per-use state is set up in OnEnable.
    /// </para>
    /// </remarks>
    public sealed class PrefabPool : MonoBehaviour
    {
        /// <summary>
        /// How long, in seconds, a prefab's pool may sit idle or an instance stay parked before it is destroyed. Zero or less keeps them.
        /// </summary>
        private float _expirationDuration = DefaultExpirationDuration;
        /// <summary>
        /// Every prefab's parked instances, walked one per frame for expiry.
        /// </summary>
        private readonly List<ParkedInstances> _parkedInstancesList = new();
        /// <summary>
        /// The parked instances of each prefab.
        /// </summary>
        private readonly Dictionary<GameObject, ParkedInstances> _parkedInstancesByPrefab = new();
        /// <summary>
        /// The prefab each rented instance is an instance of.
        /// </summary>
        private readonly Dictionary<GameObject, GameObject> _prefabsByRentedInstance = new();
        /// <summary>
        /// Rented instances to return once their time comes.
        /// </summary>
        private readonly Dictionary<GameObject, float> _returnTimesByInstance = new();
        /// <summary>
        /// Instances whose return time has come this frame, reused so the walk allocates nothing.
        /// </summary>
        private readonly List<GameObject> _dueInstances = new();
        /// <summary>
        /// The parked instances the expiry walk checks next.
        /// </summary>
        private int _nextExpiryIndex;
        /// <summary>
        /// The pool, made on the first rent and cleared when it is destroyed.
        /// </summary>
        private static PrefabPool _instance;
        /// <summary>
        /// The expiration duration a pool starts with, in seconds.
        /// </summary>
        private const float DefaultExpirationDuration = 60f;

        /// <summary>
        /// Rents an instance of a prefab at the prefab's own position and rotation, with no parent.
        /// </summary>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <returns>The instance.</returns>
        public static GameObject Rent(GameObject prefab)
        {
            Transform prefabTransform = prefab.transform;

            return GetOrCreateInstance().RentInstance(prefab, prefabTransform.position, prefabTransform.rotation, parent: null);
        }

        /// <summary>
        /// Rents an instance of a prefab under a parent.
        /// </summary>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <param name="parent">The transform to parent the instance to.</param>
        /// <param name="instantiateInWorldSpace">True to keep the prefab's world pose under the parent; false to take it relative to the parent.</param>
        /// <returns>The instance.</returns>
        public static GameObject Rent(GameObject prefab, Transform parent, bool instantiateInWorldSpace = true) => GetOrCreateInstance().RentInstance(prefab, parent, instantiateInWorldSpace);

        /// <summary>
        /// Rents an instance of a prefab at a position and rotation, with no parent.
        /// </summary>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <param name="position">The instance's world position.</param>
        /// <param name="rotation">The instance's world rotation.</param>
        /// <returns>The instance.</returns>
        public static GameObject Rent(GameObject prefab, Vector3 position, Quaternion rotation) => GetOrCreateInstance().RentInstance(prefab, position, rotation, parent: null);

        /// <summary>
        /// Rents an instance of a prefab at a position and rotation, under a parent.
        /// </summary>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <param name="position">The instance's world position.</param>
        /// <param name="rotation">The instance's world rotation.</param>
        /// <param name="parent">The transform to parent the instance to, keeping its world pose, or null for none.</param>
        /// <returns>The instance.</returns>
        public static GameObject Rent(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent) => GetOrCreateInstance().RentInstance(prefab, position, rotation, parent);

        /// <summary>
        /// Rents an instance of a prefab at the prefab's own position and rotation, with no parent, and returns a component of it.
        /// </summary>
        /// <typeparam name="T0">The component to return.</typeparam>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <returns>The component.</returns>
        public static T0 Rent<T0>(GameObject prefab) where T0 : Component => Rent(prefab).GetComponent<T0>();

        /// <summary>
        /// Rents an instance of a prefab at a position and rotation, with no parent, and returns a component of it.
        /// </summary>
        /// <typeparam name="T0">The component to return.</typeparam>
        /// <param name="prefab">The prefab to rent an instance of.</param>
        /// <param name="position">The instance's world position.</param>
        /// <param name="rotation">The instance's world rotation.</param>
        /// <returns>The component.</returns>
        public static T0 Rent<T0>(GameObject prefab, Vector3 position, Quaternion rotation) where T0 : Component => Rent(prefab, position, rotation).GetComponent<T0>();

        /// <summary>
        /// Returns a rented instance once a delaySeconds has passed, as <see cref="Object.Destroy(Object, float)"/> destroys after one. With no
        /// pool, nothing was rented from one, so the instance is destroyed after the delaySeconds instead.
        /// </summary>
        /// <param name="instance">The instance to return.</param>
        /// <param name="delaySeconds">Seconds to wait before returning it.</param>
        public static void Return(GameObject instance, float delaySeconds)
        {
            if (instance == null)
                return;

            if (_instance == null)
                Destroy(instance, delaySeconds);
            else
                _instance._returnTimesByInstance[instance] = Time.time + delaySeconds;
        }

        /// <summary>
        /// Returns a rented instance, deactivated, for a later rent of its prefab. An instance the pool did not rent out is destroyed
        /// instead, as is any instance once the pool is gone, so a return never makes a pool.
        /// </summary>
        /// <param name="instance">The instance to return.</param>
        public static void Return(GameObject instance)
        {
            if (instance is null)
                return;

            if (_instance == null)
                Destroy(instance);
            else
                _instance.ReturnInstance(instance);
        }

        /// <summary>
        /// Destroys every parked instance. Instances still rented out stay rented and may still be returned.
        /// </summary>
        public static void Clear()
        {
            if (_instance != null)
                _instance.ClearInstance();
        }

        /// <summary>
        /// Sets how long, in seconds, a prefab's pool may sit idle or an instance stay parked before it is destroyed. Zero or less keeps
        /// them. Makes the pool if there is none, so it applies from the first rent.
        /// </summary>
        /// <param name="expirationSeconds">The duration, in seconds.</param>
        public static void SetExpirationDuration(float expirationSeconds) => GetOrCreateInstance()._expirationDuration = expirationSeconds;

        /// <summary>
        /// Rents an instance under a parent.
        /// </summary>
        private GameObject RentInstance(GameObject prefab, Transform parent, bool instantiateInWorldSpace)
        {
            GameObject instance = Take(prefab);
            Transform prefabTransform = prefab.transform;
            Transform instanceTransform = instance.transform;

            if (instantiateInWorldSpace)
            {
                instanceTransform.SetParent(parent, worldPositionStays: true);
                instanceTransform.SetPositionAndRotation(prefabTransform.position, prefabTransform.rotation);
            }
            else
            {
                instanceTransform.SetParent(parent, worldPositionStays: false);
                instanceTransform.localPosition = prefabTransform.localPosition;
                instanceTransform.localRotation = prefabTransform.localRotation;
            }

            return Activate(instance, prefab);
        }

        /// <summary>
        /// Rents an instance at a position and rotation, under a parent or none.
        /// </summary>
        private GameObject RentInstance(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
            GameObject instance = Take(prefab);
            Transform instanceTransform = instance.transform;
            instanceTransform.SetParent(parent, worldPositionStays: true);
            instanceTransform.SetPositionAndRotation(position, rotation);

            return Activate(instance, prefab);
        }

        /// <summary>
        /// Parks a rented instance for a later rent of its prefab, or destroys one this pool did not rent out.
        /// </summary>
        private void ReturnInstance(GameObject instance)
        {
            // A return replaces any delayed one still waiting, and an instance destroyed while out is forgotten.
            _returnTimesByInstance.Remove(instance);

            if (!_prefabsByRentedInstance.Remove(instance, out GameObject prefab) || instance == null)
            {
                Destroy(instance);

                return;
            }

            GetOrCreateParkedInstances(prefab).Park(instance);
        }

        /// <summary>
        /// Destroys every parked instance.
        /// </summary>
        private void ClearInstance()
        {
            for (int index = 0; index < _parkedInstancesList.Count; index++)
                _parkedInstancesList[index].Destroy();

            _parkedInstancesList.Clear();
            _parkedInstancesByPrefab.Clear();
            _nextExpiryIndex = 0;
        }

        /// <summary>
        /// Returns the instances whose delay has passed, and checks one prefab's parked instances for expiry.
        /// </summary>
        private void Update()
        {
            if (_returnTimesByInstance.Count > 0)
                ReturnDueInstances();

            if (_expirationDuration > 0f && _parkedInstancesList.Count > 0)
                ExpireNext();
        }

        /// <summary>
        /// Lets go of the reference, so a later rent makes a new pool.
        /// </summary>
        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        /// <summary>
        /// Takes a parked instance of a prefab, or instantiates one when none is parked.
        /// </summary>
        /// <param name="prefab">The prefab to take an instance of.</param>
        /// <returns>The instance, still inactive when it was parked.</returns>
        private GameObject Take(GameObject prefab)
        {
            if (GetOrCreateParkedInstances(prefab).TryTake(out GameObject instance))
                return instance;

            return Instantiate(prefab);
        }

        /// <summary>
        /// Records which prefab a rented instance is an instance of and gives it the prefab's active state.
        /// </summary>
        /// <param name="instance">The rented instance.</param>
        /// <param name="prefab">The prefab it is an instance of.</param>
        /// <returns><paramref name="instance"/>.</returns>
        private GameObject Activate(GameObject instance, GameObject prefab)
        {
            _prefabsByRentedInstance[instance] = prefab;
            // A recycled instance may have been scaled in its last use; a new one starts at the prefab's scale.
            instance.transform.localScale = prefab.transform.localScale;
            instance.SetActive(prefab.activeSelf);

            return instance;
        }

        /// <summary>
        /// Returns the parked instances of a prefab, creating them the first time.
        /// </summary>
        /// <param name="prefab">The prefab.</param>
        /// <returns>The prefab's parked instances.</returns>
        private ParkedInstances GetOrCreateParkedInstances(GameObject prefab)
        {
            if (_parkedInstancesByPrefab.TryGetValue(prefab, out ParkedInstances parkedInstances))
                return parkedInstances;

            parkedInstances = new(prefab, transform);
            _parkedInstancesList.Add(parkedInstances);
            _parkedInstancesByPrefab[prefab] = parkedInstances;

            return parkedInstances;
        }

        /// <summary>
        /// Returns every instance whose delay has passed.
        /// </summary>
        private void ReturnDueInstances()
        {
            float time = Time.time;

            foreach (KeyValuePair<GameObject, float> returnTime in _returnTimesByInstance)
            {
                if (time >= returnTime.Value)
                    _dueInstances.Add(returnTime.Key);
            }

            // Returned after the walk, since a return removes the instance from the dictionary walked.
            for (int index = 0; index < _dueInstances.Count; index++)
                ReturnInstance(_dueInstances[index]);

            _dueInstances.Clear();
        }

        /// <summary>
        /// Destroys the next prefab's parked instances when they have sat idle past the expiration duration, or those parked that long otherwise.
        /// </summary>
        private void ExpireNext()
        {
            if (_nextExpiryIndex >= _parkedInstancesList.Count)
                _nextExpiryIndex = 0;

            ParkedInstances parkedInstances = _parkedInstancesList[_nextExpiryIndex];

            if (Time.time - parkedInstances.LastUsedTime < _expirationDuration)
            {
                parkedInstances.DestroyParkedLongerThan(_expirationDuration);
                _nextExpiryIndex++;

                return;
            }

            parkedInstances.Destroy();
            _parkedInstancesByPrefab.Remove(parkedInstances.Prefab);
            _parkedInstancesList.RemoveAt(_nextExpiryIndex);
        }

        /// <summary>
        /// Returns the pool, making it under the <see cref="DontDestroyOnLoadRoot"/> the first time.
        /// </summary>
        /// <remarks>Unity's == finds a pool destroyed with its object, as at the end of play, missing, so a later rent makes a new one.</remarks>
        private static PrefabPool GetOrCreateInstance()
        {
            if (_instance != null)
                return _instance;

            GameObject poolObject = new("Prefab Pool");
            poolObject.transform.SetParent(DontDestroyOnLoadRoot.GetOrCreateInstance().transform, worldPositionStays: false);
            _instance = poolObject.AddComponent<PrefabPool>();

            return _instance;
        }

        /// <summary>
        /// Clears the reference as play starts, for when entering play mode does not reload the domain.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance() => _instance = null;

        /// <summary>
        /// The parked instances of one prefab, newest last, with the time each was parked.
        /// </summary>
        private sealed class ParkedInstances
        {
            /// <summary>
            /// The prefab these are instances of.
            /// </summary>
            public readonly GameObject Prefab;
            /// <summary>
            /// The last time an instance was parked or taken.
            /// </summary>
            public float LastUsedTime { get; private set; }
            /// <summary>
            /// The transform the instances sit under, named after the prefab.
            /// </summary>
            private readonly Transform _parent;
            /// <summary>
            /// Parked instances in the order they were parked, so the oldest lead and the newest is taken first.
            /// </summary>
            private readonly List<GameObject> _instances = new();
            /// <summary>
            /// The time each entry of <see cref="_instances"/> was parked, index for index.
            /// </summary>
            private readonly List<float> _parkedTimes = new();

            /// <summary>
            /// Creates the parked instances of a prefab, under a new child of the pool.
            /// </summary>
            /// <param name="prefab">The prefab these are instances of.</param>
            /// <param name="parkingRoot">The transform the prefab's own parent is created under.</param>
            public ParkedInstances(GameObject prefab, Transform parkingRoot)
            {
                Prefab = prefab;
                _parent = new GameObject(prefab.name).transform;
                _parent.SetParent(parkingRoot, worldPositionStays: false);
                LastUsedTime = Time.time;
            }

            /// <summary>
            /// Parks an instance, deactivated, under this prefab's parent.
            /// </summary>
            /// <param name="instance">The instance to park.</param>
            public void Park(GameObject instance)
            {
                LastUsedTime = Time.time;
                instance.SetActive(false);
                instance.transform.SetParent(_parent, worldPositionStays: true);
                _instances.Add(instance);
                _parkedTimes.Add(LastUsedTime);
            }

            /// <summary>
            /// Takes the newest parked instance, passing over any destroyed while parked.
            /// </summary>
            /// <param name="instance">The instance taken when true is returned.</param>
            /// <returns>True when a parked instance was available.</returns>
            public bool TryTake(out GameObject instance)
            {
                LastUsedTime = Time.time;

                for (int index = _instances.Count - 1; index >= 0; index--)
                {
                    instance = _instances[index];
                    _instances.RemoveAt(index);
                    _parkedTimes.RemoveAt(index);

                    if (instance != null)
                        return true;
                }

                instance = null;

                return false;
            }

            /// <summary>
            /// Destroys the instances parked longer than a durationSeconds.
            /// </summary>
            /// <param name="durationSeconds">How long, in seconds, an instance may stay parked.</param>
            public void DestroyParkedLongerThan(float durationSeconds)
            {
                float oldestKeptTime = Time.time - durationSeconds;
                int expiredCount = 0;

                // Parked in time order, so the expired ones lead the list.
                while (expiredCount < _parkedTimes.Count && _parkedTimes[expiredCount] < oldestKeptTime)
                {
                    if (_instances[expiredCount] != null)
                        Object.Destroy(_instances[expiredCount]);

                    expiredCount++;
                }

                if (expiredCount == 0)
                    return;

                _instances.RemoveRange(0, expiredCount);
                _parkedTimes.RemoveRange(0, expiredCount);
            }

            /// <summary>
            /// Destroys every parked instance with this prefab's parent.
            /// </summary>
            public void Destroy()
            {
                _instances.Clear();
                _parkedTimes.Clear();

                // The parked instances are its children, so they go with it.
                if (_parent != null)
                    Object.Destroy(_parent.gameObject);
            }
        }
    }
}
#endif
