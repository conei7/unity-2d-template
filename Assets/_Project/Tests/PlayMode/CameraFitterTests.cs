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
        public IEnumerator BoardFitsInThePartOfTheScreenWeChoose()
        {
            var rig = new GameObject("Rig").transform;
            camera.transform.SetParent(rig);
            var fitter = camera.gameObject.AddComponent<CameraFitter>();
            var part = new Rect(0.2f, 0.1f, 0.6f, 0.7f);
            foreach (float aspect in new[] { DesignAspect, 4f / 3f, 21f / 9f })
            {
                camera.aspect = aspect;
                foreach (Vector2 size in new[] { new Vector2(20f, 4f), new Vector2(3f, 9f) })
                {
                    var board = new Bounds(new Vector3(5f, -2f), size);
                    fitter.FitTo(board, part);
                    yield return null;

                    // 画面の真ん中に 16:9 の枠を置いたときの、盤面の左下と右上。
                    float height = camera.orthographicSize * 2f * Mathf.Min(1f, aspect / DesignAspect);
                    var frame = new Vector2(height * DesignAspect, height);
                    Vector2 low = (Vector2)(board.min - camera.transform.position) / frame + new Vector2(0.5f, 0.5f);
                    Vector2 high = (Vector2)(board.max - camera.transform.position) / frame + new Vector2(0.5f, 0.5f);
                    Assert.That(low.x, Is.GreaterThanOrEqualTo(part.xMin - 0.001f));
                    Assert.That(low.y, Is.GreaterThanOrEqualTo(part.yMin - 0.001f));
                    Assert.That(high.x, Is.LessThanOrEqualTo(part.xMax + 0.001f));
                    Assert.That(high.y, Is.LessThanOrEqualTo(part.yMax + 0.001f));
                    Assert.That(((low + high) * 0.5f - part.center).magnitude, Is.LessThan(0.001f), "範囲の真ん中に置く");
                    Assert.That(Mathf.Max((high.x - low.x) / part.width, (high.y - low.y) / part.height),
                        Is.EqualTo(1f).Within(0.001f), "縦か横のどちらかは、いっぱいまで広げる");
                }
            }

            Assert.That(camera.transform.localPosition, Is.EqualTo(Vector3.zero), "ゆれの元の場所は変えない");
            camera.transform.SetParent(null);
            Object.Destroy(rig.gameObject);
        }

        [UnityTest]
        public IEnumerator BoardFittedDuringAShakeIsInPlaceAfterwards()
        {
            var rig = new GameObject("Rig").transform;
            camera.transform.SetParent(rig);
            var fitter = camera.gameObject.AddComponent<CameraFitter>();
            camera.gameObject.AddComponent<ScreenShake>().Shake();
            yield return WaitUntil(() => camera.transform.localPosition != Vector3.zero);
            var center = new Vector3(5f, -2f);
            fitter.FitTo(new Bounds(center, Vector3.one), new Rect(0f, 0f, 1f, 1f));
            yield return WaitUntil(() => camera.transform.localPosition == Vector3.zero);
            Assert.That((camera.transform.position - center).magnitude, Is.LessThan(0.001f));
            camera.transform.SetParent(null);
            Object.Destroy(rig.gameObject);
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
