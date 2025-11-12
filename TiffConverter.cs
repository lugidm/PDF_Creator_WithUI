using ImageMagick; // Für Bildmanipulation (TIFFs zusammenführen, in PDF konvertieren)
using PdfSharp.Drawing; // Für das Zeichnen von Text und Bildern in PDFs
using PdfSharp.Fonts; // Für GlobalFontSettings und IFontResolver
using PdfSharp.Pdf; // Für PDF-Manipulation (durchsuchbares PDF)
using PdfSharp.Pdf.IO; // Für das Öffnen und Speichern von PDFs mit PdfSharp
using System;
using System.Drawing; // Wichtig: Fügen Sie dies hinzu und stellen Sie sicher, dass System.Drawing.Common installiert ist
using System.IO;
using System.Linq;
using Tesseract;     // Für OCR

namespace AdobeAutomationWithUI
{
    public enum OCRMode
    {
        Tesseract,
        Adobe,
        None
    }
    // Benutzerdefinierter Font Resolver für PdfSharp

    public class CustomFontResolver : IFontResolver
    {
        // Pfad zum Fonts-Ordner relativ zum Anwendungsverzeichnis
        private static readonly string FontsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts");

        // Korrektur: Der Rückgabetyp muss FontResolverInfo sein
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // Normalisieren des Familiennamens, um Groß-/Kleinschreibung zu ignorieren
            string lowerFamilyName = familyName.ToLowerInvariant();

            // Hier können Sie Logik hinzufügen, um verschiedene Schriftarten basierend auf Stil zu wählen
            // Für dieses Beispiel verwenden wir einfach Arial
            if (lowerFamilyName.Equals("arial"))
            {
                // Geben Sie den Namen der Schriftart zurück, die geladen werden soll
                // Dies ist ein interner Name, der dann von GetFont(string faceName) verwendet wird
                // Korrektur: FontResolverInfo statt FontResolverResult
                return new FontResolverInfo("Arial", isBold, isItalic);
            }
            // Fallback für andere Schriftarten oder wenn Arial nicht gefunden wird
            return null; // PdfSharp wird dann versuchen, eine Standard-Schriftart zu verwenden
        }

