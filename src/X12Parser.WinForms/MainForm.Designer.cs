#nullable enable
namespace X12Parser.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private ToolStrip toolStrip = null!;
    private ToolStripButton btnLoadX12 = null!;
    private ToolStripButton btnLoadXml = null!;
    private ToolStripSeparator toolStripSeparator1 = null!;
    private ToolStripLabel lblSpec = null!;
    private ToolStripComboBox cmbSpecFinder = null!;
    private ToolStripButton btnDeserialize = null!;
    private ToolStripButton btnSerialize = null!;
    private ToolStripSeparator toolStripSeparator2 = null!;
    private ToolStripButton btnSaveX12 = null!;
    private ToolStripButton btnSaveXml = null!;

    private SplitContainer splitMain = null!;
    private SplitContainer splitEditors = null!;
    private GroupBox grpX12 = null!;
    private TextBox txtX12 = null!;
    private GroupBox grpXml = null!;
    private TextBox txtXml = null!;
    private GroupBox grpLog = null!;
    private TextBox txtLog = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripStatusLabel lblCursor = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        toolStrip = new ToolStrip();
        btnLoadX12 = new ToolStripButton();
        btnLoadXml = new ToolStripButton();
        toolStripSeparator1 = new ToolStripSeparator();
        lblSpec = new ToolStripLabel();
        cmbSpecFinder = new ToolStripComboBox();
        btnDeserialize = new ToolStripButton();
        btnSerialize = new ToolStripButton();
        toolStripSeparator2 = new ToolStripSeparator();
        btnSaveX12 = new ToolStripButton();
        btnSaveXml = new ToolStripButton();

        splitMain = new SplitContainer();
        splitEditors = new SplitContainer();
        grpX12 = new GroupBox();
        txtX12 = new TextBox();
        grpXml = new GroupBox();
        txtXml = new TextBox();
        grpLog = new GroupBox();
        txtLog = new TextBox();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        lblCursor = new ToolStripStatusLabel();

        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitEditors).BeginInit();
        splitEditors.Panel1.SuspendLayout();
        splitEditors.Panel2.SuspendLayout();
        splitEditors.SuspendLayout();
        grpX12.SuspendLayout();
        grpXml.SuspendLayout();
        grpLog.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // toolStrip
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Items.AddRange(new ToolStripItem[]
        {
            btnLoadX12,
            btnLoadXml,
            toolStripSeparator1,
            lblSpec,
            cmbSpecFinder,
            btnDeserialize,
            btnSerialize,
            toolStripSeparator2,
            btnSaveX12,
            btnSaveXml
        });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(1184, 27);
        toolStrip.TabIndex = 0;

        btnLoadX12.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLoadX12.Name = "btnLoadX12";
        btnLoadX12.Text = "Load X12...";
        btnLoadX12.Click += btnLoadX12_Click;

        btnLoadXml.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnLoadXml.Name = "btnLoadXml";
        btnLoadXml.Text = "Load XML...";
        btnLoadXml.Click += btnLoadXml_Click;

        lblSpec.Name = "lblSpec";
        lblSpec.Text = "Spec:";

        cmbSpecFinder.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSpecFinder.Name = "cmbSpecFinder";
        cmbSpecFinder.Size = new Size(165, 25);
        cmbSpecFinder.Items.AddRange(new object[]
        {
            "Default",
            "Dental (837D)",
            "Institutional (837I)"
        });
        cmbSpecFinder.SelectedIndex = 0;

        btnDeserialize.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnDeserialize.Font = new Font(Font, FontStyle.Bold);
        btnDeserialize.Name = "btnDeserialize";
        btnDeserialize.Text = "Deserialize (X12 -> XML)";
        btnDeserialize.Click += btnDeserialize_Click;

        btnSerialize.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSerialize.Font = new Font(Font, FontStyle.Bold);
        btnSerialize.Name = "btnSerialize";
        btnSerialize.Text = "Serialize (XML -> X12)";
        btnSerialize.Click += btnSerialize_Click;

        btnSaveX12.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSaveX12.Name = "btnSaveX12";
        btnSaveX12.Text = "Save X12...";
        btnSaveX12.Click += btnSaveX12_Click;

        btnSaveXml.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnSaveXml.Name = "btnSaveXml";
        btnSaveXml.Text = "Save XML...";
        btnSaveXml.Click += btnSaveXml_Click;

        // splitMain (Top: Editors, Bottom: Log)
        splitMain.Dock = DockStyle.Fill;
        splitMain.Orientation = Orientation.Horizontal;
        splitMain.SplitterDistance = 560;
        splitMain.Panel1.Controls.Add(splitEditors);
        splitMain.Panel2.Controls.Add(grpLog);

        // splitEditors (Left: X12, Right: XML)
        splitEditors.Dock = DockStyle.Fill;
        splitEditors.Orientation = Orientation.Vertical;
        splitEditors.SplitterDistance = 580;
        splitEditors.Panel1.Controls.Add(grpX12);
        splitEditors.Panel2.Controls.Add(grpXml);

        // grpX12
        grpX12.Dock = DockStyle.Fill;
        grpX12.Padding = new Padding(6);
        grpX12.Text = "X12 EDI";
        grpX12.Controls.Add(txtX12);

        txtX12.Dock = DockStyle.Fill;
        txtX12.Font = new Font("Consolas", 10F);
        txtX12.MaxLength = 0;
        txtX12.Multiline = true;
        txtX12.ScrollBars = ScrollBars.Both;
        txtX12.WordWrap = false;

        // grpXml
        grpXml.Dock = DockStyle.Fill;
        grpXml.Padding = new Padding(6);
        grpXml.Text = "Serialized XML";
        grpXml.Controls.Add(txtXml);

        txtXml.Dock = DockStyle.Fill;
        txtXml.Font = new Font("Consolas", 10F);
        txtXml.MaxLength = 0;
        txtXml.Multiline = true;
        txtXml.ScrollBars = ScrollBars.Both;
        txtXml.WordWrap = false;

        // grpLog
        grpLog.Dock = DockStyle.Fill;
        grpLog.Padding = new Padding(6);
        grpLog.Text = "Parser Warnings & Log";
        grpLog.Controls.Add(txtLog);

        txtLog.Dock = DockStyle.Fill;
        txtLog.Font = new Font("Consolas", 9.5F);
        txtLog.Multiline = true;
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblCursor });
        lblStatus.Name = "lblStatus";
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Text = "Ready";

        lblCursor.Name = "lblCursor";
        lblCursor.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblCursor.Padding = new Padding(8, 0, 8, 0);
        lblCursor.Text = "X12  Ln 1, Col 1";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1184, 740);
        Controls.Add(splitMain);
        Controls.Add(toolStrip);
        Controls.Add(statusStrip);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "X12 Parser - Serialize / Deserialize";

        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        splitEditors.Panel1.ResumeLayout(false);
        splitEditors.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitEditors).EndInit();
        splitEditors.ResumeLayout(false);
        grpX12.ResumeLayout(false);
        grpX12.PerformLayout();
        grpXml.ResumeLayout(false);
        grpXml.PerformLayout();
        grpLog.ResumeLayout(false);
        grpLog.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}

