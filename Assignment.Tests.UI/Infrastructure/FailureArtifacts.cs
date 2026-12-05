using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using FlaUI.Core.AutomationElements;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Kad UI test padne: snimak prozora (PNG) i tekstualni ispis UI stabla, priloženi rezultatu testa
    /// preko <see cref="TestContext.AddResultFile"/>, da bi se pad mogao analizirati bez ponovnog pokretanja.
    /// </summary>
    internal static class FailureArtifacts
    {
        private const int MaxDepth = 25;

        public static void Save(TestContext testContext, Window window)
        {
            string directory = testContext.TestResultsDirectory ?? testContext.TestRunResultsDirectory ?? Path.GetTempPath();
            Directory.CreateDirectory(directory);
            string baseName = $"{testContext.TestName}_{DateTime.Now:yyyyMMdd_HHmmss}";

            // PrintWindow: slika sadržaja prozora i kad ga drugi prozor prekriva.
            TrySave(testContext, Path.Combine(directory, baseName + ".png"), path =>
            {
                using (Bitmap bitmap = WindowCapture.Capture(window.Properties.NativeWindowHandle.Value, out _))
                {
                    bitmap.Save(path, ImageFormat.Png);
                }
            });

            TrySave(testContext, Path.Combine(directory, baseName + "_uitree.txt"), path =>
                File.WriteAllText(path, DumpTree(window), Encoding.UTF8));
        }

        public static string DumpTree(AutomationElement root)
        {
            var builder = new StringBuilder();
            Append(builder, root, 0);
            return builder.ToString();
        }

        private static void TrySave(TestContext testContext, string path, Action<string> save)
        {
            try
            {
                save(path);
                testContext.AddResultFile(path);
            }
            catch (Exception ex)
            {
                // Prilog je pomoć pri analizi; ne sme da sakrije pravi razlog pada testa.
                testContext.WriteLine($"Prilog '{Path.GetFileName(path)}' nije sačuvan: {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void Append(StringBuilder builder, AutomationElement element, int depth)
        {
            builder.Append(' ', depth * 2);
            try
            {
                builder.Append(element.ControlType)
                    .Append(" id='").Append(element.Properties.AutomationId.ValueOrDefault)
                    .Append("' name='").Append(element.Properties.Name.ValueOrDefault)
                    .Append("' enabled=").Append(element.Properties.IsEnabled.ValueOrDefault)
                    .Append(" rect=").Append(element.Properties.BoundingRectangle.ValueOrDefault)
                    .AppendLine();
            }
            catch (Exception ex)
            {
                builder.AppendLine($"<nedostupno: {ex.GetType().Name}>");
                return;
            }

            if (depth >= MaxDepth)
            {
                return;
            }

            foreach (AutomationElement child in element.FindAllChildren().ToArray())
            {
                Append(builder, child, depth + 1);
            }
        }
    }
}
