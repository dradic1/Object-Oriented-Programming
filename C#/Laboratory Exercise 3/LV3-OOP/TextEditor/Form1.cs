namespace TextEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog txtEditor = new OpenFileDialog();
            txtEditor.Title = "Open";
            txtEditor.Filter = "RichText (*.rtf)|*.rtf|Text (*.txt)|*.txt";
            if (txtEditor.ShowDialog() == DialogResult.OK)
                richTextBox1.LoadFile(txtEditor.FileName, RichTextBoxStreamType.RichText);
            this.Text = txtEditor.FileName;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog txtEditor = new SaveFileDialog();
            txtEditor.Title = "Save";
            txtEditor.Filter = "RichText (*.rtf)|*.rtf|Text (*.txt)|*.txt";
            if (txtEditor.ShowDialog() == DialogResult.OK)
                richTextBox1.SaveFile(txtEditor.FileName, RichTextBoxStreamType.RichText);
            this.Text = txtEditor.FileName;
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fnt = new FontDialog();
            if (fnt.ShowDialog() == DialogResult.OK)
                richTextBox1.SelectionFont = fnt.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog clr = new ColorDialog();
            if (clr.ShowDialog() == DialogResult.OK)
                richTextBox1.SelectionColor = clr.Color;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}