using System.IO;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class PhoneSnatchScene4JobReportSnapshotCapture
    {
        private const string OutputDirectory =
            "Assets/_Project/Prototype/Resources/Prototype/UI/JobReport/Scene4";

        private static readonly string[] FileNames =
        {
            "stationary-kerbside-annotated.png",
            "moving-kerbside-annotated.png",
            "stationary-inland-annotated.png"
        };

        private static readonly Vector3[] CameraPositions =
        {
            new(-4.35f, 1.62f, -10f),
            new(4.35f, -1.45f, -10f),
            new(1.65f, 1.42f, -10f)
        };

        private static readonly float[] CameraSizes = { 2.4f, 2.4f, 2.85f };

        [MenuItem(
            "Tools/Mine Now/Capture Scene 4 Job Report Snapshots %#k")]
        public static void Capture()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene4PhoneSnatch before capturing snapshots.");
            }

            var controller = Object.FindFirstObjectByType<
                PhoneSnatchScene4Controller>();
            var camera = Camera.main;
            if (controller == null || camera == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 4 controller and Main Camera must exist before capture.");
            }

            Directory.CreateDirectory(OutputDirectory);
            var originalPosition = camera.transform.position;
            var originalSize = camera.orthographicSize;
            var originalTarget = camera.targetTexture;

            try
            {
                for (var index = 0; index < FileNames.Length; index++)
                {
                    var annotations =
                        controller.PrepareJobReportSnapshot(index);
                    camera.transform.position = CameraPositions[index];
                    camera.orthographicSize = CameraSizes[index];
                    CaptureCamera(
                        camera,
                        Path.Combine(OutputDirectory, FileNames[index]));
                    Object.DestroyImmediate(annotations);
                }
            }
            finally
            {
                camera.targetTexture = originalTarget;
                camera.transform.position = originalPosition;
                camera.orthographicSize = originalSize;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            PrototypePixelArtImportSettings.ApplyJobReportSnapshotSettings();
            Debug.Log(
                "[PhoneSnatchScene4] Captured three authored 1920x1080 Job " +
                "Report snapshots with phone and attention annotations.");
        }

        [MenuItem("Tools/Mine Now/Preview Scene 4 Job Report")]
        public static void PreviewReport()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene4PhoneSnatch before previewing the report.");
            }

            var controller = Object.FindFirstObjectByType<
                PhoneSnatchScene4Controller>();
            if (controller == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 4 controller must exist before previewing the report.");
            }
            controller.PreviewJobReport();
        }

        [MenuItem("Tools/Mine Now/Preview Scene 4 Target 3 Missed Departure")]
        public static void PreviewTarget3MissedDeparture()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene4PhoneSnatch before previewing Target 3's departure.");
            }

            var controller = Object.FindFirstObjectByType<
                PhoneSnatchScene4Controller>();
            if (controller == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 4 controller must exist before previewing Target 3's departure.");
            }
            controller.PreviewTarget3MissedDeparture();
        }

        private static void CaptureCamera(Camera camera, string assetPath)
        {
            var target = new RenderTexture(
                1920,
                1080,
                24,
                RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Point
            };
            var texture = new Texture2D(
                1920,
                1080,
                TextureFormat.RGBA32,
                false);
            var previousActive = RenderTexture.active;
            try
            {
                camera.targetTexture = target;
                RenderTexture.active = target;
                camera.Render();
                texture.ReadPixels(new Rect(0f, 0f, 1920f, 1080f), 0, 0);
                texture.Apply(false, false);
                File.WriteAllBytes(assetPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = null;
                RenderTexture.active = previousActive;
                Object.DestroyImmediate(texture);
                Object.DestroyImmediate(target);
            }
        }
    }
}
