using SkiaSharp;
using StbImageSharp;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static olive.olive;

namespace test
{
    /// <summary>
    /// Copy from olive.c/test.c
    /// </summary>
    [TestClass]
    public sealed unsafe class olive_Action_Test
    {
        private static void WritePng(Olivec_Canvas canvas, [CallerMemberName] string methodName = null)
        {
            if (!Directory.Exists("testResult"))
            {
                Directory.CreateDirectory("testResult");
            }

            uint* pixelsPtr = canvas.pixels;
            int w = (int)canvas.width;
            int h = (int)canvas.height;
            var imageWriter = new StbImageWriteSharp.ImageWriter();
            var file_path = Path.Combine("testResult", $"{methodName}.png");

            using var stream = File.OpenWrite(file_path);
            imageWriter.WritePng((void*)pixelsPtr, (int)w, (int)h, StbImageWriteSharp.ColorComponents.RedGreenBlueAlpha, stream);
        }

        private static void WritePng(SKBitmap skBitmap, [CallerMemberName] string methodName = null)
        {
            using (var image = SKImage.FromBitmap(skBitmap))
            using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var stream = File.OpenWrite(Path.Combine("testResult", $"{methodName}.skia.png")))
            {
                data.SaveTo(stream);
            }
        }

        [TestMethod]
        public void toPng_Test()
        {
            var WIDTH = 900u;
            var HEIGHT = 600u;

            uint[] pixels = new uint[WIDTH * HEIGHT];

            fixed (uint* pixelsPtr = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(pixelsPtr, WIDTH, HEIGHT, WIDTH);
                // Taken from https://upload.wikimedia.org/wikipedia/en/9/9e/Flag_of_Japan.svg
                olivec_fill(oc, 0xFFFFFFFF);
                olivec_circle(oc, (int)(WIDTH / 2), (int)(HEIGHT / 2), 180, OLIVEC_RGBA(0, 0, 255, 255));
                WritePng(oc);
            }
        }

