using System;
using System.Windows.Forms;
using System.Text;

namespace AdobeAutomationWithUI
{
    public class TextBoxWriter : System.IO.TextWriter
    {
        private readonly TextBoxBase _textBox;
        private readonly StringBuilder _buffer = new StringBuilder();

        public TextBoxWriter(TextBoxBase textBox)
        {
            _textBox = textBox;
        }

        public override void Write(char value)
        {
            _buffer.Append(value);
            if (value == '\n')
            {
                Flush();
            }
        }

        public override void Write(string value)
        {
            _buffer.Append(value);
            if (value.Contains('\n'))
            {
                Flush();
            }
        }

        public override void Flush()
        {
            if (_textBox.InvokeRequired)
            {
                _textBox.Invoke(new Action(Flush));
            }
            else
            {
                _textBox.AppendText(_buffer.ToString());
                _buffer.Clear();
            }
        }

        public override Encoding Encoding => Encoding.UTF8;
    }
}