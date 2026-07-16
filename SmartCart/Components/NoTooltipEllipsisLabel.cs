using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SmartCart.Components
{
    // label with multiline ellipsis without default tooltip popup
    public class NoTooltipEllipsisLabel : Label
    {
        private int maxLines = 2; // maximum number of visible text lines

        public int MaxLines
        {
            get => maxLines;
            set
            {
                maxLines = Math.Max(1, value);
                Invalidate();
            }
        }

        // initialize label settings
        public NoTooltipEllipsisLabel()
        {
            AutoSize = false;
            AutoEllipsis = false;
            UseCompatibleTextRendering = false;
        }

        // custom paint label text with multiline ellipsis
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);

            if (string.IsNullOrWhiteSpace(Text) || Width <= 0 || Height <= 0)
                return;

            int lineHeight = TextRenderer.MeasureText("Ag", Font).Height;
            int maxLinesByHeight = Math.Max(1, ClientSize.Height / lineHeight);
            int visibleLinesCount = Math.Min(MaxLines, maxLinesByHeight);

            // get visible text lines
            List<string> visibleLines = GetVisibleLines(visibleLinesCount);

            // draw each visible line
            int y = 0;
            foreach (string line in visibleLines)
            {
                Rectangle lineRectangle = new Rectangle(0, y, ClientSize.Width, lineHeight);

                // draw current line text
                TextRenderer.DrawText(e.Graphics, line, Font, lineRectangle, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter 
                    | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

                // move to next line position
                y += lineHeight;
            }
        }

        // get visible text lines with ellipsis if text does not fit
        private List<string> GetVisibleLines(int maxLines)
        {
            List<string> result = new List<string>();

            // remove new lines from text
            string cleanText = Text.Replace("\r", " ").Replace("\n", " ") .Trim();

            // split text into words
            string[] words = cleanText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            int wordIndex = 0;
            bool isTextOverflowing = false;

            // go through all words while visible lines are not filled
            while (wordIndex < words.Length && result.Count < maxLines)
            {
                string currentLine = string.Empty;

                // build current line word by word
                while (wordIndex < words.Length)
                {
                    string candidateLine = string.IsNullOrEmpty(currentLine)
                        ? words[wordIndex] : currentLine + " " + words[wordIndex];

                    // add word to current line if it still fits
                    if (TextFits(candidateLine))
                    {
                        currentLine = candidateLine;
                        wordIndex++;
                    }
                    else
                    {
                        // trim very long single word
                        if (string.IsNullOrEmpty(currentLine))
                        {
                            currentLine = TrimTextToFit(words[wordIndex], false);
                            wordIndex++;
                        }
                        break;
                    }
                }

                // add current line to result
                if (!string.IsNullOrWhiteSpace(currentLine))
                    result.Add(currentLine);
                else break;
            }

            // check if full text does not fit into visible lines
            if (wordIndex < words.Length)
                isTextOverflowing = true;

            // add ellipsis to last visible line if text is overflowing
            if (isTextOverflowing && result.Count > 0)
            {
                int lastLineIndex = result.Count - 1;
                result[lastLineIndex] = TrimTextToFit(result[lastLineIndex], true);
            }

            return result;
        }

        // check if text fits into label width
        private bool TextFits(string text)
        {
            if (ClientSize.Width <= 0)
                return false;

            // measure text width without extra padding
            int textWidth = TextRenderer.MeasureText(text, Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;

            // return true if text fits inside label width
            return textWidth <= ClientSize.Width;
        }

        // trim text until it fits
        private string TrimTextToFit(string text, bool addEllipsis)
        {
            string ellipsis = addEllipsis ? "..." : string.Empty;

            // symbols that should be removed before ellipsis
            char[] symbolsBeforeEllipsis = new[] { ',', '.', '!', '?', ':', ';' };

            // remove extra spaces before trimming
            string trimmedText = text.Trim();

            // remove characters until text fits
            while (trimmedText.Length > 0)
            {
                // remove punctuation before ellipsis
                string candidateBaseText = addEllipsis
                    ? trimmedText.TrimEnd(symbolsBeforeEllipsis).TrimEnd() : trimmedText;

                string candidateText = candidateBaseText + ellipsis;

                if (TextFits(candidateText))
                    return candidateText;

                trimmedText = trimmedText.Substring(0, trimmedText.Length - 1).TrimEnd();
            }

            // return ellipsis if it fits
            return TextFits("...") ? "..." : string.Empty;
        }

        // repaint label after text changed
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        // repaint label after font changed
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        // repaint label after size changed
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            Invalidate();
        }
    }
}
