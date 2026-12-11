using System;
using System.Collections;
using System.Threading.Tasks;
using CustomPillows.Helpers;
using SiraUtil.Logging;
using UnityEngine;

namespace CustomPillows.Loaders
{
    internal class PillowPrefabLoader
    {
        private static readonly string _bundlePath = $"Resources.pillows";
        private static readonly string _blahajPath = $"Resources.blahaj";
        private static readonly string _shaderBundlePath = $"Resources.pillowshaders";

        private readonly SiraLog _logger;

        public GameObject PillowPrefab { get; private set; }
        public GameObject BlahajPrefab { get; private set; }
        public Shader PillowShader { get; private set; }

        public bool IsLoaded { get; private set; }

        private PillowPrefabLoader(SiraLog logger)
        {
            _logger = logger;
        }

        public async Task LoadAsync()
        {
            if (IsLoaded) return;

            if (PillowShader == null)
            {
                var shaderResult = await new EmbeddedAssetBundleLoader<Shader>(_shaderBundlePath, "PillowLit").LoadAsync();
                PillowShader = shaderResult.Asset;
                if (PillowShader == null) _logger.Error("Failed to load pillow shader, pillows will be invisible");
            }

            PillowPrefab ??= await LoadAsyncAtPath(_bundlePath, "_Pillow");
            BlahajPrefab ??= await LoadAsyncAtPath(_blahajPath, "_Pillow");

            IsLoaded = PillowPrefab != null && BlahajPrefab != null;
        }

        /// <summary>
        /// The prefab bundles were built for Unity 2019 with the old "BeatSaber/Uber" shader, which no longer
        /// renders in the current game. Swap it for our own shader; material properties carry over by name.
        /// </summary>
        private void ReplaceShaders(GameObject prefab)
        {
            if (PillowShader == null) return;

            foreach (var renderer in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                foreach (var material in renderer.sharedMaterials)
                {
                    if (material != null) material.shader = PillowShader;
                }
            }
        }

        public async Task<GameObject> LoadAsyncAtPath(string resourcePath, string assetName)
        {
            var loader = new EmbeddedAssetBundleLoader<GameObject>(resourcePath, assetName);
            var loadResult = await loader.LoadAsync();
            if (!loadResult.Success || loadResult.Asset == null)
            {
                _logger.Error($"Failed to load '{assetName}' from '{resourcePath}'");
                return null;
            }

            ReplaceShaders(loadResult.Asset);
            return loadResult.Asset;
        }
    }
}