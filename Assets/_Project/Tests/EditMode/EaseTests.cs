using System;
using NUnit.Framework;

namespace Unity2DTemplate.Tests.EditMode
{
    /// <summary>動きの緩急が、0 で始まり 1 で終わることを確かめる。</summary>
    public sealed class EaseTests
    {
        private static readonly Func<float, float>[] All =
        {
            Ease.OutCubic, Ease.InCubic, Ease.InOutCubic, Ease.OutBack
        };

        [Test]
        public void StartsAtZeroAndEndsAtOne()
        {
            foreach (Func<float, float> ease in All)
            {
                string name = ease.Method.Name;
                Assert.That(ease(0f), Is.EqualTo(0f).Within(0.0001f), name);
                Assert.That(ease(1f), Is.EqualTo(1f).Within(0.0001f), name);
                Assert.That(ease(-1f), Is.EqualTo(0f).Within(0.0001f), name);
                Assert.That(ease(2f), Is.EqualTo(1f).Within(0.0001f), name);
            }
        }

        [Test]
        public void ShapesDiffer()
        {
            Assert.That(Ease.OutCubic(0.5f), Is.GreaterThan(0.8f), "先に速く動く");
            Assert.That(Ease.InCubic(0.5f), Is.LessThan(0.2f), "後から速く動く");
            Assert.That(Ease.InOutCubic(0.5f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(Ease.OutBack(0.7f), Is.GreaterThan(1f), "行きすぎてから戻る");
        }
    }
}
