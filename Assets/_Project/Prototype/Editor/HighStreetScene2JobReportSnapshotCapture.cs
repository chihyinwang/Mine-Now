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
            new(-5f, 2.2f, -10f),
            new(-0.25f, 1.1f, -10f),
            new(3.9f, 1.05f, -10f)
        };

        private static readonly float[] CameraSizes = { 1.95f, 1.8f, 1.9f };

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
            var ambientCafeTable = GameObject.Find("Empty Outdoor Cafe Table");
            var ambientCafeTableWasActive =
                ambientCafeTable != null && ambientCafeTable.activeSelf;
            var targetCafeTable =
                GameObject.Find("Target 3 Outdoor Cafe Table");
            var targetCafeTableWasActive =
                targetCafeTable != null && targetCafeTable.activeSelf;

            try
            {
                ambientCafeTable?.SetActive(false);
                for (var index = 0; index < FileNames.Length; index++)
                {
                    if (targetCafeTable != null)
                    {
                        targetCafeTable.SetActive(
                            targetCafeTableWasActive && index == 2);
                    }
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
                if (ambientCafeTable != null)
                {
                    ambientCafeTable.SetActive(ambientCafeTableWasActive);
                }
                if (targetCafeTable != null)
                {
                    targetCafeTable.SetActive(targetCafeTableWasActive);
                }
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
