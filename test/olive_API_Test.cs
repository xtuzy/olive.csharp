using SkiaSharp;
using StbImageWriteSharp;
using System.Runtime.InteropServices;
using static olive.olive;

namespace test
{
    /// <summary>
    /// 测试Api的绘制结果是否正确，和SkiaSharp的结果进行对比
    /// </summary>
    [TestClass]
    public sealed unsafe class olive_API_Test
    {
        public static bool CompareCanvases(Olivec_Canvas oc, SKBitmap skBitmap)
        {
            var span = new Span<uint>(oc.pixels, (int)(oc.width * oc.height));
            var byteSpan = MemoryMarshal.Cast<uint, byte>(span);
            void* ptr = skBitmap.GetPixels().ToPointer();
            int length = skBitmap.ByteCount;
            Span<byte> skSpan = new Span<byte>(ptr, length);
            for (int i = 0; i < byteSpan.Length; i++)
            {
                if (byteSpan[i] != skSpan[i])
                {
                    return false;
                }
            }
            return true;
        }

        [TestMethod]
        public void olivec_Color_Test()
        {
            byte r = 255;
            byte g = 0;
            byte b = 0;
            byte a = 255;

            var olivec_Color = OLIVEC_RGBA(r, g, b, a);

            Assert.AreEqual(r, OLIVEC_RED(olivec_Color));
            Assert.AreEqual(g, OLIVEC_GREEN(olivec_Color));
            Assert.AreEqual(b, OLIVEC_BLUE(olivec_Color));
            Assert.AreEqual(a, OLIVEC_ALPHA(olivec_Color));

            var skColor = new SKColor(r, g, b, a);
            Assert.AreEqual(r, skColor.Red);
            Assert.AreEqual(g, skColor.Green);
            Assert.AreEqual(b, skColor.Blue);
            Assert.AreEqual(a, skColor.Alpha);
        }

        [TestMethod]
        public void olivec_fill_Test()
        {
            uint w = 64, h = 64;

            uint[] pixels = new uint[w * h];

            fixed (uint* pixelsPtr = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(pixelsPtr, w, h, w);
                // Olivec 绘制
                olivec_fill(oc, 0xFFFFFFFF);

                // SkiaSharp 绘制
                var skBitmap = new SKBitmap((int)w, (int)h, SKColorType.Rgba8888, SKAlphaType.Opaque);
                using var canvas = new SKCanvas(skBitmap);
                canvas.Clear(new SKColor(0xFFFFFFFF));

                // 对比
                Assert.IsTrue(CompareCanvases(oc, skBitmap));
            }
        }

        [TestMethod]
        public void olivec_rect_Test()
        {
            uint w = 64, h = 64;

            uint[] pixels = new uint[w * h];

            byte r = 255;
            byte g = 0;
            byte b = 0;
            byte a = 255;
            fixed (uint* pixelsPtr = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(pixelsPtr, w, h, w);
                // Olivec 绘制
                olivec_fill(oc, 0xFFFFFFFF);
                olivec_rect(oc, 10, 10, 20, 20, OLIVEC_RGBA(r, g, b, a));

                // SkiaSharp 绘制
                var skBitmap = new SKBitmap((int)w, (int)h, SKColorType.Rgba8888, SKAlphaType.Opaque);
                using var canvas = new SKCanvas(skBitmap);
                canvas.Clear(new SKColor(0xFFFFFFFF));
                using var paint = new SKPaint { Color = new SKColor(r, g, b, a) };
                canvas.DrawRect(SKRect.Create(10, 10, 20, 20), paint);

                // 对比
                Assert.IsTrue(CompareCanvases(oc, skBitmap));
            }
        }
    }
}