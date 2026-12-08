using System;
using System.Collections.Generic;
using System.IO;
using PeterHan.PLib.Options;
using UnityEngine;

using SysDateTime = System.DateTime;   // ONI tem DateTime : KScreen no namespace global

namespace StarMapExpanded
{
    /// <summary>
    /// Cache do config com releitura automatica.
    ///
    /// O CAMINHO VEM DO PLIB, nao de Assembly.Location. O atributo
    /// [ConfigFile(..., true)] liga UseSharedConfigLocation, e o PLib passa a usar
    /// <mods>/config/<AssemblyName>/config.json em vez da pasta do mod. Apontar para
    /// a pasta do mod lia um arquivo que o PLib nao usa: as edicoes manuais eram
    /// ignoradas e o watcher de timestamp nunca disparava.
    /// </summary>
    internal static class ModSettings
    {
        private static string configPath;
        private static SysDateTime lastStamp = SysDateTime.MinValue;
        private static float lastCheck = -9999f;
        private static ModOptions current = new ModOptions();
        private static bool pathLogged;

        public static ModOptions Current { get { return current; } }

        public static int Version { get; private set; }

        public static string ConfigPath { get { return configPath; } }

        public static void Init()
        {
            // Fonte da verdade do caminho: o proprio PLib. Deriva do ConfigFileAttribute.
            try
            {
                configPath = POptions.GetConfigFilePath(typeof(ModOptions));
            }
            catch (Exception e)
            {
                configPath = null;
                Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "nao consegui resolver o caminho do config: " + e.Message);
            }

            if (!pathLogged)
            {
                pathLogged = true;
                bool exists = configPath != null && File.Exists(configPath);
                Debug.Log(StarMapExpandedMod.LOG_PREFIX + "[CFG] arquivo="
                    + (configPath ?? "?") + " existe=" + exists);
            }

            Reload(true);
        }

        public static void MaybeReload()
        {
            if (Time.unscaledTime - lastCheck < 2f) return;
            lastCheck = Time.unscaledTime;
            Reload(false);
        }

        private static void Reload(bool force)
        {
            try
            {
                if (configPath == null) return;

                if (!File.Exists(configPath))
                {
                    if (force)
                    {
                        current = new ModOptions();
                        Debug.Log(StarMapExpandedMod.LOG_PREFIX
                            + "[CFG] arquivo ausente, usando padroes.");
                    }
                    return;
                }

                SysDateTime stamp = File.GetLastWriteTimeUtc(configPath);
                if (!force && stamp == lastStamp) return;

                ModOptions loaded = POptions.ReadSettings<ModOptions>();

                if (loaded == null)
                {
                    // ReadSettings engole JsonException e devolve null: JSON invalido
                    // chega aqui sem nenhum erro visivel. Logar e essencial.
                    Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                        + "[CFG] leitura devolveu null (JSON invalido?). Usando padroes.");
                    loaded = new ModOptions();
                }

                if (loaded.PlanetOverrides == null)
                    loaded.PlanetOverrides = new Dictionary<string, PlanetOrbitOverride>();
                if (loaded.PlanetMotions == null)
                    loaded.PlanetMotions = new Dictionary<string, PlanetMotionOverride>();

                current = loaded;
                lastStamp = stamp;
                Version++;
            }
            catch (Exception e)
            {
                Debug.LogWarning(StarMapExpandedMod.LOG_PREFIX
                    + "falha ao reler config: " + e.Message);
            }
        }
    }
}