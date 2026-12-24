using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Unity2DTemplate.Tests.PlayMode
{
    /// <summary>画面の縦横の比が違っても、左右が切れないことを確かめる。</summary>
    public sealed class CameraFitterTests : ScreenTestBase
    {
        private const float DesignAspect = 16f / 9f;

        private Camera camera;

        private float VisibleWidth => camera.orthographicSize * camera.aspect;

        [SetUp]
        public void CreateCamera()
        {
            camera = new GameObject("Camera").AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
        }

        [TearDown]
        public void DestroyCamera()
        {
            Object.Destroy(camera.gameObject);
        }

        [UnityTest]
        public IEnumerator TallScreensShowTheSameWidth()
        {
            camera.aspect = 16f / 10f;
            var fitter = camera.gameObject.AddComponent<CameraFitter>();
            Assert.That(VisibleWidth, Is.EqualTo(5f * DesignAspect).Within(0.001f));

            fitter.Size = 3f;
            Assert.That(VisibleWidth, Is.EqualTo(3f * DesignAspect).Within(0.001f), "寄っても左右が切れない");
            yield return null;
            Assert.That(VisibleWidth, Is.EqualTo(3f * DesignAspect).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator WideScreensShowTheSameHeight()
        {
            camera.aspect = 4f / 3f;
            camera.gameObject.AddComponent<CameraFitter>();
            camera.aspect = 21f / 9f;
            yield return null;
            Assert.That(camera.orthographicSize, Is.EqualTo(5f).Within(0.001f));
        }
    }
}
