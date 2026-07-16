using UnityEngine;
using UnityEngine.SceneManagement;

namespace MineNow.LowFiFlowPrototype
{
    internal static class LowFiFlowBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreatePrototypeController()
        {
            var sceneName = SceneManager.GetActiveScene().name;
            if (!sceneName.StartsWith("LowFiFlow_"))
            {
                return;
            }

            if (Object.FindFirstObjectByType<LowFiFlowController>() != null)
            {
                return;
            }

            var controller = new GameObject("LOW-FI FLOW PROTOTYPE — THROWAWAY");
            controller.AddComponent<LowFiFlowController>();
        }
    }
}
