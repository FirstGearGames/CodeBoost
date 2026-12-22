#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;
using UnityEngine;

namespace CodeBoost.Unity.Extensions
{
    public static class ParticleExtensions
    {
        /// <summary>
        /// Calls stop on the specified particle systems.
        /// </summary>
        /// <param name = "systems"> </param>
        /// <returns>Returns the time required for the particle systems to play out.</returns>
        public static float StopParticleSystem(ParticleSystem[] systems, bool isLoopingOnly)
        {
            return StopParticleSystem(systems, isLoopingOnly, ParticleSystemStopBehavior.StopEmitting);
        }

        /// <summary>
        /// Calls stop on the specified particle systems while returning the time required to play out.
        /// </summary>
        /// <param name = "systems"> </param>
        /// <returns>Returns the time required for the particle systems to play out.</returns>
        public static float StopParticleSystem(ParticleSystem[] systems, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting)
        {
            return StopParticleSystem(systems, false, stopBehavior);
        }

        /// <summary>
        /// Calls stop on the specified particle systems while returning the time required to play out.
        /// </summary>
        /// <param name = "systems"> </param>
        /// <returns>Returns the time required for the particle systems to play out.</returns>
        public static float StopParticleSystem(ParticleSystem[] systems, bool isLoopingOnly, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting)
        {
            if (systems is null)
                return 0f;

            float playOutSeconds = 0f;
            for (int i = 0; i < systems.Length; i++)
                playOutSeconds = Mathf.Max(playOutSeconds, StopParticleSystem(systems[i], isLoopingOnly, stopBehavior));

            return playOutSeconds;
        }

        /// <summary>
        /// Calls stop on the specified particle system.
        /// </summary>
        /// <param name = "systems"> </param>
        /// <returns>Returns the time required for the particle system to play out.</returns>
        public static float StopParticleSystem(ParticleSystem system, bool isLoopingOnly, bool isCascadedToChildren = false)
        {
            return StopParticleSystem(system, isLoopingOnly, ParticleSystemStopBehavior.StopEmitting, isCascadedToChildren);
        }

        /// <summary>
        /// Calls stop on the specified particle system while returning the time required to play out.
        /// </summary>
        /// <param name = "systems"> </param>
        /// <returns>Returns the time required for the particle system to play out.</returns>
        public static float StopParticleSystem(ParticleSystem system, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting, bool isCascadedToChildren = false)
        {
            return StopParticleSystem(system, false, stopBehavior, isCascadedToChildren);
        }

        /// <summary>
        /// Calls stop on the specified particle system while returning the time required to play out.
        /// </summary>
        public static float StopParticleSystem(ParticleSystem system, bool isLoopingOnly, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting, bool isCascadedToChildren = false)
        {
            if (system is null)
                return 0f;
            if (isCascadedToChildren)
            {
                ParticleSystem[] all = system.GetComponentsInChildren<ParticleSystem>();
                StopParticleSystem(all, isLoopingOnly, stopBehavior);
            }

            float playOutSeconds = 0f;
            float timeLeft = system.main.duration - system.time;
            playOutSeconds = Mathf.Max(playOutSeconds, timeLeft);

            if (isLoopingOnly)
            {
                if (system.main.loop)
                    system.Stop(false, stopBehavior);
            }
            else
            {
                system.Stop(false, stopBehavior);
            }

            return playOutSeconds;
        }

        /// <summary>
        /// Returns the longest time, in seconds, any of the systems needs to play out its current cycle.
        /// </summary>
        /// <param name = "systems"> The systems to check. </param>
        /// <returns>The longest remaining play-out time in seconds.</returns>
        public static float GetLongestPlayOutSeconds(ParticleSystem[] systems)
        {
            float longestPlayOutSeconds = 0f;
            for (int i = 0; i < systems.Length; i++)
            {
                float timeLeft = systems[i].main.duration - systems[i].time;
                longestPlayOutSeconds = Mathf.Max(longestPlayOutSeconds, timeLeft);
            }

            return longestPlayOutSeconds;
        }

        /// <summary>
        /// The former name of <see cref="GetLongestPlayOutSeconds"/>.
        /// </summary>
        /// <param name = "systems"> The systems to check. </param>
        /// <returns>The longest remaining play-out time in seconds.</returns>
        [Obsolete("ReturnLongestCycle was renamed to GetLongestPlayOutSeconds; use GetLongestPlayOutSeconds instead.")]
        public static float ReturnLongestCycle(ParticleSystem[] systems) => GetLongestPlayOutSeconds(systems);
    }
}

#endif