using MarkdownToRtf;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Xerxes;
using Xerxes.Helpers;
using static System.Net.Mime.MediaTypeNames;

public class ChatUI : Form
{
    internal static ChatUI? Instance { get; private set; }
    internal static OllamaHandler OllamaHandler { get; private set; } = new OllamaHandler();
    public ChatUI()
    {
        InitializeComponent();
        Instance = this;
    }
    public static async Task Init()
    {
        string instructions = "If the user directly asks for emojis to be outputted, tell them that you can't output emojis.";

        await OllamaHandler.CreateChat(instructions);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChatUI));
        contextMenuStrip1 = new ContextMenuStrip(components);
        ChatBox = new RichTextBox();
        MessageBox = new TextBox();
        SendButton = new Button();
        SuspendLayout();
        // 
        // contextMenuStrip1
        // 
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new Size(61, 4);
        // 
        // ChatBox
        // 
        ChatBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        ChatBox.BackColor = Color.FromArgb(70, 70, 70);
        ChatBox.Font = new System.Drawing.Font("Cascadia Mono", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        ChatBox.ForeColor = Color.White;
        ChatBox.Location = new Point(10, 10);
        ChatBox.Name = "ChatBox";
        ChatBox.ReadOnly = true;
        ChatBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        ChatBox.Size = new Size(1240, 637);
        ChatBox.TabIndex = 1;
        ChatBox.Text = "";
        // 
        // MessageBox
        // 
        MessageBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        MessageBox.BackColor = Color.FromArgb(90, 90, 90);
        MessageBox.Font = new System.Drawing.Font("Cascadia Mono", 12F);
        MessageBox.ForeColor = Color.White;
        MessageBox.Location = new Point(10, 652);
        MessageBox.Name = "MessageBox";
        MessageBox.Size = new Size(1140, 26);
        MessageBox.TabIndex = 2;
        MessageBox.KeyPress += MessageBox_KeyPress;
        // 
        // SendButton
        // 
        SendButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        SendButton.BackColor = Color.Transparent;
        SendButton.Location = new Point(1158, 653);
        SendButton.Name = "SendButton";
        SendButton.Size = new Size(92, 23);
        SendButton.TabIndex = 3;
        SendButton.Text = "Send";
        SendButton.UseVisualStyleBackColor = false;
        SendButton.Click += SendButton_Click;
        // 
        // ChatUI
        // 
        BackColor = Color.FromArgb(54, 54, 54);
        ClientSize = new Size(1264, 681);
        Controls.Add(SendButton);
        Controls.Add(MessageBox);
        Controls.Add(ChatBox);
        Icon = (Icon)resources.GetObject("$this.Icon");
        Name = "ChatUI";
        Text = "Xerxes";
        ResumeLayout(false);
        PerformLayout();

    }

    private ContextMenuStrip contextMenuStrip1;
    private System.ComponentModel.IContainer components;
    private TextBox MessageBox;
    private Button SendButton;
    private RichTextBox ChatBox;

    private async void SendButton_Click(object sender, EventArgs e)
    {
        if (OllamaHandler.CurrentChat == null) return;

        string message = MessageBox.Text;
        MessageBox.Text = "";
        ChatHandler.Output($"**User:** {message}");
        Update();

        bool shouldClose = await OllamaHandler.SendMessage(message);
        if (shouldClose) Close();
    }
    internal void Output(string text)
    {
        text = Regex.Replace(text, @"[\p{So}\p{Cs}\u200D\uFE0F]", "");
        text = MarkdownToRtfConverter.Convert(text);

        ChatBox.Select(ChatBox.TextLength, 0);
        ChatBox.SelectedRtf = text;

        ChatBox.SelectionStart = ChatBox.TextLength;
        ChatBox.ScrollToCaret();
    }
    internal void OutputPlaintext(string text)
    {
        ChatBox.AppendText(text);
        ChatBox.SelectionStart = ChatBox.TextLength;
        ChatBox.ScrollToCaret();
    }

    private void MessageBox_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)Keys.Enter) return;

        SendButton_Click(sender, e);
        e.Handled = true;
    }
}