        /// <summary>
        /// 在一块大canvas上绘制两块小canvas，分别位于左上角和右下角，最后输出为png图片。
        /// </summary>
        [TestMethod]
        public void drawImage_Test()
        {
            uint[] bigPngPixels = new uint[100 * 100];
            uint[] leftPngPixels = new uint[50 * 50];
            uint[] rightPngPixels = new uint[50 * 50];

            fixed (uint* bigPngPixelsPtr = bigPngPixels)
            {
                Olivec_Canvas bigPngCanvas = olivec_canvas(bigPngPixelsPtr, 100, 100, 100);
                olivec_fill(bigPngCanvas, 0xFFFFFFFF);

                fixed (uint* leftPngPixelsPtr = leftPngPixels)
                {
                    Olivec_Canvas leftPngCanvas = olivec_canvas(leftPngPixelsPtr, 50, 50, 50);
                    olivec_fill(leftPngCanvas, OLIVEC_RGBA(0, 0, 255, 255));

                    olivec_sprite_copy(bigPngCanvas, 0, 0, 50, 50, leftPngCanvas);
                }

                fixed (uint* rightPngPixelsPtr = rightPngPixels)
                {
                    Olivec_Canvas rightPngCanvas = olivec_canvas(rightPngPixelsPtr, 50, 50, 50);
                    olivec_fill(rightPngCanvas, OLIVEC_RGBA(255, 0, 0, 255));

                    olivec_sprite_copy(bigPngCanvas, 50, 50, 50, 50, rightPngCanvas);
                }

                WritePng(bigPngCanvas);

                void assert()
                {
                    // SkiaSharp 绘制
                    var bigPngSKBitmap = new SKBitmap(100, 100, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var bigPngSKCanvas = new SKCanvas(bigPngSKBitmap);
                    bigPngSKCanvas.Clear(new SKColor(0xFFFFFFFF));

                    var leftPngSKBitmap = new SKBitmap(50, 50, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var leftPngSKCanvas = new SKCanvas(leftPngSKBitmap);
                    leftPngSKCanvas.Clear(new SKColor(0, 0, 255, 255));
                    bigPngSKCanvas.DrawBitmap(leftPngSKBitmap, new SKRect(0, 0, 50, 50));

                    var rightPngSKBitmap = new SKBitmap(50, 50, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var rightPngSKCanvas = new SKCanvas(rightPngSKBitmap);
                    rightPngSKCanvas.Clear(new SKColor(255, 0, 0, 255));
                    bigPngSKCanvas.DrawBitmap(rightPngSKBitmap, new SKRect(50, 50, 50 + 50, 50 + 50));

                    WritePng(bigPngSKBitmap);

                    Assert.IsTrue(olive_API_Test.CompareCanvases(bigPngCanvas, bigPngSKBitmap));
                }
                assert();
            }
        }

        /// <summary>
        /// 缩放图像，即将大canvas绘制在小canvas上，最后输出为png图片。
        /// </summary>
        [TestMethod]
        public void scaleImage_Test()
        {
            uint[] bigPngPixels = new uint[100 * 100];
            uint[] leftPngPixels = new uint[500 * 500];
            uint[] rightPngPixels = new uint[500 * 500];

            fixed (uint* bigPngPixelsPtr = bigPngPixels)
            {
                Olivec_Canvas bigPngCanvas = olivec_canvas(bigPngPixelsPtr, 100, 100, 100);
                olivec_fill(bigPngCanvas, 0xFFFFFFFF);

                fixed (uint* leftPngPixelsPtr = leftPngPixels)
                {
                    Olivec_Canvas leftPngCanvas = olivec_canvas(leftPngPixelsPtr, 500, 500, 500);
                    olivec_fill(leftPngCanvas, OLIVEC_RGBA(0, 0, 255, 255));
                    olivec_circle(leftPngCanvas, (int)(500 / 2), (int)(500 / 2), 180, OLIVEC_RGBA(0, 255, 0, 255));

                    olivec_sprite_copy(bigPngCanvas, 0, 0, 50, 50, leftPngCanvas);
                }

                fixed (uint* rightPngPixelsPtr = rightPngPixels)
                {
                    Olivec_Canvas rightPngCanvas = olivec_canvas(rightPngPixelsPtr, 500, 500, 500);
                    olivec_fill(rightPngCanvas, OLIVEC_RGBA(255, 0, 0, 255));
                    olivec_circle(rightPngCanvas, (int)(500 / 2), (int)(500 / 2), 180, OLIVEC_RGBA(0, 255, 0, 255));

                    olivec_sprite_copy(bigPngCanvas, 50, 50, 50, 50, rightPngCanvas);
                }

                WritePng(bigPngCanvas);

                void assert()
                {
                    // SkiaSharp 绘制
                    var bigPngSKBitmap = new SKBitmap(100, 100, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var bigPngSKCanvas = new SKCanvas(bigPngSKBitmap);
                    bigPngSKCanvas.Clear(new SKColor(0xFFFFFFFF));

                    var leftPngSKBitmap = new SKBitmap(500, 500, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var leftPngSKCanvas = new SKCanvas(leftPngSKBitmap);
                    leftPngSKCanvas.Clear(new SKColor(0, 0, 255, 255));
                    leftPngSKCanvas.DrawCircle((int)(500 / 2), (int)(500 / 2), 180, new SKPaint() { Color = new SKColor(0, 255, 0, 255) });

                    bigPngSKCanvas.DrawBitmap(leftPngSKBitmap, new SKRect(0, 0, 50, 50));

                    var rightPngSKBitmap = new SKBitmap(500, 500, SKColorType.Rgba8888, SKAlphaType.Opaque);
                    using var rightPngSKCanvas = new SKCanvas(rightPngSKBitmap);
                    rightPngSKCanvas.Clear(new SKColor(255, 0, 0, 255));
                    rightPngSKCanvas.DrawCircle((int)(500 / 2), (int)(500 / 2), 180, new SKPaint() { Color = new SKColor(0, 255, 0, 255) });

                    bigPngSKCanvas.DrawBitmap(rightPngSKBitmap, new SKRect(50, 50, 50 + 50, 50 + 50));

                    WritePng(bigPngSKBitmap);

                    Assert.IsTrue(olive_API_Test.CompareCanvases(bigPngCanvas, bigPngSKBitmap));
                }
                assert();
            }
        }

        private uint BACKGROUND_COLOR = 0xFF202020;
        private uint FOREGROUND_COLOR = 0xFF2020FF;
        private uint WHITE_COLOR = 0xFFAAAAAA;
        private uint RED_COLOR = 0xFF2020AA;
        private uint GREEN_COLOR = 0xFF20AA20;
        private uint BLUE_COLOR = 0xFFAA2020;
        private uint ERROR_COLOR = 0xFFFF00FF;

        public SKColor ToSKColor(uint olive_color)
        {
            return new SKColor((byte)OLIVEC_RED(olive_color), (byte)OLIVEC_GREEN(olive_color), (byte)OLIVEC_BLUE(olive_color), (byte)OLIVEC_ALPHA(olive_color));
        }

        public static bool CompareOlivecCanvas(Olivec_Canvas oc, string pngFilePath)
        {
            var span = new Span<uint>(oc.pixels, (int)(oc.width * oc.height));
            var byteSpan = MemoryMarshal.Cast<uint, byte>(span);
            using (var stream = File.OpenRead(Path.Combine("test", pngFilePath)))
            {
                ImageResult image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);

                for (int index = 0; index < image.Data.Length; index++)
                {
                    if (byteSpan[index] != image.Data[index])
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        [TestMethod]
        public void test_fill_rect()
        {
            var width = 128;
            var height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                olivec_rect(oc, width / 2 - width / 8, height / 2 - height / 8, width / 4, height / 4, RED_COLOR);
                olivec_rect(oc, width - 1, height - 1, -width / 2, -height / 2, GREEN_COLOR);
                olivec_rect(oc, -width / 4, -height / 4, width / 2, height / 2, BLUE_COLOR);

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "fill_rect_expected.png"));
            }
        }

        [TestMethod]
        public void test_fill_circle()
        {
            var width = 128;
            var height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                olivec_circle(oc, 0, 0, width / 2, RED_COLOR);
                olivec_circle(oc, width / 2, height / 2, width / 4, BLUE_COLOR);
                olivec_circle(oc, width * 3 / 4, height * 3 / 4, -width / 4, GREEN_COLOR);

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "fill_circle_expected.png"));
            }
        }

        [TestMethod]
        public void test_draw_line()
        {
            var width = 128;
            var height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                olivec_line(oc, 0, 0, width, height, RED_COLOR);
                olivec_line(oc, width, 0, 0, height, BLUE_COLOR);
                olivec_line(oc, width / 2, 0, width / 2, height, GREEN_COLOR);
                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "draw_line_expected.png"));
            }
        }

        [TestMethod]
        public void test_fill_triangle()
        {
            var width = 128;
            var height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);

                {
                    int x1 = width / 2, y1 = height / 8;
                    int x2 = width / 8, y2 = height / 2;
                    int x3 = width * 7 / 8, y3 = height * 7 / 8;
                    olivec_triangle(oc, x1, y1, x2, y2, x3, y3, RED_COLOR);
                }

                {
                    int x1 = width / 2, y1 = height * 2 / 8;
                    int x2 = width * 2 / 8, y2 = height / 2;
                    int x3 = width * 6 / 8, y3 = height / 2;
                    olivec_triangle(oc, x1, y1, x2, y2, x3, y3, GREEN_COLOR);
                }

                {
                    int x1 = width / 8, y1 = height / 8;
                    int x2 = width / 8, y2 = height * 3 / 8;
                    int x3 = width * 3 / 8, y3 = height * 3 / 8;
                    olivec_triangle(oc, x1, y1, x2, y2, x3, y3, BLUE_COLOR);
                }

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "fill_triangle_expected.png"));
            }
        }

        [TestMethod]
        public void test_alpha_blending()
        {
            var width = 128;
            var height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                olivec_rect(oc, 0, 0, width * 3 / 4, height * 3 / 4, RED_COLOR);
                olivec_rect(oc, width - 1, height - 1, -width * 3 / 4, -height * 3 / 4, 0x5520AA20);
                olivec_circle(oc, width / 2, height / 2, width / 4, 0xBBAA2020);
                olivec_triangle(oc, 0, height - 1, width - 1, height - 1, width / 2, 0, 0xBB20AAAA);
                olivec_triangle3c(oc, 0, 0, width - 1, 0, width / 2, height - 1, 0xBB2020AA, 0xBB20AA20, 0xBBAA2020);

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "alpha_blending_expected.png"));
            }
        }

        [TestMethod]
        public void test_checker_example()
        {
            int width = 800 / 2;
            int height = 600 / 2;
            int cols = (8 * 2);
            int rows = (6 * 2);
            int cell_width = (width / cols);
            int cell_height = (height / rows);
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);

                olivec_fill(oc, BACKGROUND_COLOR);

                for (int y = 0; y < rows; ++y)
                {
                    for (int x = 0; x < cols; ++x)
                    {
                        var color = BACKGROUND_COLOR;
                        if ((x + y) % 2 == 0)
                        {
                            color = 0xFF2020FF;
                        }
                        olivec_rect(oc, x * cell_width, y * cell_height, cell_width, cell_height, color);
                    }
                }
                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "checker_example_expected.png"));
            }
        }

        [TestMethod]
        public void test_circle_example()
        {
            int width = 800 / 2;
            int height = 600 / 2;
            int cols = (8 * 2);
            int rows = (6 * 2);
            int cell_width = (width / cols);
            int cell_height = (height / rows);
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);

                olivec_fill(oc, BACKGROUND_COLOR);

                for (int y = 0; y < rows; ++y)
                {
                    for (int x = 0; x < cols; ++x)
                    {
                        float u = (float)x / cols;
                        float v = (float)y / rows;
                        float t = (u + v) / 2;

                        int radius = cell_width;
                        if (cell_height < radius) radius = cell_height;

                        olivec_circle(oc,
                                      x * cell_width + cell_width / 2, y * cell_height + cell_height / 2,
                                      (int)(radius / 8 * (1 - t) + radius / 2 * t),
                                      FOREGROUND_COLOR);
                    }
                }

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "circle_example_expected.png"));
            }
        }

        [TestMethod]
        public void test_lines_circle()
        {
            int width = 800 / 2;
            int height = 600 / 2;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);

                var n = 20;
                float angle = 2 * float.Pi / n;
                float length = width;
                if (length > height) length = height;
                length /= 3;
                float x1 = width / 2;
                float y1 = height / 2;
                for (var i = 0; i < n; ++i)
                {
                    float x2 = x1 + float.Cos(angle * i) * length;
                    float y2 = y1 + float.Sin(angle * i) * length;
                    olivec_line(oc, (int)x1, (int)y1, (int)x2, (int)y2, 0xFF1818FF);
                }

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "lines_circle_expected.png"));
            }
        }

        [TestMethod]
        public void test_lines_example()
        {
            int width = 800 / 2;
            int height = 600 / 2;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                olivec_line(oc, 0, 0, width, height, FOREGROUND_COLOR);
                olivec_line(oc, width, 0, 0, height, FOREGROUND_COLOR);
                olivec_line(oc, 0, 0, width / 4, height, 0xFF20FF20);
                olivec_line(oc, width / 4, 0, 0, height, 0xFF20FF20);
                olivec_line(oc, width, 0, width / 4 * 3, height, 0xFF20FF20);
                olivec_line(oc, width / 4 * 3, 0, width, height, 0xFF20FF20);
                olivec_line(oc, 0, height / 2, width, height / 2, 0xFFFF3030);
                olivec_line(oc, width / 2, 0, width / 2, height, 0xFFFF3030);

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "lines_example_expected.png"));
            }
        }

        [TestMethod]
        public void test_line_edge_cases()
        {
            int width = 10;
            int height = 10;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);
                // One pixel line
                olivec_line(oc, width / 2, height / 2, width / 2, height / 2, FOREGROUND_COLOR);
                // Out-of-bounds horizontally
                olivec_line(oc, width + 10, height / 2, width + 20, height / 2, FOREGROUND_COLOR);
                // Out-of-bounds vertically
                olivec_line(oc, width / 2, height + 10, width / 2, height + 20, FOREGROUND_COLOR);

                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "line_edge_cases_expected.png"));
            }
        }

        [TestMethod]
        public void test_frame()
        {
            int width = 256;
            int height = 128;
            var pixels = new uint[width * height];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas oc = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(oc, BACKGROUND_COLOR);

                {
                    var w = width / 2;
                    var h = height / 2;
                    olivec_frame(oc, 0, 0, w, h, 1, RED_COLOR);
                }

                {
                    olivec_frame(oc, width / 2, height / 2, width, height, 1, GREEN_COLOR);
                }

                // Odd thiccness
                {
                    var w = width / 2;
                    var h = height / 2;
                    var t = 5;
                    olivec_frame(oc, width / 2 - w / 2, height / 2 - h / 2, w, h, t, WHITE_COLOR);
                    olivec_frame(oc, width / 2 - w / 2, height / 2 - h / 2, w, h, 1, RED_COLOR);
                }

                // Even thiccness
                {
                    var w = width / 4 + 1;
                    var h = height / 4;
                    var t = 6;
                    olivec_frame(oc, width / 2 - w / 2, height / 2 - h / 2, w, h, t, WHITE_COLOR);
                    olivec_frame(oc, width / 2 - w / 2, height / 2 - h / 2, w, h, 1, RED_COLOR);
                }

                // Zero thiccness
                {
                    var w = width / 8;
                    var h = height / 8;
                    var t = 0;
                    olivec_frame(oc, width / 2 - w / 2, height / 2 - h / 2, w, h, t, WHITE_COLOR);
                }
                WritePng(oc);

                Assert.IsTrue(CompareOlivecCanvas(oc, "frame_expected.png"));
            }
        }

        public ImageResult tsodinCup_pixels
        {
            get
            {
                using (var stream = File.OpenRead(Path.Combine("test", "tsodinCup.png")))
                {
                    ImageResult image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);

                    return image;
                }
            }
        }

        public ImageResult tsodinPog_pixels
        {
            get
            {
                using (var stream = File.OpenRead(Path.Combine("test", "tsodinPog.png")))
                {
                    ImageResult image = ImageResult.FromStream(stream, StbImageSharp.ColorComponents.RedGreenBlueAlpha);

                    return image;
                }
            }
        }

        [TestMethod]
        public void test_sprite_blend()
        {
            int width = 128;
            int height = 128;
            var pixels = new uint[width * height];
            var src_pixels = new uint[width * height];

            fixed (uint* p = pixels)
            fixed (uint* src_p = src_pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                olivec_fill(dst, RED_COLOR);
                Olivec_Canvas src = olivec_canvas(src_p, (uint)width, (uint)height, (uint)width);

                for (var y = 0; y < src.height; ++y)
                {
                    for (var x = 0; x < src.width; ++x)
                    {
                        if ((x + y) % 2 == 0)
                        {
                            OLIVEC_PIXEL(src, x, y) = 0;
                        }
                        else
                        {
                            OLIVEC_PIXEL(src, x, y) = GREEN_COLOR;
                        }
                    }
                }

                olivec_sprite_blend(dst, 0, 0, width, height, src);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_out_of_bounds_cut()
        {
            int width = 128;
            int height = 128;
            var pixels = new uint[width * height];
            var tsodinPogPixels = tsodinPog_pixels;

            fixed (uint* p = pixels)
            fixed (byte* src_p = tsodinPogPixels.Data)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                Olivec_Canvas src = olivec_canvas((uint*)src_p, (uint)tsodinPogPixels.Width, (uint)tsodinPogPixels.Height, (uint)tsodinPogPixels.Width);

                olivec_fill(dst, RED_COLOR);
                olivec_sprite_blend(dst, -width / 2, -height / 2, width, height, src);
                olivec_sprite_blend(dst, width / 2, -height / 2, width, height, src);
                olivec_sprite_blend(dst, -width / 2, height / 2, width, height, src);
                olivec_sprite_blend(dst, width / 2, height / 2, width, height, src);
                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_out_of_bounds_cut_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_flip()
        {
            int width = 128;
            int height = 128;
            var pixels = new uint[width * height];
            var tsodinPogPixels = tsodinPog_pixels;
            fixed (uint* p = pixels)
            fixed (byte* src_p = tsodinPogPixels.Data)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                Olivec_Canvas src = olivec_canvas((uint*)src_p, (uint)tsodinPogPixels.Width, (uint)tsodinPogPixels.Height, (uint)tsodinPogPixels.Width);

                olivec_fill(dst, RED_COLOR);
                olivec_sprite_blend(dst, 0, 0, width / 2, height / 2, src);
                olivec_sprite_blend(dst, width - 1, 0, -width / 2, height / 2, src);
                olivec_sprite_blend(dst, 0, height - 1, width / 2, -height / 2, src);
                olivec_sprite_blend(dst, width - 1, height - 1, -width / 2, -height / 2, src);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_flip_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_flip_cut()
        {
            int width = 128;
            int height = 128;
            var pixels = new uint[width * height];
            var tsodinPogPixels = tsodinPog_pixels;
            fixed (uint* p = pixels)
            fixed (byte* src_p = tsodinPogPixels.Data)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)width, (uint)height, (uint)width);
                Olivec_Canvas src = olivec_canvas((uint*)src_p, (uint)tsodinPogPixels.Width, (uint)tsodinPogPixels.Height, (uint)tsodinPogPixels.Width);

                olivec_fill(dst, RED_COLOR);
                olivec_sprite_blend(dst, -width / 2, -height / 2, width, height, src);
                olivec_sprite_blend(dst, width - 1 + width / 2, -height / 2, -width, height, src);
                olivec_sprite_blend(dst, -width / 2, height - 1 + height / 2, width, -height, src);
                olivec_sprite_blend(dst, width - 1 + width / 2, height - 1 + height / 2, -width, -height, src);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_flip_cut_expected.png"));
            }
        }

        [TestMethod]
        public void test_empty_rect()
        {
            var w = 8;
            var h = 8;
            var pixels = new uint[w * h];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)w, (uint)h, (uint)w);
                olivec_fill(dst, BACKGROUND_COLOR);
                olivec_rect(dst, w / 2, h / 2, 0, 0, FOREGROUND_COLOR);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "empty_rect_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_empty_rect()
        {
            var w = 8;
            var h = 8;
            var pixels = new uint[w * h];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)w, (uint)h, (uint)w);
                olivec_fill(dst, BACKGROUND_COLOR);
                olivec_rect(dst, w / 2, h / 2, 0, 0, FOREGROUND_COLOR);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_empty_rect_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_null()
        {
            var w = 8;
            var h = 8;
            var pixels = new uint[w * h];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)w, (uint)h, (uint)w);
                olivec_fill(dst, BACKGROUND_COLOR);
                olivec_sprite_blend(dst, 0, 0, w, h, OLIVEC_CANVAS_NULL);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_null_expected.png"));
            }
        }

        [TestMethod]
        public void test_sprite_blend_vs_copy()
        {
            var image = tsodinCup_pixels;
            fixed (byte* imgaeDataPtr = image.Data)
            {
                Olivec_Canvas tsodinCup = olivec_canvas((uint*)imgaeDataPtr, (uint)image.Width, (uint)image.Height, (uint)image.Width);
                var w = tsodinCup.width;
                var h = tsodinCup.height * 2;

                var pixels = new uint[w * h];

                fixed (uint* pixelsPtr = pixels)
                {
                    Olivec_Canvas dst = olivec_canvas(pixelsPtr, w, h, w);
                    olivec_fill(dst, RED_COLOR);
                    olivec_sprite_blend(dst, 0, 0, (int)tsodinCup.width, (int)tsodinCup.height, tsodinCup);
                    olivec_sprite_copy(dst, 0, (int)tsodinCup.height, (int)tsodinCup.width, (int)tsodinCup.height, tsodinCup);

                    WritePng(dst);

                    Assert.IsTrue(CompareOlivecCanvas(dst, "sprite_blend_vs_copy_expected.png"));
                }
            }
        }

        [TestMethod]
        public void test_barycentric_overflow()
        {
            var w = 256;
            var h = 256;
            var pixels = new uint[w * h];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)w, (uint)h, (uint)w);
                olivec_fill(dst, 0xFF181818);
                olivec_triangle3c(dst, w / 4, h / 4, w / 2, 0, 0, h, 0xFF0000FF, 0xFF00FF00, 0xFFFF0000);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "barycentric_overflow_expected.png"));
            }
        }

        [TestMethod]
        public void test_triangle_order_flip()
        {
            var w = 256;
            var h = 256;
            var pixels = new uint[w * h];
            fixed (uint* p = pixels)
            {
                Olivec_Canvas dst = olivec_canvas(p, (uint)w, (uint)h, (uint)w);
                olivec_fill(dst, 0xFF181818);
                olivec_triangle3c(
                    dst,
                    w / 4, h / 4,
                    0, h,
                    w, 0,
                    0xFF00FF00,
                    0xFFFF0000,
                    0xFF0000FF);
                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "triangle_order_flip_expected.png"));
            }
        }

        [TestMethod]
        public void test_bilinear_interpolation()
        {
            var factor = 2u;
            var tsodinPog = tsodinPog_pixels;
            fixed (byte* tsodinPogPixelsPtr = tsodinPog.Data)
            {
                Olivec_Canvas src = olivec_canvas((uint*)tsodinPogPixelsPtr, (uint)tsodinPog.Width, (uint)tsodinPog.Height, (uint)tsodinPog.Width);

                var dstPixels = new uint[src.width * factor * 2 * src.height * factor];
                fixed (uint* dstPixelsPtr = dstPixels)
                {
                    Olivec_Canvas dst = olivec_canvas(dstPixelsPtr, src.width * factor * 2, (uint)src.height * factor, (uint)src.width * factor * 2);
                    olivec_fill(dst, RED_COLOR);
                    olivec_sprite_copy(dst, 0, 0, (int)(src.width * factor), (int)(src.height * factor), src);
                    olivec_sprite_copy_bilinear(dst, (int)(src.width * factor), 0, (int)(src.width * factor), (int)(src.height * factor), src);

                    WritePng(dst);

                    Assert.IsTrue(CompareOlivecCanvas(dst, "bilinear_interpolation_expected.png"));
                }
            }
        }

        [TestMethod]
        public void test_fill_ellipse()
        {
            var factor = 3u;
            var dstPixels = new uint[100 * factor * 50 * factor];
            fixed (uint* dstPixelsPtr = dstPixels)
            {
                Olivec_Canvas dst = olivec_canvas(dstPixelsPtr, 100 * factor, 50 * factor, 100 * factor);
                olivec_fill(dst, BACKGROUND_COLOR);
                olivec_ellipse(dst, (int)(dst.width / 2), (int)(dst.height / 2), (int)(dst.width / 3), (int)(dst.height / 3), RED_COLOR);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "fill_ellipse_expected.png"));
            }
        }

        [TestMethod]
        public void test_line_bug_offset()
        {
            var factor = 3u;
            var width = 100 * factor;
            var height = 50 * factor;
            var dstPixels = new uint[width * height];
            fixed (uint* dstPixelsPtr = dstPixels)
            {
                Olivec_Canvas dst = olivec_canvas(dstPixelsPtr, width, height, width);
                olivec_fill(dst, BACKGROUND_COLOR);
                int x1 = 50;
                int y1 = 100;
                int x2 = 0;
                int y2 = -100;
                olivec_line(dst, x1, y1, x2, y2, GREEN_COLOR);
                olivec_circle(dst, x1, y1, 5, RED_COLOR);

                WritePng(dst);

                Assert.IsTrue(CompareOlivecCanvas(dst, "line_bug_offset_expected.png"));
            }
        }
    }
}