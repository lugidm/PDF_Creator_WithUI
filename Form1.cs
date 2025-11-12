using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace AdobeAutomationWithUI
{
    public partial class MainFrame : Form
    {
        private Algorithm? algorithm;
        private CancellationTokenSource? cts;
        private string[] languages = { };
        public List<FolderSelectionInfo> selectedFolders;
        private string selectedOverwriteMode = "Overwrite";
        private OCRMode selectedOCRMode = OCRMode.Tesseract;
        private string[] OCRModeNames = new string[] { "Automatisch (Tesseract): Langsam, ohne zusätzlichen Aufwand", "Adobe: Alle PDFs werden in Adobe geöffnet", "Kein OCR durchführen"};
        private bool dpi_change_enabled = false;
        public MainFrame()
        {
            InitializeComponent();
            Console.SetOut(new TextBoxWriter(textBoxConsole));

            CheckAvailableLanguages(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata"));
            comboBoxChangeAllLanguages.Items.AddRange(languages);
            comboBCompressionAlg.Items.AddRange(new string[] { "None", "Group4", "JPEG" });
            comboBCompressionAlg.SelectedIndex = 0; // Standardmäßig "None" auswählen
            comboBoxOCRMode.Items.AddRange(OCRModeNames);
            comboBoxOCRMode.SelectedIndex = 0; // Standardmäßig "Automatisch (Tesseract)" auswählen
        }
        private void CheckAvailableLanguages(string directory)
        {
            // Beispiel: Überprüfen, ob Sprachen in einem Verzeichnis vorhanden sind
            if (Directory.Exists(directory))
            {
                var files = Directory.GetFiles(directory, "*.traineddata");
                languages = files.Select(f => Path.GetFileNameWithoutExtension(f)).ToArray();
            }
            else
            {
                MessageBox.Show("Das angegebene Verzeichnis existiert nicht.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateFileList(string directory)
        {
            // acceptedFolderPaths leeren und neu befüllen
            // Fix for CS1525 and CS1002 errors
            // The issue is that the code `selectedFolders = {};` is invalid syntax in C#. 
            // To fix this, we need to initialize `selectedFolders` with an empty array of the correct type.

            selectedFolders = new List<FolderSelectionInfo>();
            string[] files = Directory.GetDirectories(directory);
            flowFolderChooseList.Controls.Clear(); // Vorherige Einträge löschen

            List<string> acceptedPaths = new List<string>();
            List<string> acceptedLanguages = new List<string>();

            foreach (var file in files)
            {
                // Panel für jede Zeile
                Panel rowPanel = new Panel
                {
                    Width = 400,
                    Height = 20
                };

                // Checkbox für Akzeptanz
                CheckBox checkAccept = new CheckBox
                {
                    Checked = true,
                    Location = new Point(0, 0),
                    Width = 20,
                    Tag = file // Pfad als Tag speichern
                };
                checkAccept.CheckedChanged += (s, e) =>
                {
                    string path = checkAccept.Tag as string;
                    if (checkAccept.Checked)
                    {
                        FolderSelectionHelper.SetAccepted(selectedFolders, path, true);
                    }
                    else
                    {
                        FolderSelectionHelper.SetAccepted(selectedFolders, path, false);
                    }
                };

                // TextBox für Dateinamen
                TextBox txtFileName = new TextBox
                {
                    Text = Path.GetFileName(file),
                    ReadOnly = true,
                    Width = 200,
                    Location = new Point(25, 0)
                };

                // ComboBox für Auswahl
                ComboBox combo = new ComboBox
                {
                    Width = 150,
                    Location = new Point(230, 0)
                };
                combo.Items.AddRange(languages);
                combo.SelectedIndex = 0;

                // Verknüpfung über Tag-Eigenschaft
                combo.Tag = txtFileName;

                // Callback für Sprachänderung
                combo.SelectedIndexChanged += (s, e) =>
                {
                    string path = file;
                    string selectedLanguage = combo.SelectedItem?.ToString() ?? "deu";
                    FolderSelectionHelper.SetLanguage(selectedFolders, path, selectedLanguage);
                };

                // Panel befüllen
                rowPanel.Controls.Add(checkAccept);
                rowPanel.Controls.Add(txtFileName);
                rowPanel.Controls.Add(combo);

                // Panel befüllen
                rowPanel.Controls.Add(checkAccept);
                rowPanel.Controls.Add(txtFileName);
                rowPanel.Controls.Add(combo);

                flowFolderChooseList.Controls.Add(rowPanel);

                // Hier den Pfad zu struct-liste hinzufügen, accepted auf true setzen und language auf ersten Wert
                selectedFolders.Add(new FolderSelectionInfo(true, file, "deu"));
            }
        }

        private void buttonOpenFileExplorer_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Bitte wählen Sie ein Eingabeverzeichnis aus";
                dialog.UseDescriptionForTitle = true; // Zeigt die Beschreibung als Titel an (ab .NET 6)

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    textInputDirectory.Text = dialog.SelectedPath;
                    KeyEventArgs n = new KeyEventArgs(Keys.Enter);
                    textInputDirectory_KeyDown(sender, n);
                }
            }
        }

        private void buttonChangeAllLanguages_Click(object sender, EventArgs e)
        {
            // Prüfen, ob eine Sprache ausgewählt wurde
            if (comboBoxChangeAllLanguages.SelectedItem == null)
            {
                MessageBox.Show("Bitte wählen Sie eine Sprache aus.", "Hinweis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selectedLanguage = comboBoxChangeAllLanguages.SelectedItem.ToString();

            // Alle Panels im FlowLayoutPanel durchgehen
            foreach (Control panel in flowFolderChooseList.Controls)
            {
                // Suchen nach ComboBox in jedem Panel
                foreach (Control ctrl in panel.Controls)
                {
                    if (ctrl is ComboBox combo)
                    {
                        // Nur ändern, wenn die Sprache vorhanden ist
                        if (combo.Items.Contains(selectedLanguage))
                        {
                            combo.SelectedItem = selectedLanguage;
                        }
                    }
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBCompressionAlg_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Prüfen, ob "JPEG" ausgewählt ist
            if (comboBCompressionAlg.SelectedItem?.ToString() == "JPEG")
            {
                textBoxCompressionRate.Enabled = true;
            }
            else
            {
                textBoxCompressionRate.Enabled = false;
            }
        }

        private void textBoxCompressionRate_Enter(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDPIInput_TextChanged(object sender, EventArgs e)
        {
            textBoxDPICorunner.Text = textBoxDPIInput.Text;
        }

        private void checkBoxDPIEnabled_CheckedChanged(object sender, EventArgs e)
        {
            textBoxDPIInput.Enabled = checkBoxDPIEnabled.Checked;
            dpi_change_enabled = checkBoxDPIEnabled.Checked;

        }

        private void textInputDirectory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Hier können Sie den Code hinzufügen, der ausgeführt wird, wenn sich der Text ändert
                string inputDirectory = textInputDirectory.Text;
                if (Directory.Exists(inputDirectory))
                {
                    UpdateFileList(inputDirectory);
                }
                else
                {
                    MessageBox.Show("Das angegebene Verzeichnis existiert nicht.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void buttonStart_Click(object sender, EventArgs e)
        {
            buttonStart.Enabled = false;
            buttonStop.Enabled = true;
            algorithm = new Algorithm();
            cts = new CancellationTokenSource();
            try
            {
                // DPI und Kompressionsrate aus den Textboxen als uint parsen
                uint dpi = 400;
                uint compressionRate = 100;
                uint.TryParse(textBoxDPIInput.Text, out dpi);
                uint.TryParse(textBoxCompressionRate.Text, out compressionRate);

                await algorithm.ProcessPipeline(selectedFolders, cts.Token, dpi, comboBCompressionAlg.Text, compressionRate, selectedOverwriteMode, dpi_change_enabled, selectedOCRMode);
                if (cts.IsCancellationRequested)
                {
                    MessageBox.Show("Die Verarbeitung wurde abgebrochen.", "Abbruch", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    MessageBox.Show("Fertig!");
                }
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Abgebrochen!");
            }
            finally
            {
                buttonStart.Enabled = true;
                buttonStop.Enabled = false;
            }
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            buttonStart.Enabled = true;
            buttonStop.Enabled = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = checkBox1.Checked;

            // Über alle Panels im FlowLayoutPanel iterieren
            foreach (Control panel in flowFolderChooseList.Controls)
            {
                foreach (Control ctrl in panel.Controls)
                {
                    if (ctrl is CheckBox checkBox)
                    {
                        checkBox.Checked = isChecked;
                        // Pfad aus Tag holen
                        string path = checkBox.Tag as string;
                        if (path != null)
                        {
                            FolderSelectionHelper.SetAccepted(selectedFolders, path, isChecked);
                        }
                    }
                }
            }
        }

        private void radioBOverwriteOverwrite_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBOverwriteOverwrite.Checked)
            {
                selectedOverwriteMode = "Overwrite";
            }
        }

        private void radioBOverwritePass_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBOverwritePass.Checked)
            {
                selectedOverwriteMode = "Pass";
            }
        }

        private void radioBOverwriteAsk_CheckedChanged(object sender, EventArgs e)
        {
            if (radioBOverwriteAsk.Checked)
            {
                selectedOverwriteMode = "Ask";
            }
        }

        private void toolTipDirectoryStructure_Popup(object sender, PopupEventArgs e)
        {
            ToolTip tt = sender as ToolTip;
            if (tt != null)
            {
                tt.ToolTipTitle = "Required Folder Structure";
                tt.Show(
                    "Titel-Folder\n" +
                    "   |->scans\n" +
                    "   |     |->out\n" +
                    "   |     |      |->scan_tailor01.tif\n" +
                    "   |     |      |->scan_tailor02.tif\n" +
                    "   |     |      |->....\n" +
                    "   |     |->scan_original01.jpeg\n" +
                    "   |     |->scan_original02.jpeg\n" +
                    "   |     |->...",
                    e.AssociatedControl, // The control the tooltip is associated with
                    5000                // Duration in milliseconds (e.g., 5 seconds)
                );
            }
        }

        private void buttonPrepareFolders_Click(object sender, EventArgs e)
        {
            if (textInputDirectory.Text == "")
            {
                MessageBox.Show("Bitte geben Sie ein Verzeichnis ein.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string inputDirectory = textInputDirectory.Text;
            if (!Directory.Exists(inputDirectory))
            {
                MessageBox.Show("Das angegebene Verzeichnis existiert nicht.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult dialogResult = MessageBox.Show("Wenn sie auf \"Ja\" klicken, wird die vorhandene Ordnerstruktur überprüft und" +
                "eventuell auf die folgende Struktur angepasst: (verschieben der Unterordner)\n" +
                "Titel-Folder\n" +
                "   |->scans\n" +
                "   |     |->out\n" +
                "   |     |      |->scan_tailor01.tif\n" +
                "   |     |      |->scan_tailor02.tif\n" +
                "   |     |      |->....\n" +
                "   |     |->scan_original01.jpeg\n" +
                "   |     |->scan_original02.jpeg\n" +
                "   |     |->...",
                "Ordner Vorbereiten", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    FolderProcessor.OrganizeFolders(inputDirectory);
                    UpdateFileList(inputDirectory);
                    MessageBox.Show("Ordnerstruktur vorbereitet.", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Vorbereiten der Ordnerstruktur: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        private void comboBoxOCRMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxOCRMode.SelectedItem?.ToString() == OCRModeNames[0])
            {
                selectedOCRMode = OCRMode.Tesseract;
            }
            else
            {
                selectedOCRMode = comboBoxOCRMode.SelectedItem?.ToString() == OCRModeNames[1] ? OCRMode.Adobe : OCRMode.None;
            }
        }
    }
}