        public byte[] GetFont(string faceName)
        {
            if (faceName.Equals("Arial"))
            {
                string fontPath = Path.Combine(FontsDirectory, "arial.ttf");
                if (File.Exists(fontPath))
                {
                    return File.ReadAllBytes(fontPath);
                }
            }
            return null;
        }
    }

    class Algorithm
    {
        private uint DPI = 400;
        private bool DPI_change = false;
        private uint compressionRate = 75; // Standard-Kompressionsrate für JPEG
        private string compressionAlg = "JPEG"; // Standard-Komprimierungsalgorithmus
        private string overwriteMethod = "pass"; // Standard-Überschreibmethode
        private uint imageDPI = 400; // Standard-DPI für Bilder, falls nicht anders angegeben

        /// <summary>
        ///     Main entry point for the TIFF to PDF conversion with OCR and compression.
        /// </summary>
        /// <param name="selectedFolders"></param>
        /// <param name="cancellationToken"></param>
        /// <param name="targetDPI"></param>
        /// <param name="targetcompressionAlg"></param>
        /// <param name="targetcompressionRate"></param>
        /// <returns></returns>
        public async Task ProcessPipeline(List<FolderSelectionInfo> selectedFolders,
            CancellationToken cancellationToken, uint targetDPI, string targetcompressionAlg, uint targetcompressionRate,
            string overwrite_method, bool dpi_change_enabled, OCRMode ocr_mode)
        {
            DPI = targetDPI;
            DPI_change = dpi_change_enabled;
            compressionAlg = targetcompressionAlg; 
            compressionRate = targetcompressionRate; 
            overwriteMethod = overwrite_method;
            string portableGhostscriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Ghostscript");

            if (Directory.Exists(portableGhostscriptPath))
            {
                MagickNET.SetGhostscriptDirectory(portableGhostscriptPath);
                Console.WriteLine($"Ghostscript-Pfad für Portabilität festgelegt: '{portableGhostscriptPath}'");
            }
            else
            {
                Console.WriteLine($"Warnung: Portabler Ghostscript-Ordner '{portableGhostscriptPath}' nicht gefunden.");
                Console.WriteLine("Stellen Sie sicher, dass Ghostscript entweder systemweit installiert ist ODER der 'Ghostscript'-Ordner korrekt im Anwendungsverzeichnis platziert wurde.");
            }

            // --- PdfSharp Font Resolver initialisieren ---
            GlobalFontSettings.FontResolver = new CustomFontResolver();
            Console.WriteLine("PdfSharp Font Resolver initialisiert.");
            if (DPI_change)
            {
                Console.WriteLine($"DPI will be set to {DPI}");
            }
            Console.WriteLine($"Compression: {compressionAlg}, rate: {compressionRate}," );
            await Task.Run(() => ProcessFolders(selectedFolders, cancellationToken, ocr_mode));
        }

        private void ProcessFolders(List<FolderSelectionInfo> selectedFolders, CancellationToken cancellationToken, OCRMode ocr_mode)
        {
            foreach (FolderSelectionInfo folder in selectedFolders)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    Console.WriteLine("Verarbeitung abgebrochen.");
                    throw new OperationCanceledException(cancellationToken); // Exception auslösen
                    return; // Abbrechen, wenn der Token ausgelöst wurde
                }
                if (!folder.Accepted)
                {
                    Console.WriteLine($"Ordner '{folder.Path}' wurde abgelehnt. Überspringe.");
                    continue; // Überspringen, wenn der Ordner abgelehnt wurde
                }
                if (!Directory.Exists(folder.Path))
                {
                    Console.WriteLine($"Ordner '{folder.Path}' existiert nicht. Überspringe.");
                    continue; // Überspringen, wenn der Ordner nicht existiert
                }
                if (string.IsNullOrWhiteSpace(folder.Language))
                {
                    Console.WriteLine($"Keine Sprache für den Ordner '{folder.Path}' angegeben. Überspringe.");
                    continue; // Überspringen, wenn keine Sprache angegeben wurde
                }
                Console.WriteLine($"\nVerarbeite Ordner: {folder.Path} mit Sprache: {folder.Language}");
                string scansFolderPath = Path.Combine(folder.Path, "scans");
                string outFolderPath = Path.Combine(scansFolderPath, "out");

                if (Directory.Exists(outFolderPath))
                {
                    string[] tiffFiles = Directory.GetFiles(outFolderPath, "*.tif", SearchOption.TopDirectoryOnly);

                    if (tiffFiles.Length > 0)
                    {
                        string folderName = new DirectoryInfo(folder.Path).Name;
                        string outputPdfPath = Path.Combine(folder.Path, $"{folderName}.pdf");
                        if (overwriteMethod == "Pass" && File.Exists(outputPdfPath))
                        {
                            continue; // Überspringen, wenn die Datei bereits existiert und die Überschreibmethode "pass" ist
                        }
                        else if (overwriteMethod == "Ask" && File.Exists(outputPdfPath))
                            {
                                var result = MessageBox.Show(
                                    $"Die Datei '{outputPdfPath}' existiert bereits. Möchten Sie sie überschreiben?",
                                    "Überschreiben bestätigen",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );
                                if (result != DialogResult.Yes)
                                {
                                    continue; // Überspringen, wenn der Benutzer nicht überschreiben möchte
                                }
                            
                        }
                        Console.WriteLine($"\nVerarbeite Ordner: {folderName}");
                        Console.WriteLine($"Gefunden {tiffFiles.Length} TIFF-Dateien in '{outFolderPath}'");
                       

                        try
                        {
                            MergeTiffsToPdf(tiffFiles, outputPdfPath, cancellationToken);
                            Console.WriteLine($"TIFFs erfolgreich zu PDF zusammengeführt und komprimiert: '{outputPdfPath}'");
                            if (ocr_mode == OCRMode.Tesseract)
                            {
                                PerformOcrOnPdf(outputPdfPath, folder.Language, cancellationToken); // Diese Methode erstellt nun ein durchsuchbares PDF
                            }
                            else if (ocr_mode == OCRMode.Adobe)
                            {
                                // Rufen Sie hier Ihre Adobe OCR-Methode auf
                                AdobeOcrProcessor adobeOcr = new AdobeOcrProcessor();
                                adobeOcr.PerformAdobeOcr(outputPdfPath, cancellationToken);
                            }
                            else
                            {
                                Console.WriteLine("OCR-Modus ist auf 'None' gesetzt. Überspringe OCR.");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Fehler beim Verarbeiten des Ordners {folderName}: {ex.Message}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"\nKeine TIFF-Dateien in '{outFolderPath}' für Ordner '{new DirectoryInfo(folder.Path).Name}' gefunden. Überspringe.");
                    }
                }
                else
                {
                    Console.WriteLine($"\n'out'-Ordner nicht in '{new DirectoryInfo(folder.Path).Name}\\scans' gefunden. Überspringe.");
                }

                // Rekursives Verarbeiten von Unterordnern bei Bedarf (auskommentieren, wenn Ihre FOLDER1-Struktur verschachtelt sein kann)
                // ProcessFolders(folder1Path); 
            }
        }

        /// <summary>
        /// Führt TIFF-Dateien zu einem einzigen PDF zusammen und wendet Komprimierung an.
        /// </summary>
        /// <param name="tiffFiles">Array der Pfade zu den TIFF-Dateien.</param>
        /// <param name="outputPath">Der vollständige Pfad zur Ausgabedatei des PDFs.</param>
        /// <param name="targetDpiForResampling">Optional: Die Zieldichte (DPI), auf die Bilder resampelt werden sollen, um die Dateigröße zu reduzieren.
        /// Setzen Sie dies auf 0 oder negativ, um keine Resampling durchzuführen (nur Komprimierung basierend auf Original-DPI).</param>
        private void MergeTiffsToPdf(string[] tiffFiles, string outputPath, CancellationToken cancellationToken)
        {
            uint targetDpiForResampling = DPI; // Standard-DPI für Resampling, kann angepasst werden

            using (MagickImageCollection images = new MagickImageCollection())
            {
                foreach (string tiffFile in tiffFiles.OrderBy(f => f)) // Dateien numerisch/alphabetisch ordnen
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        Console.WriteLine("Verarbeitung abgebrochen.");
                        throw new OperationCanceledException(cancellationToken); // Exception auslösen
                    }
                    MagickImage image = new MagickImage(tiffFile);
                    if (!DPI_change)
                    {
                        targetDpiForResampling = (uint)image.Density.X;
                        imageDPI = (uint)image.Density.X; // Aktuelle DPI des Bildes übernehmen, falls DPI nicht geändert wird
                    }

                    // Optional: Bilder auf eine Zieldichte resampeln, um die Dateigröße zu reduzieren.
                    // Dies ändert die tatsächliche Pixelanzahl des Bildes.
                    if (targetDpiForResampling > 0)
                    {
                        // Nur resampeln, wenn die aktuelle Dichte höher ist als die Zieldichte
                        // oder wenn die Dichte 0 ist (was auf ein fehlendes DPI-Tag hindeuten könnte)
                        double currentDpiX = image.Density.X > 0 ? image.Density.X : 300; // Standard annehmen, falls 0
                        double currentDpiY = image.Density.Y > 0 ? image.Density.Y : 300; // Standard annehmen, falls 0

                        if (currentDpiX > targetDpiForResampling || currentDpiY > targetDpiForResampling)
                        {
                            // Neue Pixelabmessungen basierend auf der Zieldichte berechnen
                            uint newWidth = (uint)Math.Round((image.Width / currentDpiX) * targetDpiForResampling);
                            uint newHeight = (uint)Math.Round((image.Height / currentDpiY) * targetDpiForResampling);

                            // Bild auf die neuen Pixelabmessungen resizen
                            image.Resize(new MagickGeometry(newWidth, newHeight));

                            // Die Dichte-Metadaten des Bildes auf die neue Zieldichte setzen
                            image.Density = new Density(targetDpiForResampling, targetDpiForResampling);

                            Console.WriteLine($"Bild '{Path.GetFileName(tiffFile)}' von {image.Width}x{image.Height}px ({currentDpiX} DPI) auf {newWidth}x{newHeight}px ({targetDpiForResampling} DPI) resampelt.");
                        }
                        else
                        {
                            // Wenn die aktuelle DPI bereits kleiner oder gleich der Zieldichte ist,
                            // einfach die Dichte-Metadaten auf die Zieldichte setzen (ohne Resampling der Pixel).
                            image.Density = new Density(targetDpiForResampling, targetDpiForResampling);
                        }
                    }
                    else
                    {
                        // Wenn kein Resampling gewünscht, aber die Dichte-Metadaten fehlen, Standard setzen
                        if (image.Density.X == 0 || image.Density.Y == 0)
                        {
                            image.Density = new Density(400, 400); // Standard-DPI, falls keine vorhanden
                        }
                    }

                    // Format auf PDF setzen (wird beim Schreiben der Collection angewendet)
                    image.Format = MagickFormat.Pdf;

                    // Komprimierungsmethode und Qualität festlegen
                    // Für farbige/Graustufen-Scans: JPEG ist gut. Qualität 75 ist ein guter Kompromiss.
                    if(compressionAlg == "JPEG")
                    {
                        image.SetCompression(CompressionMethod.JPEG);
                        image.Quality = compressionRate; // Qualität von 0 (starke Komprimierung, schlechte Qualität) bis 100 (keine Komprimierung, beste Qualität)
                    }
                    else if(compressionAlg == "Group4")
                    {
                        // Group4 ist für monochrome Bilder geeignet und verlustfrei
                        image.SetCompression(CompressionMethod.Group4);
                        // Bei Group4 wird die Qualität ignoriert, da es verlustfrei ist.
                    }
                    images.Add(image); // Bild zur Collection hinzufügen
                }

                // Die gesamte Collection als PDF schreiben. Die individuellen Bildeinstellungen werden dabei berücksichtigt.
                images.Write(outputPath);
            }
        }


        /// <summary>
        /// Führt OCR auf einem PDF durch und erstellt ein neues, durchsuchbares PDF mit unsichtbarem Text.
        /// </summary>
        /// <param name="pdfPath">Der Pfad zum PDF, auf dem OCR durchgeführt werden soll.</param>
        private void PerformOcrOnPdf(string pdfPath, string language,CancellationToken cancellationToken)
        {
            // WICHTIG: Sie müssen Tesseract-OCR installiert und den tessdata-Ordner zugänglich haben.
            // Eine gängige Methode ist das Kopieren des tessdata-Ordners in das Ausgabeverzeichnis Ihrer Anwendung.
            // Der tessdata-Ordner muss sich im selben Verzeichnis wie die ausführbare .exe-Datei befinden.
            // Laden Sie tessdata von: https://github.com/tesseract-ocr/tessdata herunter.
            string tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
            if(cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("Verarbeitung abgebrochen.");
                throw new OperationCanceledException(cancellationToken); // Exception auslösen
            }
            if (!Directory.Exists(tessDataPath))
            {
                Console.WriteLine($"Warnung: tessdata-Ordner nicht gefunden unter '{tessDataPath}'. OCR kann fehlschlagen. Bitte stellen Sie sicher, dass Tesseract installiert und tessdata zugänglich ist.");
                return;
            }

            TesseractEngine engine = null;
            PdfDocument outputPdfDocument = null; // PdfSharp Dokument für das durchsuchbare PDF

            try
            {
                // Tesseract-Engine initialisieren (Sprache "eng" für Englisch, ändern Sie bei Bedarf)
                // Sie können auch "eng+deu" für Englisch und Deutsch verwenden, wenn die entsprechenden tessdata-Dateien vorhanden sind.
                engine = new TesseractEngine(tessDataPath, language, EngineMode.Default);
                Console.WriteLine("Führe OCR durch und erstelle durchsuchbares PDF...");

                // Ein neues PdfSharp-Dokument erstellen, in das die Seiten mit OCR-Text geschrieben werden
                outputPdfDocument = new PdfDocument();

                // Magick.NET verwenden, um Seiten aus dem EINGABE-PDF als Bilder zu lesen
                using (MagickImageCollection inputPdfImages = new MagickImageCollection())
                {
                    MagickReadSettings readSettings = new MagickReadSettings();
                    if (DPI_change)
                    {
                        readSettings.Density = new Density(DPI, DPI); // Hohe Dichte für bessere OCR
                    }
                    else
                    {
                        readSettings.Density = new Density(imageDPI, imageDPI); // Standard-Density, falls DPI nicht geändert wird
                    }
                        inputPdfImages.Read(pdfPath, readSettings); // Das zuvor erstellte PDF lesen

                    if (!inputPdfImages.Any())
                    {
                        Console.WriteLine("Konnte keine Seiten aus dem PDF für die OCR lesen.");
                        return;
                    }

                    // Jede Seite des PDFs einzeln verarbeiten
                    for (int i = 0; i < inputPdfImages.Count; i++)
                    {
                        using (var pageImage = inputPdfImages[i])
                        {
                            // MagickImage zu System.Drawing.Bitmap konvertieren
                            using (Bitmap bmp = pageImage.ToBitmap())
                            {
                                // Bitmap zu Tesseract Pix-Objekt konvertieren
                                using (var pix = PixConverter.ToPix(bmp))
                                {
                                    // OCR auf der Seite durchführen
                                    using (var page = engine.Process(pix))
                                    {
                                        // Eine neue Seite im PdfSharp-Ausgabedokument erstellen
                                        PdfPage pdfSharpPage = outputPdfDocument.AddPage();
                                        XGraphics gfx = XGraphics.FromPdfPage(pdfSharpPage);

                                        // Seitenabmessungen aus dem Bild berechnen (in Punkten, 72 DPI = 1 Punkt)
                                        // Dies ist wichtig, um die OCR-Koordinaten korrekt auf das PDF zu übertragen
                                        double dpiX = bmp.HorizontalResolution;
                                        double dpiY = bmp.VerticalResolution;
                                        XUnit pageWidth = XUnit.FromPoint(bmp.Width / (dpiX / 72.0));
                                        XUnit pageHeight = XUnit.FromPoint(bmp.Height / (dpiY / 72.0));
                                        pdfSharpPage.Width = pageWidth;
                                        pdfSharpPage.Height = pageHeight;

                                        // Das Originalbild der Seite zum PdfSharp-Dokument hinzufügen
                                        using (MemoryStream ms = new MemoryStream())
                                        {
                                            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // Als PNG speichern, um Qualität zu erhalten
                                            XImage xImage = XImage.FromStream(ms);
                                            gfx.DrawImage(xImage, 0, 0, pageWidth, pageHeight);
                                        }

                                        // OCR-Ergebnis-Iterator verwenden, um Text mit Bounding Boxes zu erhalten
                                        using (ResultIterator iter = page.GetIterator())
                                        {
                                            if(cancellationToken.IsCancellationRequested)
                                            {
                                                Console.WriteLine("Verarbeitung abgebrochen.");
                                                throw new OperationCanceledException(cancellationToken); // Exception auslösen
                                            }
                                            iter.Begin();
                                            do
                                            {
                                                // Nur Wörter verarbeiten
                                                if (iter.IsAtBeginningOf(PageIteratorLevel.Word))
                                                {
                                                    Rect wordBox;
                                                    // Versuche, die Bounding Box des Wortes zu erhalten
                                                    if (iter.TryGetBoundingBox(PageIteratorLevel.Word, out wordBox))
                                                    {
                                                        string word = iter.GetText(PageIteratorLevel.Word);

                                                        // Wenn das Wort leer ist oder nur Leerzeichen enthält, überspringen
                                                        if (string.IsNullOrWhiteSpace(word)) continue;

                                                        // Schriftgröße aus der Höhe des Wortes in Pixeln berechnen
                                                        // und in Punkte umrechnen (72 Punkte pro Zoll)
                                                        double fontSizeInPoints = wordBox.Height / (dpiY / 72.0);

                                                        // Eine kleine Schriftgröße und eine fast transparente Farbe für unsichtbaren Text verwenden
                                                        XFont font = new XFont("Arial", fontSizeInPoints);
                                                        // Alpha-Wert von 1 (von 255) macht den Text fast unsichtbar
                                                        XBrush brush = new XSolidBrush(XColor.FromArgb(1, 0, 0, 0));

                                                        // Text an der erkannten Position zeichnen
                                                        // Konvertiere Pixel-Koordinaten zu Punkt-Koordinaten für PdfSharp
                                                        double x = wordBox.X1 / (dpiX / 72.0);
                                                        double y = wordBox.Y1 / (dpiY / 72.0);
                                                        double width = wordBox.Width / (dpiX / 72.0);
                                                        double height = wordBox.Height / (dpiY / 72.0);

                                                        gfx.DrawString(word, font, brush, new XRect(x, y, width, height), XStringFormats.TopLeft);
                                                    }
                                                }
                                            } while (iter.Next(PageIteratorLevel.Word)); // Zum nächsten Wort gehen
                                        }

                                        Console.WriteLine($"Seite {i + 1} OCR verarbeitet und zu durchsuchbarem PDF hinzugefügt.");
                                    }
                                }
                            }
                        }
                    }
                }

                // Das neue durchsuchbare PDF speichern
                // Erstelle einen neuen Dateinamen, um das Original-PDF nicht zu überschreiben
                string searchablePdfPath = pdfPath.Replace(".pdf", "_OCR.pdf");
                outputPdfDocument.Save(searchablePdfPath);
                Console.WriteLine($"Durchsuchbares PDF erfolgreich erstellt: '{searchablePdfPath}'");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fehler während der OCR-Engine-Initialisierung oder -Verarbeitung: {ex.Message}");
            }
            finally
            {
                engine?.Dispose(); // Tesseract-Engine entsorgen
                outputPdfDocument?.Dispose(); // PdfSharp-Dokument entsorgen
            }
        }
    }
}
