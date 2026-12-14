using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CoffeeBrewDesk
{
    internal static class UiCraft
    {
        // Warm Japanese Kissaten / Specialty Coffee Artisan Linen Palette
        internal static readonly Color CanvasColor = Color.FromArgb(243, 236, 224);
        internal static readonly Color SurfaceColor = Color.FromArgb(252, 249, 242);
        internal static readonly Color InkColor = Color.FromArgb(43, 29, 20);
        internal static readonly Color MutedColor = Color.FromArgb(108, 86, 68);
        internal static readonly Color OliveColor = Color.FromArgb(60, 79, 56);
        internal static readonly Color AccentColor = Color.FromArgb(180, 98, 52);
        internal static readonly Color BrassColor = Color.FromArgb(194, 147, 86);
        internal static readonly Color HoverColor = Color.FromArgb(234, 224, 206);
        internal static readonly Color RuleColor = Color.FromArgb(216, 201, 178);
        internal static readonly Color ClockFaceColor = Color.FromArgb(250, 244, 230);

        private sealed class ControlHookState
        {
            public bool Enhanced;
            public bool Hovered;
            public bool Pressed;
        }

        private sealed class SteamAnimState
        {
            public Timer Timer;
            public DateTime Start = DateTime.UtcNow;
            public Control Owner;
        }

        private static readonly ConditionalWeakTable<Control, ControlHookState> HookedControls =
            new ConditionalWeakTable<Control, ControlHookState>();

        private static readonly ConditionalWeakTable<Control, SteamAnimState> SteamStates =
            new ConditionalWeakTable<Control, SteamAnimState>();

        private static PropertyInfo propTitleLine;
        private static PropertyInfo propSnippet;
        private static FieldInfo fldTitleLine;
        private static FieldInfo fldSnippet;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint action, uint parameter, out int value, uint flags);

        public static bool AnimationsEnabled()
        {
            if (SystemInformation.HighContrast) return false;
            int enabled = 1;
            try
            {
                if (SystemParametersInfo(4162U, 0U, out enabled, 0U) && enabled == 0)
                    return false;
            }
            catch { }
            return true;
        }

        public static string FindSerifFont(string fallbackT1, string fallbackT2)
        {
            using (var fonts = new InstalledFontCollection())
            {
                string[] preferred = Localization.IsEnglish
                    ? new[] { "Georgia", "Palatino Linotype", "Noto Serif SC", "Times New Roman" }
                    : new[] { "Noto Serif SC", "Source Han Serif SC", fallbackT1, "SimSun", fallbackT2 };
                foreach (string name in preferred)
                {
                    if (string.IsNullOrEmpty(name)) continue;
                    foreach (FontFamily fam in fonts.Families)
                    {
                        if (string.Equals(fam.Name, name, StringComparison.OrdinalIgnoreCase))
                            return fam.Name;
                    }
                }
            }
            return "Microsoft YaHei UI";
        }

        public static Bitmap MakeArtisanPaper()
        {
            var bmp = new Bitmap(192, 192);
            var rnd = new Random(1729);
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    int grain = rnd.Next(-3, 4);
                    int weave = ((x + y) % 8 == 0) ? 1 : 0;
                    int delta = grain + weave;
                    int r = ClampByte(243 + delta);
                    int g = ClampByte(236 + delta);
                    int b = ClampByte(224 + delta);
                    bmp.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            }
            using (Graphics gr = Graphics.FromImage(bmp))
            {
                gr.SmoothingMode = SmoothingMode.AntiAlias;
                using (var fiberPen = new Pen(Color.FromArgb(14, 138, 108, 72), 1f))
                {
                    for (int k = 0; k < 170; k++)
                    {
                        int x = rnd.Next(192);
                        int y = rnd.Next(192);
                        int dx = rnd.Next(2, 7);
                        int dy = rnd.Next(-1, 2);
                        gr.DrawLine(fiberPen, x, y, x + dx, y + dy);
                    }
                }
            }
            return bmp;
        }

        public static void ApplyRtl(Form form)
        {
            if (form == null) return;
            if (Localization.IsRtl)
            {
                form.RightToLeft = RightToLeft.Yes;
                form.RightToLeftLayout = false;
            }
        }

        public static void PaintFormPaper(object sender, PaintEventArgs e, TextureBrush paperTexture)
        {
            if (SystemInformation.HighContrast || paperTexture == null) return;
            e.Graphics.FillRectangle(paperTexture, e.ClipRectangle);
            var form = sender as Form;
            if (form != null && form.ClientSize.Width > 32 && form.ClientSize.Height > 32)
            {
                using (var pen = new Pen(Color.FromArgb(75, BrassColor), 1f))
                {
                    var r = new Rectangle(8, 8, form.ClientSize.Width - 17, form.ClientSize.Height - 17);
                    if (r.IntersectsWith(e.ClipRectangle))
                        e.Graphics.DrawRectangle(pen, r);
                }
            }
        }

        public static void EnhanceThemeControl(Control control)
        {
            if (control == null) return;
            var btn = control as Button;
            if (btn != null)
            {
                var st = HookedControls.GetOrCreateValue(btn);
                if (!st.Enhanced)
                {
                    st.Enhanced = true;
                    btn.MouseEnter += (s, a) => { st.Hovered = true; btn.Invalidate(); };
                    btn.MouseLeave += (s, a) => { st.Hovered = false; st.Pressed = false; btn.Invalidate(); };
                    btn.MouseDown += (s, a) => { st.Pressed = true; btn.Invalidate(); };
                    btn.MouseUp += (s, a) => { st.Pressed = false; btn.Invalidate(); };
                    btn.GotFocus += (s, a) => btn.Invalidate();
                    btn.LostFocus += (s, a) => btn.Invalidate();
                    btn.EnabledChanged += (s, a) => btn.Invalidate();
                    btn.Paint += PaintButton;
                }
                if (!SystemInformation.HighContrast)
                {
                    btn.FlatAppearance.BorderSize = 0;
                }
                return;
            }

            var gb = control as GroupBox;
            if (gb != null)
            {
                var st = HookedControls.GetOrCreateValue(gb);
                if (!st.Enhanced)
                {
                    st.Enhanced = true;
                    gb.Paint += PaintGroupBox;
                }
            }
        }

        private static void PaintButton(object sender, PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) return;
            var btn = sender as Button;
            if (btn == null || btn.Width < 8 || btn.Height < 8) return;

            var st = HookedControls.GetOrCreateValue(btn);
            bool isPrimary = string.Equals(Convert.ToString(btn.Tag), "primary", StringComparison.Ordinal);
            bool isGuide = string.Equals(btn.Text, Localization.T("冲煮向导"), StringComparison.Ordinal);
            bool enabled = btn.Enabled;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color outerBg = (btn.Parent != null && btn.Parent.BackColor != Color.Transparent)
                ? btn.Parent.BackColor
                : SurfaceColor;
            using (var bgBrush = new SolidBrush(outerBg))
            {
                g.FillRectangle(bgBrush, btn.ClientRectangle);
            }

            var rect = new RectangleF(1f, 1f, btn.Width - 2.5f, btn.Height - 2.5f);
            float radius = 7f;

            Color topColor, bottomColor, borderColor, textColor;
            if (!enabled)
            {
                topColor = Color.FromArgb(245, 240, 231);
                bottomColor = Color.FromArgb(238, 232, 221);
                borderColor = Color.FromArgb(208, 198, 182);
                textColor = Color.FromArgb(148, 134, 118);
            }
            else if (isPrimary)
            {
                topColor = st.Pressed ? Color.FromArgb(44, 60, 41) : (st.Hovered ? Color.FromArgb(74, 96, 68) : Color.FromArgb(65, 86, 60));
                bottomColor = st.Pressed ? Color.FromArgb(35, 48, 32) : (st.Hovered ? Color.FromArgb(56, 75, 51) : OliveColor);
                borderColor = Color.FromArgb(40, 56, 36);
                textColor = Color.White;
            }
            else if (isGuide)
            {
                topColor = st.Pressed ? Color.FromArgb(234, 218, 199) : (st.Hovered ? Color.FromArgb(252, 244, 233) : Color.FromArgb(253, 248, 240));
                bottomColor = st.Pressed ? Color.FromArgb(224, 206, 184) : (st.Hovered ? Color.FromArgb(242, 229, 211) : Color.FromArgb(246, 236, 222));
                borderColor = AccentColor;
                textColor = InkColor;
            }
            else
            {
                topColor = st.Pressed ? HoverColor : (st.Hovered ? Color.FromArgb(255, 253, 249) : SurfaceColor);
                bottomColor = st.Pressed ? Color.FromArgb(221, 209, 190) : (st.Hovered ? Color.FromArgb(241, 233, 218) : Color.FromArgb(244, 237, 225));
                borderColor = st.Hovered ? BrassColor : Color.FromArgb(196, 178, 152);
                textColor = InkColor;
            }

            using (GraphicsPath path = RoundedRect(rect, radius))
            {
                if (enabled)
                {
                    var shadowRect = new RectangleF(rect.X, rect.Y + 1.5f, rect.Width, rect.Height);
                    using (GraphicsPath shadowPath = RoundedRect(shadowRect, radius))
                    using (var shadowBrush = new SolidBrush(Color.FromArgb(26, 43, 29, 20)))
                    {
                        g.FillPath(shadowBrush, shadowPath);
                    }
                }

                using (var fill = new LinearGradientBrush(rect, topColor, bottomColor, LinearGradientMode.Vertical))
                {
                    g.FillPath(fill, path);
                }

                // Subtle top inner sheen
                if (enabled)
                {
                    using (var gloss = new Pen(Color.FromArgb(isPrimary ? 45 : 140, Color.White), 1f))
                    {
                        g.DrawLine(gloss, rect.X + radius, rect.Y + 1f, rect.Right - radius, rect.Y + 1f);
                    }
                }

                float borderWidth = (btn.Focused || isGuide) ? 1.6f : 1f;
                using (var border = new Pen(btn.Focused ? AccentColor : borderColor, borderWidth))
                {
                    g.DrawPath(border, path);
                }
            }

            Rectangle textRect = new Rectangle(4, 2, Math.Max(4, btn.Width - 8), Math.Max(4, btn.Height - 4));
            if (st.Pressed && enabled)
            {
                textRect.Offset(0, 1);
            }
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, textColor, flags);

            if (btn.Focused)
            {
                var focusRect = Rectangle.Inflate(btn.ClientRectangle, -5, -5);
                if (focusRect.Width > 4 && focusRect.Height > 4)
                {
                    ControlPaint.DrawFocusRectangle(g, focusRect, textColor, bottomColor);
                }
            }
        }

        private static void PaintGroupBox(object sender, PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) return;
            var gb = sender as GroupBox;
            if (gb == null || gb.Width < 20 || gb.Height < 20) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = (gb.Parent != null && gb.Parent.BackColor != Color.Transparent)
                ? gb.Parent.BackColor
                : SurfaceColor;
            using (var clearBrush = new SolidBrush(bg))
            {
                g.FillRectangle(clearBrush, gb.ClientRectangle);
            }

            Size textSize = TextRenderer.MeasureText(g, gb.Text ?? "", gb.Font, new Size(gb.Width - 28, 100), TextFormatFlags.SingleLine);
            int topOffset = Math.Max(8, textSize.Height / 2);
            var cardRect = new RectangleF(1f, topOffset, gb.Width - 3f, gb.Height - topOffset - 3f);
            using (GraphicsPath path = RoundedRect(cardRect, 8f))
            using (var cardBrush = new SolidBrush(Color.FromArgb(250, 245, 236)))
            using (var cardBorder = new Pen(RuleColor, 1f))
            {
                g.FillPath(cardBrush, path);
                g.DrawPath(cardBorder, path);
            }

            if (!string.IsNullOrEmpty(gb.Text))
            {
                bool rtl = gb.RightToLeft == RightToLeft.Yes;
                int pillW = Math.Min(gb.Width - 24, textSize.Width + 20);
                int pillX = rtl ? (gb.Width - 12 - pillW) : 12;
                var pillRect = new RectangleF(pillX, 0f, pillW, textSize.Height + 2);
                using (GraphicsPath pillPath = RoundedRect(pillRect, 6f))
                using (var pillBrush = new SolidBrush(SurfaceColor))
                using (var pillBorder = new Pen(Color.FromArgb(140, RuleColor), 1f))
                {
                    g.FillPath(pillBrush, pillPath);
                    g.DrawPath(pillBorder, pillPath);
                }
                int dotX = rtl ? (pillX + pillW - 10) : (pillX + 6);
                using (var dotBrush = new SolidBrush(AccentColor))
                {
                    g.FillEllipse(dotBrush, dotX, (textSize.Height + 2) / 2f - 2.5f, 5f, 5f);
                }
                var tRect = new Rectangle(rtl ? pillX + 4 : pillX + 13, 1, Math.Max(4, pillW - 18), textSize.Height + 1);
                TextRenderer.DrawText(g, gb.Text, gb.Font, tRect, InkColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        public static void PaintJournalHeader(TableLayoutPanel header, PaintEventArgs e, Image artwork, TextureBrush paperTexture)
        {
            if (SystemInformation.HighContrast || header.Width <= 0 || header.Height <= 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = header.ClientRectangle;
            using (var grad = new LinearGradientBrush(
                bounds,
                Color.FromArgb(248, 241, 229),
                Color.FromArgb(241, 231, 214),
                LinearGradientMode.Horizontal))
            {
                g.FillRectangle(grad, bounds);
            }
            if (paperTexture != null)
            {
                g.FillRectangle(paperTexture, e.ClipRectangle);
            }
            // Subtle warm cream glaze overlay
            using (var warmOverlay = new LinearGradientBrush(
                bounds,
                Color.FromArgb(28, 255, 250, 240),
                Color.FromArgb(22, 194, 147, 86),
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(warmOverlay, bounds);
            }

            // Double antique-brass editorial bottom rule with subtle diamond ornament
            int left = header.Padding.Left;
            int right = Math.Max(left + 10, header.Width - header.Padding.Right);
            int y1 = header.Height - 4;
            int y2 = header.Height - 1;
            using (var brassPen = new Pen(BrassColor, 1.5f))
            using (var hairlinePen = new Pen(Color.FromArgb(145, BrassColor), 1f))
            {
                g.DrawLine(brassPen, left, y1, right, y1);
                g.DrawLine(hairlinePen, left, y2, right, y2);
            }
            int midX = (left + right) / 2;
            PointF[] diamond = {
                new PointF(midX, y1 - 3.5f),
                new PointF(midX + 4f, y1),
                new PointF(midX, y1 + 3.5f),
                new PointF(midX - 4f, y1)
            };
            using (var dBrush = new SolidBrush(AccentColor))
            {
                g.FillPolygon(dBrush, diamond);
            }

            if (artwork != null)
            {
                int[] colWidths = header.GetColumnWidths();
                if (colWidths != null && colWidths.Length >= 2 && colWidths[1] > 20)
                {
                    int artX = (header.RightToLeft == RightToLeft.Yes)
                        ? header.Padding.Left
                        : (header.Padding.Left + colWidths[0]);
                    var artBox = new Rectangle(
                        artX,
                        header.Padding.Top,
                        colWidths[1],
                        Math.Max(20, header.Height - header.Padding.Vertical));

                    float scale = Math.Min((float)artBox.Width / artwork.Width, (float)artBox.Height / artwork.Height);
                    int drawW = Math.Max(8, (int)(artwork.Width * scale));
                    int drawH = Math.Max(8, (int)(artwork.Height * scale));
                    int drawX = artBox.Left + (artBox.Width - drawW) / 2;
                    int drawY = artBox.Top + (artBox.Height - drawH) / 2;

                    // Soft warm halo behind artwork
                    var haloRect = new Rectangle(drawX - 10, drawY - 4, drawW + 20, drawH + 8);
                    using (var haloPath = new GraphicsPath())
                    {
                        haloPath.AddEllipse(haloRect);
                        using (var pgb = new PathGradientBrush(haloPath))
                        {
                            pgb.CenterColor = Color.FromArgb(72, 255, 251, 243);
                            pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 251, 243) };
                            g.FillPath(pgb, haloPath);
                        }
                    }

                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(artwork, drawX, drawY, drawW, drawH);

                    // Subtle rising coffee steam wisps above kettle/dripper artwork
                    if (AnimationsEnabled())
                    {
                        EnsureSteamAnimation(header, artBox);
                        var anim = SteamStates.GetOrCreateValue(header);
                        double t = (DateTime.UtcNow - anim.Start).TotalSeconds;
                        DrawCoffeeSteam(g, new Rectangle(drawX, drawY, drawW, drawH), t);
                    }
                }
            }
        }

        private static void DrawCoffeeSteam(Graphics g, Rectangle imgRect, double t)
        {
            float baseY = imgRect.Top + imgRect.Height * 0.58f;
            float topSpan = Math.Max(16f, imgRect.Height * 0.28f);
            float[] xFactors = { 0.47f, 0.51f, 0.55f };
            double[] phases = { 0.0, 1.4, 2.7 };
            for (int w = 0; w < 3; w++)
            {
                float bx = imgRect.Left + imgRect.Width * xFactors[w];
                double ph = t * 1.65 + phases[w];
                float sway1 = (float)Math.Sin(ph) * 4.0f;
                float sway2 = (float)Math.Cos(ph * 0.85) * 4.5f;
                int alpha = (int)(38 + 20 * (0.5 + 0.5 * Math.Sin(ph * 0.7)));
                using (var pen = new Pen(Color.FromArgb(alpha, 138, 102, 72), 1.6f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawBezier(
                        pen,
                        new PointF(bx, baseY),
                        new PointF(bx + sway1, baseY - topSpan * 0.35f),
                        new PointF(bx - sway2, baseY - topSpan * 0.70f),
                        new PointF(bx + sway1 * 0.6f, baseY - topSpan));
                }
            }
        }

        private static void EnsureSteamAnimation(Control header, Rectangle invalidateArea)
        {
            SteamAnimState anim;
            if (SteamStates.TryGetValue(header, out anim) && anim.Timer != null) return;

            anim = SteamStates.GetOrCreateValue(header);
            anim.Owner = header;
            anim.Timer = new Timer { Interval = 50 };
            anim.Timer.Tick += (s, a) =>
            {
                if (header.IsDisposed || !header.IsHandleCreated)
                {
                    anim.Timer.Stop();
                    return;
                }
                if (!header.Visible || !AnimationsEnabled()) return;
                Form f = header.FindForm();
                if (f != null && f.WindowState == FormWindowState.Minimized) return;

                int[] colWidths = (header is TableLayoutPanel) ? ((TableLayoutPanel)header).GetColumnWidths() : null;
                if (colWidths != null && colWidths.Length >= 2)
                {
                    int artX = (header.RightToLeft == RightToLeft.Yes)
                        ? header.Padding.Left
                        : (header.Padding.Left + colWidths[0]);
                    var steamBox = new Rectangle(
                        artX,
                        header.Padding.Top,
                        colWidths[1],
                        Math.Max(20, header.Height - header.Padding.Vertical));
                    header.Invalidate(steamBox);
                }
                else
                {
                    header.Invalidate(invalidateArea);
                }
            };
            header.Disposed += (s, a) =>
            {
                if (anim.Timer != null)
                {
                    anim.Timer.Stop();
                    anim.Timer.Dispose();
                    anim.Timer = null;
                }
            };
            anim.Timer.Start();
        }

        public static void PaintJournalHeading(Label heading, PaintEventArgs e)
        {
            if (heading == null || heading.Width <= 0 || heading.Height <= 0) return;
            if (SystemInformation.HighContrast)
            {
                using (var pen = new Pen(SystemColors.WindowText, 1f))
                {
                    e.Graphics.DrawLine(pen, heading.Padding.Left, heading.Height - 2,
                        Math.Max(heading.Padding.Left, heading.Width - heading.Padding.Right), heading.Height - 2);
                }
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int left = heading.Padding.Left;
            int right = Math.Max(left + 12, heading.Width - heading.Padding.Right);
            int y = heading.Height - 3;

            using (var penBrush = new LinearGradientBrush(
                new Rectangle(left, y - 1, Math.Max(20, right - left), 3),
                BrassColor,
                Color.FromArgb(40, RuleColor),
                LinearGradientMode.Horizontal))
            using (var linePen = new Pen(penBrush, 1.5f))
            {
                g.DrawLine(linePen, left, y, right, y);
            }

            bool rtl = heading.RightToLeft == RightToLeft.Yes;
            int dotX = rtl ? (right - 18) : left;
            using (var pill = RoundedRect(new RectangleF(dotX, y - 2.5f, 18f, 4f), 2f))
            using (var pillBrush = new SolidBrush(AccentColor))
            {
                g.FillPath(pillBrush, pill);
            }
        }

        public static void DrawJournalTab(TabControl tabs, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= tabs.TabPages.Count) return;

            bool selected = e.Index == tabs.SelectedIndex;
            bool highContrast = SystemInformation.HighContrast;
            Color bgCanvas = highContrast ? SystemColors.Control : CanvasColor;
            Color activeBg = highContrast ? SystemColors.Window : SurfaceColor;
            Color inactiveBg = highContrast ? SystemColors.Control : Color.FromArgb(236, 227, 211);
            Color fg = highContrast ? SystemColors.ControlText : InkColor;
            Color accent = highContrast ? SystemColors.Highlight : AccentColor;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle outer = e.Bounds;
            using (var clearBrush = new SolidBrush(bgCanvas))
            {
                g.FillRectangle(clearBrush, outer);
            }

            RectangleF tabRect = selected
                ? new RectangleF(outer.Left + 2f, outer.Top + 1f, outer.Width - 4f, outer.Height - 1f)
                : new RectangleF(outer.Left + 2f, outer.Top + 5f, outer.Width - 4f, outer.Height - 5f);

            using (GraphicsPath tabPath = TopRoundedRect(tabRect, 7f))
            using (var fillBrush = new SolidBrush(selected ? activeBg : inactiveBg))
            {
                g.FillPath(fillBrush, tabPath);
                using (var borderPen = new Pen(highContrast ? SystemColors.ControlText : (selected ? BrassColor : RuleColor), 1f))
                {
                    g.DrawPath(borderPen, tabPath);
                }
            }

            if (selected)
            {
                using (GraphicsPath barPath = RoundedRect(new RectangleF(tabRect.X + 8f, tabRect.Y + 2f, Math.Max(12f, tabRect.Width - 16f), 3f), 1.5f))
                using (var barBrush = new SolidBrush(accent))
                {
                    g.FillPath(barBrush, barPath);
                }
            }

            string text = tabs.TabPages[e.Index].Text;
            Color textColor = highContrast ? fg : (selected ? InkColor : MutedColor);
            using (var tabFont = new Font(tabs.Font, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                var textBounds = new Rectangle((int)tabRect.X + 2, (int)tabRect.Y + (selected ? 3 : 1), Math.Max(4, (int)tabRect.Width - 4), Math.Max(4, (int)tabRect.Height - 4));
                TextRenderer.DrawText(g, text, tabFont, textBounds, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            if (tabs.Focused && selected)
            {
                var focusRect = Rectangle.Inflate(Rectangle.Round(tabRect), -5, -5);
                if (focusRect.Width > 4 && focusRect.Height > 4)
                {
                    ControlPaint.DrawFocusRectangle(g, focusRect, fg, activeBg);
                }
            }
        }

        public static void PaintBrewClock(Control clock, PaintEventArgs e, double seconds)
        {
            if (clock == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int size = Math.Min(clock.Width, clock.Height) - 32;
            if (size <= 24) return;

            var faceRect = new RectangleF((clock.Width - size) / 2f, (clock.Height - size) / 2f, size, size);
            bool hc = SystemInformation.HighContrast;
            Color faceColor = hc ? SystemColors.Window : ClockFaceColor;
            Color ink = hc ? SystemColors.WindowText : InkColor;
            Color accent = hc ? SystemColors.Highlight : AccentColor;
            Color brass = hc ? SystemColors.WindowText : BrassColor;

            float cx = faceRect.Left + faceRect.Width / 2f;
            float cy = faceRect.Top + faceRect.Height / 2f;

            // Soft ambient drop shadow & brushed brass bezel
            if (!hc)
            {
                var shadowRect = new RectangleF(faceRect.X - 5f, faceRect.Y - 2f, faceRect.Width + 12f, faceRect.Height + 12f);
                using (var sp = new GraphicsPath())
                {
                    sp.AddEllipse(shadowRect);
                    using (var pgb = new PathGradientBrush(sp))
                    {
                        pgb.CenterColor = Color.FromArgb(42, 43, 29, 20);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 43, 29, 20) };
                        g.FillPath(pgb, sp);
                    }
                }

                var bezelRect = new RectangleF(faceRect.X - 6f, faceRect.Y - 6f, faceRect.Width + 12f, faceRect.Height + 12f);
                using (var bezelBrush = new LinearGradientBrush(
                    bezelRect,
                    Color.FromArgb(218, 180, 122),
                    Color.FromArgb(148, 108, 60),
                    LinearGradientMode.ForwardDiagonal))
                {
                    g.FillEllipse(bezelBrush, bezelRect);
                }
                using (var bezelEdge = new Pen(Color.FromArgb(115, 82, 42), 1.5f))
                {
                    g.DrawEllipse(bezelEdge, bezelRect);
                }
            }

            // Radial warm porcelain dial face
            if (hc)
            {
                using (var b = new SolidBrush(faceColor)) g.FillEllipse(b, faceRect);
                using (var p = new Pen(ink, 2f)) g.DrawEllipse(p, faceRect);
            }
            else
            {
                using (var fp = new GraphicsPath())
                {
                    fp.AddEllipse(faceRect);
                    using (var pgb = new PathGradientBrush(fp))
                    {
                        pgb.CenterColor = Color.FromArgb(255, 253, 248);
                        pgb.SurroundColors = new[] { Color.FromArgb(242, 232, 212) };
                        g.FillPath(pgb, fp);
                    }
                }
                using (var rim = new Pen(brass, 2f)) g.DrawEllipse(rim, faceRect);

                // Inner chapter track
                var trackRect = RectangleF.Inflate(faceRect, -size * 0.11f, -size * 0.11f);
                using (var trackPen = new Pen(Color.FromArgb(80, brass), 1f))
                {
                    g.DrawEllipse(trackPen, trackRect);
                }
            }

            // Extraction progress arc up to 10 minutes (600s) with soft halo + round cap
            float progressSweep = (float)(Math.Max(0.0, Math.Min(1.0, seconds / 600.0)) * 360.0);
            if (progressSweep > 0.2f)
            {
                var arcRect = RectangleF.Inflate(faceRect, -3f, -3f);
                if (!hc)
                {
                    using (var glowPen = new Pen(Color.FromArgb(48, accent), 10f))
                    {
                        glowPen.StartCap = LineCap.Round;
                        glowPen.EndCap = LineCap.Round;
                        g.DrawArc(glowPen, arcRect, -90f, progressSweep);
                    }
                }
                using (var arcPen = new Pen(accent, 5.5f))
                {
                    arcPen.StartCap = LineCap.Round;
                    arcPen.EndCap = LineCap.Round;
                    g.DrawArc(arcPen, arcRect, -90f, progressSweep);
                }
            }

            // 60 crisp ticks + 4 major numerals (60, 15, 30, 45)
            for (int i = 0; i < 60; i++)
            {
                bool major = (i % 5 == 0);
                double ang = i * Math.PI / 30.0;
                float rInner = size * (major ? 0.415f : 0.45f);
                float rOuter = size * 0.478f;
                var p1 = new PointF(cx + (float)Math.Sin(ang) * rInner, cy - (float)Math.Cos(ang) * rInner);
                var p2 = new PointF(cx + (float)Math.Sin(ang) * rOuter, cy - (float)Math.Cos(ang) * rOuter);
                using (var tickPen = new Pen(major ? ink : Color.FromArgb(hc ? 255 : 150, ink), major ? 2f : 1f))
                {
                    g.DrawLine(tickPen, p1, p2);
                }
            }

            if (size >= 140)
            {
                string[] labels = { "60", "15", "30", "45" };
                int[] pos = { 0, 15, 30, 45 };
                using (var numFont = new Font("Georgia", Math.Max(8.5f, size * 0.048f), FontStyle.Bold))
                using (var numBrush = new SolidBrush(hc ? ink : MutedColor))
                {
                    float rNum = size * 0.34f;
                    for (int k = 0; k < 4; k++)
                    {
                        double ang = pos[k] * Math.PI / 30.0;
                        float nx = cx + (float)Math.Sin(ang) * rNum;
                        float ny = cy - (float)Math.Cos(ang) * rNum;
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(labels[k], numFont, numBrush, new PointF(nx, ny), sf);
                    }
                }
            }

            // Soft animated second-pulse ring around pivot while timer runs
            if (!hc && seconds > 0.01 && AnimationsEnabled())
            {
                float frac = (float)(seconds % 1.0);
                float rippleR = 6f + frac * 14f;
                int alpha = Math.Max(0, (int)(90f * (1f - frac)));
                using (var ripplePen = new Pen(Color.FromArgb(alpha, accent), 1.6f))
                {
                    g.DrawEllipse(ripplePen, cx - rippleR, cy - rippleR, rippleR * 2f, rippleR * 2f);
                }
            }

            // Sculpted barista sweep needle with counterweight tail
            double secAng = (seconds % 60.0) * Math.PI / 30.0;
            float sin = (float)Math.Sin(secAng);
            float cos = (float)Math.Cos(secAng);
            float rTip = size * 0.385f;
            float rTail = size * 0.095f;
            var tipPt = new PointF(cx + sin * rTip, cy - cos * rTip);
            var tailPt = new PointF(cx - sin * rTail, cy + cos * rTail);
            var side1 = new PointF(cx + cos * 3.2f, cy + sin * 3.2f);
            var side2 = new PointF(cx - cos * 3.2f, cy - sin * 3.2f);

            using (var needleBrush = new SolidBrush(accent))
            {
                g.FillPolygon(needleBrush, new[] { tipPt, side1, tailPt, side2 });
            }
            using (var capOuter = new SolidBrush(hc ? ink : brass))
            using (var capInner = new SolidBrush(SurfaceColor))
            {
                g.FillEllipse(capOuter, cx - 6f, cy - 6f, 12f, 12f);
                g.FillEllipse(capInner, cx - 2.5f, cy - 2.5f, 5f, 5f);
            }
        }

        public static void DrawTimelineItem(ListBox timeline, DrawItemEventArgs e, int activeIndex, bool finished)
        {
            if (timeline == null || e.Index < 0 || e.Index >= timeline.Items.Count) return;

            bool active = e.Index == activeIndex && !finished;
            bool past = (e.Index < activeIndex) || finished;
            bool selected = (e.State & DrawItemState.Selected) != DrawItemState.None;
            bool hc = SystemInformation.HighContrast;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color baseBg = hc ? SystemColors.Window : SurfaceColor;
            using (var clearBrush = new SolidBrush(baseBg))
            {
                g.FillRectangle(clearBrush, e.Bounds);
            }

            Color cardBg = hc
                ? (selected ? SystemColors.Highlight : SystemColors.Window)
                : (active ? Color.FromArgb(247, 237, 222) : (selected ? HoverColor : (past ? Color.FromArgb(249, 245, 238) : SurfaceColor)));
            Color fg = hc
                ? (selected ? SystemColors.HighlightText : SystemColors.WindowText)
                : ((active || selected) ? InkColor : (past ? Color.FromArgb(135, 118, 99) : MutedColor));

            RectangleF cardRect = new RectangleF(e.Bounds.Left + 3f, e.Bounds.Top + 2f, Math.Max(8f, e.Bounds.Width - 6f), Math.Max(8f, e.Bounds.Height - 4f));
            using (GraphicsPath cp = RoundedRect(cardRect, 6f))
            using (var cb = new SolidBrush(cardBg))
            {
                g.FillPath(cb, cp);
                if (active && !hc)
                {
                    using (var border = new Pen(Color.FromArgb(140, BrassColor), 1f))
                    {
                        g.DrawPath(border, cp);
                    }
                }
            }

            if (active && !hc)
            {
                using (GraphicsPath bar = RoundedRect(new RectangleF(cardRect.Left + 2f, cardRect.Top + 5f, 4f, Math.Max(6f, cardRect.Height - 10f)), 2f))
                using (var accentBrush = new SolidBrush(AccentColor))
                {
                    g.FillPath(accentBrush, bar);
                }
            }

            string text = Convert.ToString(timeline.Items[e.Index]) ?? "";
            if (past && !active && !hc)
            {
                text = "✓ " + text;
            }

            using (var brush = new SolidBrush(fg))
            using (var boldFont = new Font(timeline.Font, FontStyle.Bold))
            {
                var tr = new RectangleF(cardRect.Left + 12f, cardRect.Top + 4f, Math.Max(10f, cardRect.Width - 18f), Math.Max(8f, cardRect.Height - 6f));
                g.DrawString(text, active ? boldFont : timeline.Font, brush, tr);
            }

            if (!hc && !active)
            {
                using (var sep = new Pen(Color.FromArgb(120, RuleColor), 1f))
                {
                    g.DrawLine(sep, e.Bounds.Left + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
                }
            }

            if ((e.State & DrawItemState.Focus) != DrawItemState.None)
            {
                e.DrawFocusRectangle();
            }
        }

        public static void DrawArticleItem(ListBox directory, DrawItemEventArgs e)
        {
            if (directory == null || e.Index < 0 || e.Index >= directory.Items.Count) return;
            object item = directory.Items[e.Index];
            if (item == null) return;

            string titleLine = GetMemberString(item, "TitleLine", ref propTitleLine, ref fldTitleLine);
            string snippet = GetMemberString(item, "Snippet", ref propSnippet, ref fldSnippet);

            bool selected = (e.State & DrawItemState.Selected) != DrawItemState.None;
            bool hc = SystemInformation.HighContrast;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color bg = selected
                ? (hc ? SystemColors.Highlight : Color.FromArgb(238, 227, 209))
                : directory.BackColor;
            Color fgTitle = (selected && hc) ? SystemColors.HighlightText : (hc ? SystemColors.WindowText : InkColor);
            Color fgSub = (selected && hc) ? SystemColors.HighlightText : (hc ? SystemColors.WindowText : MutedColor);

            using (var clearBrush = new SolidBrush(directory.BackColor))
            {
                g.FillRectangle(clearBrush, e.Bounds);
            }

            RectangleF cardRect = new RectangleF(e.Bounds.Left + 2f, e.Bounds.Top + 2f, Math.Max(10f, e.Bounds.Width - 5f), Math.Max(10f, e.Bounds.Height - 4f));
            using (GraphicsPath cp = RoundedRect(cardRect, 6f))
            using (var b = new SolidBrush(bg))
            {
                g.FillPath(b, cp);
                if (selected && !hc)
                {
                    using (var border = new Pen(Color.FromArgb(145, BrassColor), 1f))
                    {
                        g.DrawPath(border, cp);
                    }
                    using (GraphicsPath bar = RoundedRect(new RectangleF(cardRect.Left + 2f, cardRect.Top + 8f, 3.5f, Math.Max(8f, cardRect.Height - 16f)), 1.5f))
                    using (var barBrush = new SolidBrush(AccentColor))
                    {
                        g.FillPath(barBrush, bar);
                    }
                }
            }

            var titleRect = new Rectangle(e.Bounds.Left + 12, e.Bounds.Top + 7, Math.Max(10, e.Bounds.Width - 22), 22);
            var subRect = new Rectangle(e.Bounds.Left + 12, e.Bounds.Top + 31, Math.Max(10, e.Bounds.Width - 22), Math.Max(8, e.Bounds.Height - 35));

            using (var titleFont = new Font(directory.Font, selected ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(g, titleLine ?? "", titleFont, titleRect, fgTitle,
                    TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            if (!string.IsNullOrEmpty(snippet))
            {
                using (var subFont = new Font(directory.Font.FontFamily, Math.Max(8f, directory.Font.Size - 1f)))
                {
                    TextRenderer.DrawText(g, snippet, subFont, subRect, fgSub,
                        TextFormatFlags.EndEllipsis | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                }
            }

            if (!selected && !hc)
            {
                using (var pen = new Pen(Color.FromArgb(130, RuleColor), 1f))
                {
                    g.DrawLine(pen, e.Bounds.Left + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
                }
            }

            if ((e.State & DrawItemState.Focus) != DrawItemState.None)
            {
                e.DrawFocusRectangle();
            }
        }

        public static void PaintPageTurnOverlay(Control overlay, PaintEventArgs e, Image previousPage, bool closing, DateTime started, int durationMs)
        {
            if (overlay == null || overlay.Width <= 0 || overlay.Height <= 0) return;

            float raw = Math.Max(0f, Math.Min(1f, (float)(DateTime.UtcNow - started).TotalMilliseconds / Math.Max(1f, durationMs)));
            // Smooth cubic ease-out
            float eased = 1f - (1f - raw) * (1f - raw) * (1f - raw);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float w = overlay.Width;
            float h = overlay.Height;

            if (!closing)
            {
                float x = w * (1f - eased);
                float curl = Math.Min(56f, w * 0.08f) * (float)Math.Sin(eased * Math.PI);
                using (var gp = new GraphicsPath())
                {
                    gp.AddPolygon(new[]
                    {
                        new PointF(0f, 0f),
                        new PointF(x, 0f),
                        new PointF(Math.Max(0f, x - curl), h * 0.5f),
                        new PointF(x, h),
                        new PointF(0f, h)
                    });
                    g.SetClip(gp);
                    if (previousPage == null)
                    {
                        using (var sb = new SolidBrush(SurfaceColor)) g.FillPath(sb, gp);
                    }
                    else
                    {
                        g.DrawImage(previousPage, new Rectangle(0, 0, overlay.Width, overlay.Height));
                    }
                    g.ResetClip();
                }

                // Soft spine shadow & warm curl highlight
                float crease = Math.Max(8f, Math.Min(28f, w * 0.03f));
                var shadowRect = new RectangleF(Math.Max(0f, x - curl * 0.35f), 0f, crease, h);
                using (var shadow = new LinearGradientBrush(
                    shadowRect,
                    Color.FromArgb((int)(55 * (1f - raw)), 43, 29, 20),
                    Color.FromArgb(0, 43, 29, 20),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(shadow, shadowRect);
                }
            }
            else
            {
                float alpha = 1f - eased;
                int veil = (int)(alpha * 38f);
                if (veil > 0)
                {
                    using (var vb = new SolidBrush(Color.FromArgb(veil, 43, 29, 20)))
                    {
                        g.FillRectangle(vb, overlay.ClientRectangle);
                    }
                }
            }
        }

        private static string GetMemberString(object obj, string name, ref PropertyInfo cachedProp, ref FieldInfo cachedField)
        {
            Type t = obj.GetType();
            if (cachedProp == null && cachedField == null)
            {
                cachedProp = t.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (cachedProp == null)
                    cachedField = t.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }
            if (cachedProp != null) return Convert.ToString(cachedProp.GetValue(obj, null));
            if (cachedField != null) return Convert.ToString(cachedField.GetValue(obj));
            return "";
        }

        private static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180f, 90f);
            p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath TopRoundedRect(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0.5f)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddLine(r.X, r.Bottom, r.X, r.Y + d * 0.5f);
            p.AddArc(r.X, r.Y, d, d, 180f, 90f);
            p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            p.AddLine(r.Right, r.Y + d * 0.5f, r.Right, r.Bottom);
            p.CloseFigure();
            return p;
        }

        private static int ClampByte(int v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return v;
        }
    }
}
