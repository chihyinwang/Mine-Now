using System.IO;
using UnityEditor;
using UnityEngine;

namespace MineNow.Prototype.Editor
{
    public static class BusStopScene3JobReportSnapshotCapture
    {
        private const string OutputDirectory =
            "Assets/_Project/Prototype/Resources/Prototype/UI/JobReport/Scene3";

        private static readonly string[] FileNames =
        {
            "directions-annotated.png",
            "street-distraction-annotated.png",
            "boarding-annotated.png"
        };

        private static readonly Vector3[] CameraPositions =
        {
            new(2.8f, -0.2f, -10f),
            new(4.85f, 0.65f, -10f),
            new(-4.2f, -0.35f, -10f)
        };

        private static readonly float[] CameraSizes = { 2.6f, 2.35f, 2.4f };

        [MenuItem(
            "Tools/Mine Now/Capture Scene 3 Job Report Snapshots %#j")]
        public static void Capture()
        {
            CaptureSnapshots(new[] { 0, 1, 2 });
        }

        [MenuItem(
            "Tools/Mine Now/Capture Scene 3 Target 2 Job Report Snapshot")]
        public static void CaptureTarget2()
        {
            CaptureSnapshots(new[] { 1 });
        }

        private static void CaptureSnapshots(int[] opportunityIndexes)
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene3BusStop before capturing snapshots.");
            }

            var controller = Object.FindFirstObjectByType<
                BusStopScene3Controller>();
            var camera = Camera.main;
            if (controller == null || camera == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 3 controller and Main Camera must exist before capture.");
            }

            Directory.CreateDirectory(OutputDirectory);
            var originalPosition = camera.transform.position;
            var originalSize = camera.orthographicSize;
            var originalTarget = camera.targetTexture;

            try
            {
                foreach (var index in opportunityIndexes)
                {
                    var annotations =
                        controller.PrepareJobReportSnapshot(index);
                    camera.transform.position = CameraPositions[index];
                    camera.orthographicSize = CameraSizes[index];
                    FitSnapshotAnnotationVerticalBounds(camera, annotations);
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
                opportunityIndexes.Length == 1
                    ? "[BusStopScene3] Captured the authored Target 2 " +
                      "1920x1080 Job Report snapshot with phone and " +
                      "attention annotations."
                    : "[BusStopScene3] Captured three authored 1920x1080 " +
                      "Job Report snapshots with phone and attention " +
                      "annotations.");
        }

        [MenuItem("Tools/Mine Now/Preview Scene 3 Job Report")]
        public static void PreviewReport()
        {
            if (!Application.isPlaying)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Enter Play Mode in Scene3BusStop before previewing the report.");
            }

            var controller = Object.FindFirstObjectByType<
                BusStopScene3Controller>();
            if (controller == null)
            {
                throw new UnityEditor.Build.BuildFailedException(
                    "Scene 3 controller must exist before previewing the report.");
            }
            controller.PreviewJobReport();
        }

        private static void FitSnapshotAnnotationVerticalBounds(
            Camera camera, GameObject annotations)
        {
            if (annotations == null || !camera.orthographic)
            {
                return;
            }

            // Report evidence must include its authored rings and labels.
            // Expand the snapshot view only when those UI bounds exceed the
            // original framing; keep X, world poses and annotation anchors.
            const float annotationMargin = 0.12f;
            var position = camera.transform.position;
            var bottom = position.y - camera.orthographicSize;
            var top = position.y + camera.orthographicSize;
            foreach (var renderer in annotations.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled)
                {
                    continue;
                }
                var bounds = renderer.bounds;
                bottom = Mathf.Min(bottom, bounds.min.y - annotationMargin);
                top = Mathf.Max(top, bounds.max.y + annotationMargin);
            }

            position.y = (bottom + top) * 0.5f;
            camera.transform.position = position;
            camera.orthographicSize = (top - bottom) * 0.5f;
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
