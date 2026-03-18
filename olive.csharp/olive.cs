namespace olive
{
    /// <summary>
    /// csharp version of olive.c
    /// </summary>
    public static unsafe class olive
    {
        private static void OLIVEC_SWAP<T>(T* a, T* b) where T : struct
        {
            T t = *a;
            *a = *b;
            *b = t;
        }

        private static void OLIVEC_SWAP<T>(ref T a, ref T b)
        {
            T t = a;
            a = b;
            b = t;
        }

        private static int OLIVEC_SIGN(int x)
        {
            return (x > 0 ? 1 : 0) - (x < 0 ? 1 : 0);
        }

        private static int OLIVEC_ABS(int x)
        {
            return OLIVEC_SIGN(x) * x;
        }

        private struct Olivec_Font
        {
            public uint width;
            public uint height;
            public char* data;
        }

        private const int OLIVEC_DEFAULT_FONT_HEIGHT = 6;
        private const int OLIVEC_DEFAULT_FONT_WIDTH = 6;

        private const int OLIVEC_AA_RES = 2;

        private static readonly char[] olivec_default_glyphs = new char[128 * OLIVEC_DEFAULT_FONT_HEIGHT * OLIVEC_DEFAULT_FONT_WIDTH];

        private static readonly Olivec_Font olivec_default_font = new()
        {
            width = OLIVEC_DEFAULT_FONT_WIDTH,
            height = OLIVEC_DEFAULT_FONT_HEIGHT,
        };

        public struct Olivec_Canvas
        {
            public uint* pixels;
            public uint width;
            public uint height;
            public uint stride;
        }

        public static readonly Olivec_Canvas OLIVEC_CANVAS_NULL = new Olivec_Canvas();

        public static ref uint OLIVEC_PIXEL(Olivec_Canvas oc, uint x, uint y)
        {
            return ref (oc).pixels[(y) * (oc).stride + (x)];
        }

        public static ref uint OLIVEC_PIXEL(Olivec_Canvas oc, int x, int y)
        {
            return ref (oc).pixels[(y) * (oc).stride + (x)];
        }

        public static uint* _OLIVEC_PIXEL(Olivec_Canvas oc, int x, int y)
        {
            return &(oc).pixels[(y) * (oc).stride + (x)];
        }

        public struct Olivec_Normalized_Rect
        {
            // Safe ranges to iterate over.
            public int x1, x2;

            public int y1, y2;

            // Original uncut ranges some parts of which may be outside of the canvas boundaries.
            public int ox1, ox2;

            public int oy1, oy2;
        }

        /// <summary>
        /// 创建一个新的画布（canvas），绑定到给定像素数组，宽、高和每行像素步长（stride）
        /// </summary>
        /// <param name="pixels"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="stride"></param>
        /// <returns></returns>
        public static Olivec_Canvas olivec_canvas(uint* pixels, uint width, uint height, uint stride)
        {
            Olivec_Canvas oc = new()
            {
                pixels = pixels,
                width = width,
                height = height,
                stride = stride
            };
            return oc;
        }

        /// <summary>
        /// 将矩形裁剪到 canvas 范围，返回标准化的矩形信息（防止越界）。
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="canvas_width"></param>
        /// <param name="canvas_height"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        public static bool olivec_normalize_rect(int x, int y, int w, int h,
                                      uint canvas_width, uint canvas_height,
                                      Olivec_Normalized_Rect* nr)
        {
            // No need to render empty rectangle
            if (w == 0) return false;
            if (h == 0) return false;

            nr->ox1 = x;
            nr->oy1 = y;

            // Convert the rectangle to 2-points representation
            nr->ox2 = nr->ox1 + OLIVEC_SIGN(w) * (OLIVEC_ABS(w) - 1);
            if (nr->ox1 > nr->ox2) OLIVEC_SWAP(&nr->ox1, &nr->ox2);
            nr->oy2 = nr->oy1 + OLIVEC_SIGN(h) * (OLIVEC_ABS(h) - 1);
            if (nr->oy1 > nr->oy2) OLIVEC_SWAP(&nr->oy1, &nr->oy2);

            // Cull out invisible rectangle
            if (nr->ox1 >= (int)canvas_width) return false;
            if (nr->ox2 < 0) return false;
            if (nr->oy1 >= (int)canvas_height) return false;
            if (nr->oy2 < 0) return false;

            nr->x1 = nr->ox1;
            nr->y1 = nr->oy1;
            nr->x2 = nr->ox2;
            nr->y2 = nr->oy2;

            // Clamp the rectangle to the boundaries
            if (nr->x1 < 0) nr->x1 = 0;
            if (nr->x2 >= (int)canvas_width) nr->x2 = (int)canvas_width - 1;
            if (nr->y1 < 0) nr->y1 = 0;
            if (nr->y2 >= (int)canvas_height) nr->y2 = (int)canvas_height - 1;

            return true;
        }

        /// <summary>
        /// 从已有 canvas 中裁剪出一个子区域，返回子 canvas（类似视口）。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <returns></returns>
        public static Olivec_Canvas olivec_subcanvas(Olivec_Canvas oc, int x, int y, int w, int h)
        {
            Olivec_Normalized_Rect nr = new() { };
            if (!olivec_normalize_rect(x, y, w, h, oc.width, oc.height, &nr)) return OLIVEC_CANVAS_NULL;
            oc.pixels = _OLIVEC_PIXEL(oc, nr.x1, nr.y1);
            oc.width = (uint)(nr.x2 - nr.x1 + 1);
            oc.height = (uint)(nr.y2 - nr.y1 + 1);
            return oc;
        }

        public static uint OLIVEC_RED(uint color) => (color & 0x000000FF) >> (8 * 0);

        public static uint OLIVEC_GREEN(uint color) => ((color) & 0x0000FF00) >> (8 * 1);

        public static uint OLIVEC_BLUE(uint color) => ((color) & 0x00FF0000) >> (8 * 2);

        public static uint OLIVEC_ALPHA(uint color) => ((color) & 0xFF000000) >> (8 * 3);

        public static uint OLIVEC_RGBA(uint r, uint g, uint b, uint a) =>
           ((r & 0xFF) << 0) | ((g & 0xFF) << 8) | ((b & 0xFF) << 16) | ((a & 0xFF) << 24);

        /// <summary>
        /// 将颜色 c2 按 alpha 合成到 c1 上，实现简单的透明混合。
        /// </summary>
        /// <param name="c1"></param>
        /// <param name="c2"></param>
        public static void olivec_blend_color(uint* c1, uint c2)
        {
            uint r1 = OLIVEC_RED(*c1);
            uint g1 = OLIVEC_GREEN(*c1);
            uint b1 = OLIVEC_BLUE(*c1);
            uint a1 = OLIVEC_ALPHA(*c1);

            uint r2 = OLIVEC_RED(c2);
            uint g2 = OLIVEC_GREEN(c2);
            uint b2 = OLIVEC_BLUE(c2);
            uint a2 = OLIVEC_ALPHA(c2);

            r1 = (r1 * (255 - a2) + r2 * a2) / 255; if (r1 > 255) r1 = 255;
            g1 = (g1 * (255 - a2) + g2 * a2) / 255; if (g1 > 255) g1 = 255;
            b1 = (b1 * (255 - a2) + b2 * a2) / 255; if (b1 > 255) b1 = 255;

            *c1 = OLIVEC_RGBA(r1, g1, b1, a1);
        }

        /// <summary>
        /// 将整个 canvas 填充为指定颜色。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="color"></param>
        public static void olivec_fill(Olivec_Canvas oc, uint color)
        {
            for (uint y = 0; y < oc.height; ++y)
            {
                for (uint x = 0; x < oc.width; ++x)
                {
                    OLIVEC_PIXEL(oc, x, y) = color;
                }
            }
        }

        /// <summary>
        /// 绘制一个实心矩形，左上角 (x,y)，宽 w，高 h，填充指定颜色。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="color"></param>
        public static void olivec_rect(Olivec_Canvas oc, int x, int y, int w, int h, uint color)
        {
            Olivec_Normalized_Rect nr = new() { };
            if (!olivec_normalize_rect(x, y, w, h, oc.width, oc.height, &nr)) return;
            for (int x1 = nr.x1; x1 <= nr.x2; ++x1)
            {
                for (int y1 = nr.y1; y1 <= nr.y2; ++y1)
                {
                    olivec_blend_color(_OLIVEC_PIXEL(oc, x1, y1), color);
                }
            }
        }

        /// <summary>
        /// 绘制矩形边框，厚度 thiccness，不填充内部。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="t"></param>
        /// <param name="color"></param>
        public static void olivec_frame(Olivec_Canvas oc, int x, int y, int w, int h, int t, uint color)
        {
            if (t == 0) return; // Nothing to render

            // Convert the rectangle to 2-points representation
            int x1 = x;
            int y1 = y;
            int x2 = x1 + OLIVEC_SIGN(w) * (OLIVEC_ABS(w) - 1);
            if (x1 > x2) OLIVEC_SWAP(ref x1, ref x2);
            int y2 = y1 + OLIVEC_SIGN(h) * (OLIVEC_ABS(h) - 1);
            if (y1 > y2) OLIVEC_SWAP(ref y1, ref y2);

            olivec_rect(oc, x1 - t / 2, y1 - t / 2, (x2 - x1 + 1) + t / 2 * 2, t, color);  // Top
            olivec_rect(oc, x1 - t / 2, y1 - t / 2, t, (y2 - y1 + 1) + t / 2 * 2, color);  // Left
            olivec_rect(oc, x1 - t / 2, y2 + t / 2, (x2 - x1 + 1) + t / 2 * 2, -t, color); // Bottom
            olivec_rect(oc, x2 + t / 2, y1 - t / 2, -t, (y2 - y1 + 1) + t / 2 * 2, color); // Right
        }

        /// <summary>
        /// 绘制实心椭圆，中心 (cx, cy)，x 半轴 rx，y 半轴 ry。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="cx"></param>
        /// <param name="cy"></param>
        /// <param name="rx"></param>
        /// <param name="ry"></param>
        /// <param name="color"></param>
        public static void olivec_ellipse(Olivec_Canvas oc, int cx, int cy, int rx, int ry, uint color)
        {
            Olivec_Normalized_Rect nr = new() { };
            int rx1 = rx + OLIVEC_SIGN(rx);
            int ry1 = ry + OLIVEC_SIGN(ry);
            if (!olivec_normalize_rect(cx - rx1, cy - ry1, 2 * rx1, 2 * ry1, oc.width, oc.height, &nr)) return;

            for (int y = nr.y1; y <= nr.y2; ++y)
            {
                for (int x = nr.x1; x <= nr.x2; ++x)
                {
                    float nx = (x + 0.5f - nr.x1) / (2.0f * rx1);
                    float ny = (y + 0.5f - nr.y1) / (2.0f * ry1);
                    float dx = nx - 0.5f;
                    float dy = ny - 0.5f;
                    if (dx * dx + dy * dy <= 0.5f * 0.5f)
                    {
                        OLIVEC_PIXEL(oc, x, y) = color;
                    }
                }
            }
        }

        /// <summary>
        /// 绘制实心圆，圆心 (cx, cy)，半径 r，填充颜色。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="cx"></param>
        /// <param name="cy"></param>
        /// <param name="r"></param>
        /// <param name="color"></param>
        public static void olivec_circle(Olivec_Canvas oc, int cx, int cy, int r, uint color)
        {
            Olivec_Normalized_Rect nr = new() { };
            int r1 = r + OLIVEC_SIGN(r);
            if (!olivec_normalize_rect(cx - r1, cy - r1, 2 * r1, 2 * r1, oc.width, oc.height, &nr)) return;

            for (int y = nr.y1; y <= nr.y2; ++y)
            {
                for (int x = nr.x1; x <= nr.x2; ++x)
                {
                    int count = 0;
                    for (int sox = 0; sox < OLIVEC_AA_RES; ++sox)
                    {
                        for (int soy = 0; soy < OLIVEC_AA_RES; ++soy)
                        {
                            // TODO: switch to 64 bits to make the overflow less likely
                            // Also research the probability of overflow
                            int res1 = (OLIVEC_AA_RES + 1);
                            int dx = (x * res1 * 2 + 2 + sox * 2 - res1 * cx * 2 - res1);
                            int dy = (y * res1 * 2 + 2 + soy * 2 - res1 * cy * 2 - res1);
                            if (dx * dx + dy * dy <= res1 * res1 * r * r * 2 * 2) count += 1;
                        }
                    }
                    uint alpha = (uint)(((color & 0xFF000000) >> (3 * 8)) * count / OLIVEC_AA_RES / OLIVEC_AA_RES);
                    uint updated_color = (color & 0x00FFFFFF) | (alpha << (3 * 8));
                    olivec_blend_color(_OLIVEC_PIXEL(oc, x, y), updated_color);
                }
            }
        }

        /// <summary>
        /// 判断坐标 (x, y) 是否在 canvas 范围内，避免越界访问。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static bool olivec_in_bounds(Olivec_Canvas oc, int x, int y)
        {
            return 0 <= x && x < (int)oc.width && 0 <= y && y < (int)oc.height;
        }

        /// <summary>
        /// 绘制从 (x1,y1) 到 (x2,y2) 的直线（当前实现没有厚度变化）。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="color"></param>
        public static void olivec_line(Olivec_Canvas oc, int x1, int y1, int x2, int y2, uint color)
        {
            int dx = x2 - x1;
            int dy = y2 - y1;

            // If both of the differences are 0 there will be a division by 0 below.
            if (dx == 0 && dy == 0)
            {
                if (olivec_in_bounds(oc, x1, y1))
                {
                    olivec_blend_color(_OLIVEC_PIXEL(oc, x1, y1), color);
                }
                return;
            }

            if (OLIVEC_ABS(dx) > OLIVEC_ABS(dy))
            {
                if (x1 > x2)
                {
                    OLIVEC_SWAP(ref x1, ref x2);
                    OLIVEC_SWAP(ref y1, ref y2);
                }

                for (int x = x1; x <= x2; ++x)
                {
                    int y = dy * (x - x1) / dx + y1;
                    // TODO: move boundary checks out side of the loops in olivec_draw_line
                    if (olivec_in_bounds(oc, x, y))
                    {
                        olivec_blend_color(_OLIVEC_PIXEL(oc, x, y), color);
                    }
                }
            }
            else
            {
                if (y1 > y2)
                {
                    OLIVEC_SWAP(ref x1, ref x2);
                    OLIVEC_SWAP(ref y1, ref y2);
                }

                for (int y = y1; y <= y2; ++y)
                {
                    int x = dx * (y - y1) / dy + x1;
                    // TODO: move boundary checks out side of the loops in olivec_draw_line
                    if (olivec_in_bounds(oc, x, y))
                    {
                        olivec_blend_color(_OLIVEC_PIXEL(oc, x, y), color);
                    }
                }
            }
        }

        public static uint mix_colors2(uint c1, uint c2, int u1, int det)
        {
            // TODO: estimate how much overflows are an issue in integer only environment
            long r1 = OLIVEC_RED(c1);
            long g1 = OLIVEC_GREEN(c1);
            long b1 = OLIVEC_BLUE(c1);
            long a1 = OLIVEC_ALPHA(c1);

            long r2 = OLIVEC_RED(c2);
            long g2 = OLIVEC_GREEN(c2);
            long b2 = OLIVEC_BLUE(c2);
            long a2 = OLIVEC_ALPHA(c2);

            if (det != 0)
            {
                int u2 = det - u1;
                long r4 = (r1 * u2 + r2 * u1) / det;
                long g4 = (g1 * u2 + g2 * u1) / det;
                long b4 = (b1 * u2 + b2 * u1) / det;
                long a4 = (a1 * u2 + a2 * u1) / det;

                return OLIVEC_RGBA((uint)r4, (uint)g4, (uint)b4, (uint)a4);
            }

            return 0;
        }

        public static uint mix_colors3(uint c1, uint c2, uint c3, int u1, int u2, int det)
        {
            // TODO: estimate how much overflows are an issue in integer only environment
            long r1 = OLIVEC_RED(c1);
            long g1 = OLIVEC_GREEN(c1);
            long b1 = OLIVEC_BLUE(c1);
            long a1 = OLIVEC_ALPHA(c1);

            long r2 = OLIVEC_RED(c2);
            long g2 = OLIVEC_GREEN(c2);
            long b2 = OLIVEC_BLUE(c2);
            long a2 = OLIVEC_ALPHA(c2);

            long r3 = OLIVEC_RED(c3);
            long g3 = OLIVEC_GREEN(c3);
            long b3 = OLIVEC_BLUE(c3);
            long a3 = OLIVEC_ALPHA(c3);

            if (det != 0)
            {
                int u3 = det - u1 - u2;
                long r4 = (r1 * u1 + r2 * u2 + r3 * u3) / det;
                long g4 = (g1 * u1 + g2 * u2 + g3 * u3) / det;
                long b4 = (b1 * u1 + b2 * u2 + b3 * u3) / det;
                long a4 = (a1 * u1 + a2 * u2 + a3 * u3) / det;

                return OLIVEC_RGBA((uint)r4, (uint)g4, (uint)b4, (uint)a4);
            }

            return 0;
        }

        /// <summary>
        /// 计算点 (xp, yp) 在三角形中的重心坐标，用于插值计算。
        /// </summary>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="xp"></param>
        /// <param name="yp"></param>
        /// <param name="u1"></param>
        /// <param name="u2"></param>
        /// <param name="det"></param>
        /// <returns></returns>
        public static bool olivec_barycentric(int x1, int y1, int x2, int y2, int x3, int y3, int xp, int yp, int* u1, int* u2, int* det)
        {
            *det = ((x1 - x3) * (y2 - y3) - (x2 - x3) * (y1 - y3));
            *u1 = ((y2 - y3) * (xp - x3) + (x3 - x2) * (yp - y3));
            *u2 = ((y3 - y1) * (xp - x3) + (x1 - x3) * (yp - y3));
            int u3 = *det - *u1 - *u2;
            return (
                       (OLIVEC_SIGN(*u1) == OLIVEC_SIGN(*det) || *u1 == 0) &&
                       (OLIVEC_SIGN(*u2) == OLIVEC_SIGN(*det) || *u2 == 0) &&
                       (OLIVEC_SIGN(u3) == OLIVEC_SIGN(*det) || u3 == 0)
                   );
        }

        /// <summary>
        /// 将三角形边界坐标裁剪到 canvas 范围，返回裁剪后的最小/最大 x、y。
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="lx"></param>
        /// <param name="hx"></param>
        /// <param name="ly"></param>
        /// <param name="hy"></param>
        /// <returns></returns>
        public static bool olivec_normalize_triangle(uint width, uint height, int x1, int y1, int x2, int y2, int x3, int y3, int* lx, int* hx, int* ly, int* hy)
        {
            *lx = x1;
            *hx = x1;
            if (*lx > x2) *lx = x2;
            if (*lx > x3) *lx = x3;
            if (*hx < x2) *hx = x2;
            if (*hx < x3) *hx = x3;
            if (*lx < 0) *lx = 0;
            if ((uint)*lx >= width) return false; ;
            if (*hx < 0) return false; ;
            if ((uint)*hx >= width) *hx = (int)(width - 1);

            *ly = y1;
            *hy = y1;
            if (*ly > y2) *ly = y2;
            if (*ly > y3) *ly = y3;
            if (*hy < y2) *hy = y2;
            if (*hy < y3) *hy = y3;
            if (*ly < 0) *ly = 0;
            if ((uint)*ly >= height) return false; ;
            if (*hy < 0) return false; ;
            if ((uint)*hy >= height) *hy = (int)(height - 1);

            return true;
        }

        /// <summary>
        /// 绘制带顶点颜色插值的三角形，每个顶点颜色不同，自动做颜色渐变。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="c1"></param>
        /// <param name="c2"></param>
        /// <param name="c3"></param>
        public static void olivec_triangle3c(Olivec_Canvas oc, int x1, int y1, int x2, int y2, int x3, int y3, uint c1, uint c2, uint c3)
        {
            int lx, hx, ly, hy;
            if (olivec_normalize_triangle(oc.width, oc.height, x1, y1, x2, y2, x3, y3, &lx, &hx, &ly, &hy))
            {
                for (int y = ly; y <= hy; ++y)
                {
                    for (int x = lx; x <= hx; ++x)
                    {
                        int u1, u2, det;
                        if (olivec_barycentric(x1, y1, x2, y2, x3, y3, x, y, &u1, &u2, &det))
                        {
                            olivec_blend_color(_OLIVEC_PIXEL(oc, x, y), mix_colors3(c1, c2, c3, u1, u2, det));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 绘制带 z-buffer 的三角形，支持深度测试，用于简单 3D 渲染。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="z1"></param>
        /// <param name="z2"></param>
        /// <param name="z3"></param>
        public static void olivec_triangle3z(Olivec_Canvas oc, int x1, int y1, int x2, int y2, int x3, int y3, float z1, float z2, float z3)
        {
            int lx, hx, ly, hy;
            if (olivec_normalize_triangle(oc.width, oc.height, x1, y1, x2, y2, x3, y3, &lx, &hx, &ly, &hy))
            {
                for (int y = ly; y <= hy; ++y)
                {
                    for (int x = lx; x <= hx; ++x)
                    {
                        int u1, u2, det;
                        if (olivec_barycentric(x1, y1, x2, y2, x3, y3, x, y, &u1, &u2, &det))
                        {
                            float z = z1 * u1 / det + z2 * u2 / det + z3 * (det - u1 - u2) / det;
                            OLIVEC_PIXEL(oc, x, y) = *(uint*)&z;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 绘制带纹理映射和深度的三角形，将纹理 canvas 映射到目标三角形。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="tx1"></param>
        /// <param name="ty1"></param>
        /// <param name="tx2"></param>
        /// <param name="ty2"></param>
        /// <param name="tx3"></param>
        /// <param name="ty3"></param>
        /// <param name="z1"></param>
        /// <param name="z2"></param>
        /// <param name="z3"></param>
        /// <param name="texture"></param>
        public static void olivec_triangle3uv(Olivec_Canvas oc, int x1, int y1, int x2, int y2, int x3, int y3, float tx1, float ty1, float tx2, float ty2, float tx3, float ty3, float z1, float z2, float z3, Olivec_Canvas texture)
        {
            int lx, hx, ly, hy;
            if (olivec_normalize_triangle(oc.width, oc.height, x1, y1, x2, y2, x3, y3, &lx, &hx, &ly, &hy))
            {
                for (int y = ly; y <= hy; ++y)
                {
                    for (int x = lx; x <= hx; ++x)
                    {
                        int u1, u2, det;
                        if (olivec_barycentric(x1, y1, x2, y2, x3, y3, x, y, &u1, &u2, &det))
                        {
                            int u3 = det - u1 - u2;
                            float z = z1 * u1 / det + z2 * u2 / det + z3 * (det - u1 - u2) / det;
                            float tx = tx1 * u1 / det + tx2 * u2 / det + tx3 * u3 / det;
                            float ty = ty1 * u1 / det + ty2 * u2 / det + ty3 * u3 / det;

                            int texture_x = (int)(tx / z * texture.width);
                            if (texture_x < 0) texture_x = 0;
                            if ((uint)texture_x >= texture.width) texture_x = (int)(texture.width - 1);

                            int texture_y = (int)(ty / z * texture.height);
                            if (texture_y < 0) texture_y = 0;
                            if ((uint)texture_y >= texture.height) texture_y = (int)(texture.height - 1);
                            OLIVEC_PIXEL(oc, x, y) = OLIVEC_PIXEL(texture, (int)texture_x, (int)texture_y);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 同<see cref="olivec_triangle3uv"/>, 但纹理采样使用双线性插值，效果更平滑。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="tx1"></param>
        /// <param name="ty1"></param>
        /// <param name="tx2"></param>
        /// <param name="ty2"></param>
        /// <param name="tx3"></param>
        /// <param name="ty3"></param>
        /// <param name="z1"></param>
        /// <param name="z2"></param>
        /// <param name="z3"></param>
        /// <param name="texture"></param>
        public static void olivec_triangle3uv_bilinear(Olivec_Canvas oc, int x1, int y1, int x2, int y2, int x3, int y3, float tx1, float ty1, float tx2, float ty2, float tx3, float ty3, float z1, float z2, float z3, Olivec_Canvas texture)
        {
            int lx, hx, ly, hy;
            if (olivec_normalize_triangle(oc.width, oc.height, x1, y1, x2, y2, x3, y3, &lx, &hx, &ly, &hy))
            {
                for (int y = ly; y <= hy; ++y)
                {
                    for (int x = lx; x <= hx; ++x)
                    {
                        int u1, u2, det;
                        if (olivec_barycentric(x1, y1, x2, y2, x3, y3, x, y, &u1, &u2, &det))
                        {
                            int u3 = det - u1 - u2;
                            float z = z1 * u1 / det + z2 * u2 / det + z3 * (det - u1 - u2) / det;
                            float tx = tx1 * u1 / det + tx2 * u2 / det + tx3 * u3 / det;
                            float ty = ty1 * u1 / det + ty2 * u2 / det + ty3 * u3 / det;

                            float texture_x = tx / z * texture.width;
                            if (texture_x < 0) texture_x = 0;
                            if (texture_x >= (float)texture.width) texture_x = texture.width - 1;

                            float texture_y = ty / z * texture.height;
                            if (texture_y < 0) texture_y = 0;
                            if (texture_y >= (float)texture.height) texture_y = texture.height - 1;

                            int precision = 100;
                            OLIVEC_PIXEL(oc, x, y) = olivec_pixel_bilinear(
                                                         texture,
                                                         (int)(texture_x * precision), (int)(texture_y * precision),
                                                         precision, precision);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 绘制实心三角形，顶点 (x1,y1),(x2,y2),(x3,y3)，填充颜色。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x1"></param>
        /// <param name="y1"></param>
        /// <param name="x2"></param>
        /// <param name="y2"></param>
        /// <param name="x3"></param>
        /// <param name="y3"></param>
        /// <param name="color"></param>
        public static void olivec_triangle(Olivec_Canvas oc, int x1, int y1, int x2, int y2, int x3, int y3, uint color)
        {
            int lx, hx, ly, hy;
            if (olivec_normalize_triangle(oc.width, oc.height, x1, y1, x2, y2, x3, y3, &lx, &hx, &ly, &hy))
            {
                for (int y = ly; y <= hy; ++y)
                {
                    for (int x = lx; x <= hx; ++x)
                    {
                        int u1, u2, det;
                        if (olivec_barycentric(x1, y1, x2, y2, x3, y3, x, y, &u1, &u2, &det))
                        {
                            olivec_blend_color(_OLIVEC_PIXEL(oc, x, y), color);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 将 sprite canvas 混合到目标 canvas 指定区域。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="sprite"></param>
        public static void olivec_sprite_blend(Olivec_Canvas oc, int x, int y, int w, int h, Olivec_Canvas sprite)
        {
            if (sprite.width == 0) return;
            if (sprite.height == 0) return;

            Olivec_Normalized_Rect nr = new() { };
            if (!olivec_normalize_rect(x, y, w, h, oc.width, oc.height, &nr)) return;

            int xa = nr.ox1;
            if (w < 0) xa = nr.ox2;
            int ya = nr.oy1;
            if (h < 0) ya = nr.oy2;
            for (int y1 = nr.y1; y1 <= nr.y2; ++y1)
            {
                for (int x1 = nr.x1; x1 <= nr.x2; ++x1)
                {
                    var nx = (x1 - xa) * ((int)sprite.width) / w;
                    var ny = (y1 - ya) * ((int)sprite.height) / h;
                    olivec_blend_color(_OLIVEC_PIXEL(oc, x1, y1), OLIVEC_PIXEL(sprite, nx, ny));
                }
            }
        }

        /// <summary>
        /// 将 sprite canvas 直接复制到目标 canvas 区域（无 alpha）。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="sprite"></param>
        public static void olivec_sprite_copy(Olivec_Canvas oc, int x, int y, int w, int h, Olivec_Canvas sprite)
        {
            if (sprite.width == 0) return;
            if (sprite.height == 0) return;

            // TODO: consider introducing flip parameter instead of relying on negative width and height
            // Similar to how SDL_RenderCopyEx does that
            Olivec_Normalized_Rect nr = new() { };
            if (!olivec_normalize_rect(x, y, w, h, oc.width, oc.height, &nr)) return;

            int xa = nr.ox1;
            if (w < 0) xa = nr.ox2;
            int ya = nr.oy1;
            if (h < 0) ya = nr.oy2;
            for (int y1 = nr.y1; y1 <= nr.y2; ++y1)
            {
                for (int x1 = nr.x1; x1 <= nr.x2; ++x1)
                {
                    var nx = (x1 - xa) * ((int)sprite.width) / w;
                    var ny = (y1 - ya) * ((int)sprite.height) / h;
                    OLIVEC_PIXEL(oc, x1, y1) = OLIVEC_PIXEL(sprite, nx, ny);
                }
            }
        }

        /// <summary>
        /// 在 sprite 中采样一个浮点位置，返回双线性插值的像素值。
        /// </summary>
        /// <param name="sprite"></param>
        /// <param name="nx"></param>
        /// <param name="ny"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <returns></returns>
        public static uint olivec_pixel_bilinear(Olivec_Canvas sprite, int nx, int ny, int w, int h)
        {
            int px = nx % w;
            int py = ny % h;

            int x1 = nx / w, x2 = nx / w;
            int y1 = ny / h, y2 = ny / h;
            if (px < w / 2)
            {
                // left
                px += w / 2;
                x1 -= 1;
                if (x1 < 0) x1 = 0;
            }
            else
            {
                // right
                px -= w / 2;
                x2 += 1;
                if ((uint)x2 >= sprite.width) x2 = (int)(sprite.width - 1);
            }

            if (py < h / 2)
            {
                // top
                py += h / 2;
                y1 -= 1;
                if (y1 < 0) y1 = 0;
            }
            else
            {
                // bottom
                py -= h / 2;
                y2 += 1;
                if ((uint)y2 >= sprite.height) y2 = (int)(sprite.height - 1);
            }

            return mix_colors2(mix_colors2(OLIVEC_PIXEL(sprite, x1, y1),
                                           OLIVEC_PIXEL(sprite, x2, y1),
                                           px, w),
                               mix_colors2(OLIVEC_PIXEL(sprite, x1, y2),
                                           OLIVEC_PIXEL(sprite, x2, y2),
                                           px, w),
                               py, h);
        }

        /// <summary>
        /// 同<see cref="olivec_sprite_copy"/>，但使用双线性采样，缩放时平滑。
        /// </summary>
        /// <param name="oc"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="sprite"></param>
        public static void olivec_sprite_copy_bilinear(Olivec_Canvas oc, int x, int y, int w, int h, Olivec_Canvas sprite)
        {
            // TODO: support negative size in olivec_sprite_copy_bilinear()
            if (w <= 0) return;
            if (h <= 0) return;

            Olivec_Normalized_Rect nr = new() { };
            if (!olivec_normalize_rect(x, y, w, h, oc.width, oc.height, &nr)) return;

            for (int y1 = nr.y1; y1 <= nr.y2; ++y1)
            {
                for (int x1 = nr.x1; x1 <= nr.x2; ++x1)
                {
                    var nx = (x1 - nr.ox1) * sprite.width;
                    var ny = (y1 - nr.oy1) * sprite.height;
                    OLIVEC_PIXEL(oc, x1, y1) = olivec_pixel_bilinear(sprite, (int)nx, (int)ny, w, h);
                }
            }
        }
    }
}