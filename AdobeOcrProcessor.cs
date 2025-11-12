using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace AdobeAutomationWithUI
{
    // Plan (Pseudocode):
    // 1. Prüfe CancellationToken und existence der PDF-Datei.
    // 2. Definiere mögliche Standard-Installationspfade für Adobe Acrobat / Reader (ProgramFiles, ProgramFiles(x86)).
    // 3. Suche den ersten existierenden Pfad; falls keiner gefunden wird, versuche Start mit einfachem Programmnamen (Acrobat.exe / AcroRd32.exe).
    // 4. Baue Argument-String mit /n /h und dem Pfad zur PDF-Datei (eingehüllt in Anführungszeichen).
    // 5. Starte den Prozess versteckt (CreateNoWindow / WindowStyle.Hidden) wenn der Vollpfad verwendet wird; ansonsten UseShellExecute=true als Fallback.
    // 6. Logge Erfolg oder Fehlermeldungen; beende bei Cancellation.
    public class AdobeOcrProcessor
    {
        /// <summary>
        /// Startet Adobe Acrobat/Reader mit den Argumenten /n (neues Fenster), /h (versteckt) und dem übergebenen PDF-Dateinamen.
        /// Versucht bekannte Default-Installationspfade und fällt auf Programmnamen zurück.
        /// </summary>
        public void PerformAdobeOcr(string pdfPath, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine("PerformAdobeOcr: Abgebrochen vor Start.");
                return;
            }

            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath))
            {
                Console.WriteLine($"PerformAdobeOcr: PDF-Datei nicht gefunden: '{pdfPath}'");
                return;
            }

            // Mögliche Standardpfade prüfen
            var candidates = new List<string>();
            try
            {
                string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

                // Acrobat Pro DC
                if (!string.IsNullOrEmpty(pf))
                    candidates.Add(Path.Combine(pf, "Adobe", "Acrobat DC", "Acrobat", "Acrobat.exe"));
                if (!string.IsNullOrEmpty(pf86))
                    candidates.Add(Path.Combine(pf86, "Adobe", "Acrobat DC", "Acrobat", "Acrobat.exe"));

                // Acrobat Reader DC (32/64)
                if (!string.IsNullOrEmpty(pf))
                    candidates.Add(Path.Combine(pf, "Adobe", "Acrobat Reader DC", "Reader", "AcroRd32.exe"));
                if (!string.IsNullOrEmpty(pf86))
                    candidates.Add(Path.Combine(pf86, "Adobe", "Acrobat Reader DC", "Reader", "AcroRd32.exe"));

                // Fallbacks (manchmal andere Ordnernamen)
                if (!string.IsNullOrEmpty(pf))
                    candidates.Add(Path.Combine(pf, "Adobe", "Acrobat", "Acrobat.exe"));
                if (!string.IsNullOrEmpty(pf86))
                    candidates.Add(Path.Combine(pf86, "Adobe", "Acrobat", "Acrobat.exe"));
            }
            catch
            { // Nothin to do here
              //
            }


            string foundExe = null;
            foreach (var c in candidates)
            {
                if (!string.IsNullOrWhiteSpace(c) && File.Exists(c))
                {
                    foundExe = c;
                    break;
                }
            }

            // Argumente: /n für neues Fenster, /h zum Verstecken, dann Dateiname
            string args = $"/n /h \"{pdfPath}\"";

            try
            {
                ProcessStartInfo psi;
                if (!string.IsNullOrEmpty(foundExe))
                {
                    // Vollpfad gefunden: starte versteckt ohne Konsole
                    psi = new ProcessStartInfo
                    {
                        FileName = foundExe,
                        Arguments = args,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                }
                else
                {
                    // Kein Vollpfad gefunden: probiere Programmnamen mit Shell (es sucht im PATH / Registry)
                    // UseShellExecute=true erlaubt dem Shell-Resolver, die ausführbare Datei zu finden.
                    // Niemals CreateNoWindow zusammen mit UseShellExecute=true setzen.
                    psi = new ProcessStartInfo
                    {
                        FileName = "Acrobat.exe", // Versuch 1
                        Arguments = args,
                        UseShellExecute = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };

                    try
                    {
                        Process.Start(psi);
                        Console.WriteLine("PerformAdobeOcr: Adobe per Programmnamen 'Acrobat.exe' gestartet (Fallback).");
                        return;
                    }
                    catch
                    {
                        // Wenn Start mit Acrobat.exe fehlschlägt, versuche AcroRd32.exe
                        psi.FileName = "AcroRd32.exe";
                        try
                        {
                            Process.Start(psi);
                            Console.WriteLine("PerformAdobeOcr: Adobe per Programmnamen 'AcroRd32.exe' gestartet (Fallback).");
                            return;
                        }
                        catch (Exception ex2)
                        {
                            Console.WriteLine($"PerformAdobeOcr: Konnte Adobe nicht per Programmnamen starten: {ex2.Message}");
                            // Weiter unten wird ggf. ein anderer Pfad versucht (aber wir haben keinen).
                            // Breche hier nicht ab, sondern logge Fehler.
                        }
                    }

                    // Wenn beide Versuche fehlgeschlagen sind, setze foundExe auf null und fallthrough zur Fehlermeldung
                    foundExe = null;
                }

                if (!string.IsNullOrEmpty(foundExe))
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        Console.WriteLine("PerformAdobeOcr: Abgebrochen vor Process.Start.");
                        return;
                    }

                    using (var process = Process.Start(psi))
                    {
                        Console.WriteLine($"PerformAdobeOcr: Adobe gestartet: '{foundExe}' mit Argumenten: {args}");
                        // Wir warten nicht auf Beendigung, da Acrobat lange laufen kann; Prozess-Objekt wird disposet.
                    }
                }
                else
                {
                    Console.WriteLine("PerformAdobeOcr: Adobe-Executable nicht gefunden. Bitte prüfen Sie die Installation (z.B. Acrobat Reader/Pro).");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PerformAdobeOcr: Fehler beim Starten von Adobe: {ex.Message}");
            }
        }
    }
}
