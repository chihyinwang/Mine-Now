using System.IO;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class HighStreetScene2JobReportSnapshotCapture
    {
        private const string OutputDirectory =
            "Assets/_Project/Prototype/Resources/Prototype/UI/JobReport/Scene2";

        private static readonly string[] FileNames =
        {
            "shop-window-annotated.png",
            "street-performer-annotated.png",
            "cafe-table-annotated.png"
        };

        private static readonly Vector3[] CameraPositions =
        {
            new(-6.4f, 1.65f, -10f),
            new(0.4f, 0.45f, -10f),
            new(3.2f, 0.65f, -10f)
        };

        private static readonly float[] CameraSizes = { 2.55f, 2.5f, 2.45f };

        [MenuItem(
            "Tools/Mine Now/Capture Scene 2 Job Report Snapshots")]
        public static void Capture()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene2HighStreet before capturing snapshots.");
            }

            var controller = Object.FindFirstObjectByType<
                HighStreetScene2Controller>();
            var camera = Camera.main;
            if (controller == null || camera == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 2 controller and Main Camera must exist before capture.");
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
                "[HighStreetScene2] Captured three authored 1920x1080 Job " +
                "Report snapshots with phone and attention annotations.");
        }

        [MenuItem("Tools/Mine Now/Preview Scene 2 Job Report")]
        public static void PreviewReport()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene2HighStreet before previewing the report.");
            }

            var controller = Object.FindFirstObjectByType<
                HighStreetScene2Controller>();
            if (controller == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 2 controller must exist before previewing the report.");
            }
            controller.PreviewJobReport();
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
