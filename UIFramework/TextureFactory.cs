using UnityEngine;

namespace UIFramework
{
    /// <summary>
    /// 运行时纹理生成工具
    /// </summary>
    public static class TextureFactory
    {
        
        public static Texture2D CreateSolid(Color color)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixel(0, 0, color);
            tex.Apply();
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return tex;
        }

        /// <summary>
        /// 生成圆角矩形纹理
        /// </summary>
        /// <param name="width">纹理宽度</param>
        /// <param name="height">纹理高度</param>
        /// <param name="radius">圆角半径（px）</param>
        /// <param name="bgColor">背景填充色</param>
        /// <param name="borderColor">描边色；为 null 时与背景色一致</param>
        /// <param name="borderWidth">描边宽度（px），0 表示无描边</param>
        public static Texture2D CreateRounded(int width, int height, int radius, Color bgColor, Color? borderColor = null, int borderWidth = 0)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color borderCol = borderColor ?? bgColor;
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isEdgeBorder = borderWidth > 0 && (x < borderWidth || x >= width - borderWidth || y < borderWidth || y >= height - borderWidth);

                    float dx = 0, dy = 0;
                    if (x < radius) dx = radius - x;
                    else if (x >= width - radius) dx = x - (width - radius - 1);

                    if (y < radius) dy = radius - y;
                    else if (y >= height - radius) dy = y - (height - radius - 1);

                    if (dx > 0 && dy > 0)
                    {
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);

                        if (dist > radius)
                        {
                            float alpha = Mathf.Clamp01(1.0f - (dist - radius));
                            pixels[y * width + x] = new Color(borderCol.r, borderCol.g, borderCol.b, borderCol.a * alpha);
                            continue;
                        }

                        if (borderWidth > 0 && dist >= radius - borderWidth)
                        {
                            pixels[y * width + x] = borderCol;
                            continue;
                        }
                    }

                    pixels[y * width + x] = isEdgeBorder ? borderCol : bgColor;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return tex;
        }

        /// <summary>生成 size×size 矩形纹理：外圈 borderCol，内部（留出 padding 边距）fillCol。</summary>
        public static Texture2D CreateBordered(int size, Color borderCol, Color fillCol, int padding)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isInner = x >= padding && x < size - padding && y >= padding && y < size - padding;
                    pixels[y * size + x] = isInner ? fillCol : borderCol;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return tex;
        }
    }
}
