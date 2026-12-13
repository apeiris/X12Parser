using System.Text;
using System.Xml;
using System.Xml.Linq;
using X12Parser.Parsing;
using X12Parser.Shared.Models;
using X12Parser.Specifications.Finders;
using X12Parser.Specifications.Interfaces;

namespace X12Parser.WinForms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        AttachCursorTracker(txtX12, "X12");
        AttachCursorTracker(txtXml, "XML");
        UpdateCursorLocation(txtX12, "X12");
    }

    private void AttachCursorTracker(TextBox editor, string editorName)
    {
        editor.Enter += (_, _) => UpdateCursorLocation(editor, editorName);
        editor.KeyUp += (_, _) => UpdateCursorLocation(editor, editorName);
        editor.MouseUp += (_, _) => UpdateCursorLocation(editor, editorName);
        editor.TextChanged += (_, _) =>
        {
            if (editor.Focused)
            {
                UpdateCursorLocation(editor, editorName);
            }
        };
    }

    private void UpdateCursorLocation(TextBox editor, string editorName)
    {
        int index = editor.SelectionStart;
        int line = editor.GetLineFromCharIndex(index);
        int lineStart = editor.GetFirstCharIndexFromLine(line);
        int col = index - lineStart + 1;

        lblCursor.Text = editor.SelectionLength > 0
            ? $"{editorName}  Ln {line + 1}, Col {col} (Sel {editor.SelectionLength})"
            : $"{editorName}  Ln {line + 1}, Col {col}";
    }

    private X12Parser.Parsing.X12Parser CreateParser()
    {


        ISpecificationFinder? finder = cmbSpecFinder.SelectedIndex switch
        {
            1 => new DentalClaimSpecificationFinder(),
            2 => new InstitutionalClaimSpecificationFinder(),
            _ => null
        };

        var parser = finder is null
            ? new X12Parser.Parsing.X12Parser()
            : new X12Parser.Parsing.X12Parser(finder);
     
        parser.ParserWarning += (_, args) =>
        {
            AppendLog($"[Warning] {args.Message}");
        };

        return parser;
    }

    private void btnLoadX12_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open X12 EDI File",
            Filter = "X12 / EDI Files (*.txt;*.edi;*.x12)|*.txt;*.edi;*.x12|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        txtX12.Text = File.ReadAllText(dialog.FileName);
        txtLog.Clear();
        AppendLog($"Loaded X12 file: {dialog.FileName}");
        lblStatus.Text = $"Loaded: {Path.GetFileName(dialog.FileName)}";
    }

    private void btnLoadXml_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open XML File",
            Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        txtXml.Text = File.ReadAllText(dialog.FileName);
        txtLog.Clear();
        AppendLog($"Loaded XML file: {dialog.FileName}");
        lblStatus.Text = $"Loaded: {Path.GetFileName(dialog.FileName)}";
    }

    private void btnDeserialize_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtX12.Text))
        {
            MessageBox.Show(this, "Please load or enter X12 content first.", "Deserialize X12", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            txtLog.Clear();
            var parser = CreateParser();
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(txtX12.Text));
            List<Interchange> interchanges = parser.ParseMultiple(stream);

            if (interchanges.Count == 0)
            {
                txtXml.Clear();
                AppendLog("No interchanges were parsed.");
                lblStatus.Text = "No interchanges parsed";
                return;
            }

            if (interchanges.Count == 1)
            {
                txtXml.Text = FormatXml(interchanges[0].Serialize());
            }
            else
            {
                var sb = new StringBuilder();
                sb.AppendLine("<Interchanges>");
                foreach (var interchange in interchanges)
                {
                    sb.AppendLine(interchange.Serialize());
                }
                sb.AppendLine("</Interchanges>");
                txtXml.Text = FormatXml(sb.ToString());
            }

            AppendLog($"Deserialized {interchanges.Count} interchange(s) to XML.");
            lblStatus.Text = $"Deserialized {interchanges.Count} interchange(s)";
        }
        catch (Exception ex)
        {
            AppendLog($"[Error] {ex.Message}");
            lblStatus.Text = "Deserialize failed";
            MessageBox.Show(this, ex.Message, "Deserialize Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSerialize_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtXml.Text))
        {
            MessageBox.Show(this, "Please load or enter XML content first.", "Serialize to X12", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            txtLog.Clear();
            var parser = CreateParser();

            var doc = XDocument.Parse(txtXml.Text);
            if (doc.Root?.Name.LocalName == "Interchanges")
            {
                var sb = new StringBuilder();
                foreach (var child in doc.Root.Elements())
                {
                    sb.AppendLine(parser.TransformToX12(child.ToString(SaveOptions.DisableFormatting)));
                }
                txtX12.Text = sb.ToString().TrimEnd();
            }
            else
            {
                txtX12.Text = parser.TransformToX12(txtXml.Text);
            }

            AppendLog("Serialized XML to X12.");
            lblStatus.Text = "Serialized XML to X12";
        }
        catch (Exception ex)
        {
            AppendLog($"[Error] {ex.Message}");
            lblStatus.Text = "Serialize failed";
            MessageBox.Show(this, ex.Message, "Serialize Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSaveX12_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtX12.Text))
            return;

        using var dialog = new SaveFileDialog
        {
            Title = "Save X12 File",
            Filter = "X12 / EDI Files (*.txt;*.edi;*.x12)|*.txt;*.edi;*.x12|All Files (*.*)|*.*",
            DefaultExt = "txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        File.WriteAllText(dialog.FileName, txtX12.Text, Encoding.UTF8);
        AppendLog($"Saved X12 file: {dialog.FileName}");
        lblStatus.Text = $"Saved: {Path.GetFileName(dialog.FileName)}";
    }

    private void btnSaveXml_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtXml.Text))
            return;

        using var dialog = new SaveFileDialog
        {
            Title = "Save XML File",
            Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*",
            DefaultExt = "xml"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        File.WriteAllText(dialog.FileName, txtXml.Text, Encoding.UTF8);
        AppendLog($"Saved XML file: {dialog.FileName}");
        lblStatus.Text = $"Saved: {Path.GetFileName(dialog.FileName)}";
    }

    private static string FormatXml(string xml)
    {
        try
        {
            var doc = XDocument.Parse(xml);
            return doc.ToString();
        }
        catch (XmlException)
        {
            return xml;
        }
    }

    private void AppendLog(string message)
    {
        txtLog.AppendText($"{DateTime.Now:HH:mm:ss}  {message}{Environment.NewLine}");
    }
}

