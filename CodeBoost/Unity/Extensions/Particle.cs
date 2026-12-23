#if UNITY_EDITOR || UNITY_2021_3_OR_NEWER
#define UNITY_ENGINE
#endif
#if UNITY_ENGINE
using System;
using UnityEngine;

namespace CodeBoost.Unity.Extensions
{
    /// <summary>
    /// Stops particle systems and estimates how long their remaining particles will play.
    /// </summary>
    public static class ParticleExtensions
    {
        /// <summary>
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="systems">The particle systems to inspect.</param>
        /// <param name="isLoopingOnly">True to stop only looping systems.</param>
        /// <returns>The longest remaining cycle time in seconds, or zero for a null or empty array.</returns>
        public static float StopParticleSystem(ParticleSystem[] systems, bool isLoopingOnly)
        {
            return StopParticleSystem(systems, isLoopingOnly, ParticleSystemStopBehavior.StopEmitting);
        }

        /// <summary>
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="systems">The particle systems to inspect.</param>
        /// <param name="stopBehavior">Controls whether stopping also clears existing particles.</param>
        /// <returns>The longest remaining cycle time in seconds, or zero for a null or empty array.</returns>
        public static float StopParticleSystem(ParticleSystem[] systems, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting)
        {
            return StopParticleSystem(systems, false, stopBehavior);
        }

        /// <summary>
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="systems">The particle systems to inspect.</param>
        /// <param name="isLoopingOnly">True to stop only looping systems.</param>
        /// <param name="stopBehavior">Controls whether stopping also clears existing particles.</param>
        /// <returns>The longest remaining cycle time in seconds, or zero for a null or empty array.</returns>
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
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="system">The particle system to inspect.</param>
        /// <param name="isLoopingOnly">True to stop only looping systems.</param>
        /// <param name="isCascadedToChildren">True to apply the same stop settings to child systems.</param>
        /// <returns>The remaining cycle time of the supplied system in seconds, or zero for a null system.</returns>
        public static float StopParticleSystem(ParticleSystem system, bool isLoopingOnly, bool isCascadedToChildren = false)
        {
            return StopParticleSystem(system, isLoopingOnly, ParticleSystemStopBehavior.StopEmitting, isCascadedToChildren);
        }

        /// <summary>
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="system">The particle system to inspect.</param>
        /// <param name="stopBehavior">Controls whether stopping also clears existing particles.</param>
        /// <param name="isCascadedToChildren">True to apply the same stop settings to child systems.</param>
        /// <returns>The remaining cycle time of the supplied system in seconds, or zero for a null system.</returns>
        public static float StopParticleSystem(ParticleSystem system, ParticleSystemStopBehavior stopBehavior = ParticleSystemStopBehavior.StopEmitting, bool isCascadedToChildren = false)
        {
            return StopParticleSystem(system, false, stopBehavior, isCascadedToChildren);
        }

        /// <summary>
        /// Stops particle emission and estimates the time left in the current cycle.
        /// </summary>
        /// <param name="system">The particle system to inspect.</param>
        /// <param name="isLoopingOnly">True to stop only looping systems.</param>
        /// <param name="stopBehavior">Controls whether stopping also clears existing particles.</param>
        /// <param name="isCascadedToChildren">True to apply the same stop settings to child systems.</param>
        /// <returns>The remaining cycle time of the supplied system in seconds, or zero for a null system.</returns>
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