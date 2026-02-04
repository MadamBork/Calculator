using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{

    public partial class Form1 : Form
    {
        float buttonMode = 0; //0 = default, 1 = alt, 2 = alpha
        int latestInputIndexInt = 0;

        string latestRawInput = "";
        string inputString = "";

        public Form1()
        {
            InitializeComponent();

        }



        public void addInput(string latestRawInput)
        {
            if (inputTrueLabel.Text == "Empty...")
            {
                inputTrueLabel.Text = "";
            }
            if (inputLabel.Text == "Empty...")
            {
                inputLabel.Text = "";
            }
            inputTrueLabel.Text = inputTrueLabel.Text + latestRawInput;


            switch (latestRawInput)
            {
                // Numbers
                case "}": // 0
                    setInput("0");
                    break;
                case "!": // 1
                    setInput("1");
                    break;
                case "@": // 2
                    setInput("2");
                    break;
                case "#": // 3
                    setInput("3");
                    break;
                case "$": // 4
                    setInput("4");
                    break;
                case "%": // 5
                    setInput("5");
                    break;
                case ">": // 6
                    setInput("6");
                    break;
                case "_": // 7
                    setInput("7");
                    break;
                case "?": // 8
                    setInput("8");
                    break;
                case "{": // 9
                    setInput("9");
                    break;

                // Trigonometry
                case "q": // sin
                    setInput("sin(");
                    break;
                case "w": // cos
                    setInput("cos(");
                    break;
                case "e": // tan
                    setInput("tan(");
                    break;
                case "r": // asin
                    setInput("asin(");
                    break;
                case "t": // acos
                    setInput("acos(");
                    break;
                case "y": // atan
                    setInput("atan(");
                    break;
                case "i": // sec
                    setInput("sec(");
                    break;
                case "u": // csc
                    setInput("csc(");
                    break;
                case "o": // cot
                    setInput("cot(");
                    break;

                // Operators
                case "p": // +
                    setInput("+");
                    break;
                case "a": // -
                    setInput("-");
                    break;
                case "s": // /
                    setInput("/");
                    break;
                case "d": // *
                    setInput("*");
                    break;
                case "f": // ^
                    setInput("^");
                    break;

                // Functions & constants
                case "g": // sqrt
                    setInput("sqrt(");
                    break;
                case "h": // e
                    setInput("e^(");
                    break;
                case "j": // log
                    setInput("log(");
                    break;
                case "k": // ln
                    setInput("ln(");
                    break;

                // Misc
                case "l": // .
                    setInput(".");
                    break;
                case "z": // (-)
                    setInput("(-");
                    break;
                case "x": // (
                    setInput("(");
                    break;
                case "c": // )
                    setInput(")");
                    break;
            }

            updateInputLabelText();

        }


        public void updateInputLabelText()
        {
            inputLabel.Text = "";
            for (int x = 0; x < inputTrueLabel.Text.Length; x++)
            {
                char currentChar = inputTrueLabel.Text[x];
                switch (currentChar)
                {
                    // Numbers
                    case '}': // 0
                        inputLabel.Text += "0";
                        break;
                    case '!': // 1
                        inputLabel.Text += "1";
                        break;
                    case '@': // 2
                        inputLabel.Text += "2";
                        break;
                    case '#': // 3
                        inputLabel.Text += "3";
                        break;
                    case '$': // 4
                        inputLabel.Text += "4";
                        break;
                    case '%': // 5
                        inputLabel.Text += "5";
                        break;
                    case '>': // 6
                        inputLabel.Text += "6";
                        break;
                    case '_': // 7
                        inputLabel.Text += "7";
                        break;
                    case '?': // 8
                        inputLabel.Text += "8";
                        break;
                    case '{': // 9
                        inputLabel.Text += "9";
                        break;

                    // Trigonometry
                    case 'q': // sin
                        inputLabel.Text += "sin(";
                        break;
                    case 'w': // cos
                        inputLabel.Text += "cos(";
                        break;
                    case 'e': // tan
                        inputLabel.Text += "tan(";
                        break;
                    case 'r': // asin
                        inputLabel.Text += "asin(";
                        break;
                    case 't': // acos
                        inputLabel.Text += "acos(";
                        break;
                    case 'y': // atan
                        inputLabel.Text += "atan(";
                        break;
                    case 'i': // sec
                        inputLabel.Text += "sec(";
                        break;
                    case 'u': // csc
                        inputLabel.Text += "csc(";
                        break;
                    case 'o': // cot
                        inputLabel.Text += "cot(";
                        break;

                    // Operators
                    case 'p': // +
                        inputLabel.Text += "+";
                        break;
                    case 'a': // -
                        inputLabel.Text += "-";
                        break;
                    case 's': // /
                        inputLabel.Text += "/";
                        break;
                    case 'd': // *
                        inputLabel.Text += "*";
                        break;
                    case 'f': // ^
                        inputLabel.Text += "^";
                        break;

                    // Functions & constants
                    case 'g': // sqrt
                        inputLabel.Text += "sqrt(";
                        break;
                    case 'h': // e
                        inputLabel.Text += "e^(";
                        break;
                    case 'j': // log
                        inputLabel.Text += "log(";
                        break;
                    case 'k': // ln
                        inputLabel.Text += "ln(";
                        break;

                    // Misc
                    case 'l': // .
                        inputLabel.Text += ".";
                        break;
                    case 'z': // (-)
                        inputLabel.Text += "(-";
                        break;
                    case 'x': // (
                        inputLabel.Text += "(";
                        break;
                    case 'c': // )
                        inputLabel.Text += ")";
                        break;
                }

            }
        }
        public void setInput(string latestInput)
        {
            inputLabel.Text = inputLabel.Text + latestInput;
        }
        private void buttonLabelUpdateTimer_Tick(object sender, EventArgs e)
        {
            if (inputLabel.Text.Equals(""))
            {
                inputLabel.Text = "Empty...";
            }

            if ((Control.ModifierKeys & Keys.Alt) == Keys.Alt)
            {
                buttonMode = 1;
            }
            else if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)
            {
                buttonMode = 2;
            }
            else
            {
                buttonMode = 0;
            }
            switch (buttonMode)
            {
                case 0:
                    button1.Text = "1";
                    button2.Text = "2";
                    button3.Text = "3";
                    button4.Text = "4";
                    button5.Text = "5";
                    button6.Text = "6";
                    button7.Text = "7";
                    button8.Text = "8";
                    button9.Text = "9";
                    button0.Text = "0";
                    buttonDecimal.Text = ".";
                    buttonNegative.Text = "(-)";
                    buttonE.Text = "e^()";
                    buttonLog.Text = "Log()";
                    buttonAlt.Text = "Alt";
                    buttonAlpha.Text = "Alpha";
                    buttonOpenPara.Text = "(";
                    buttonClosePara.Text = ")";
                    buttonExponent.Text = "^";
                    buttonSin.Text = "Sin()";
                    buttonCos.Text = "Cos()";
                    buttonTan.Text = "Tan()";
                    buttonEnter.Text = "Enter";
                    buttonClear.Text = "Clear";
                    buttonDelete.Text = "Delete";
                    buttonAdd.Text = "+";
                    buttonSubtract.Text = "-";
                    buttonMultiply.Text = "×";
                    buttonDivide.Text = "÷";
                    break;
                case 1:
                    button1.Text = "1";
                    button2.Text = "2";
                    button3.Text = "3";
                    button4.Text = "4";
                    button5.Text = "5";
                    button6.Text = "6";
                    button7.Text = "7";
                    button8.Text = "8";
                    button9.Text = "9";
                    button0.Text = "0";
                    buttonDecimal.Text = ".";
                    buttonNegative.Text = "(-)";
                    buttonE.Text = "e^()";
                    buttonLog.Text = "ln()";
                    buttonAlt.Text = "Alt";
                    buttonAlpha.Text = "Alpha";
                    buttonOpenPara.Text = "(";
                    buttonClosePara.Text = ")";
                    buttonExponent.Text = "√()";
                    buttonSin.Text = "ArcSin()";
                    buttonCos.Text = "ArcCos()";
                    buttonTan.Text = "ArcTan()";
                    buttonEnter.Text = "Enter";
                    buttonClear.Text = "Clear";
                    buttonDelete.Text = "Delete";
                    buttonAdd.Text = "+";
                    buttonSubtract.Text = "-";
                    buttonMultiply.Text = "×";
                    buttonDivide.Text = "÷";
                    break;
                case 2:
                    button1.Text = "1";
                    button2.Text = "2";
                    button3.Text = "3";
                    button4.Text = "4";
                    button5.Text = "5";
                    button6.Text = "6";
                    button7.Text = "7";
                    button8.Text = "8";
                    button9.Text = "9";
                    button0.Text = "0";
                    buttonDecimal.Text = ".";
                    buttonNegative.Text = "(-)";
                    buttonE.Text = "e^()";
                    buttonLog.Text = "ln()";
                    buttonAlt.Text = "AltLock";
                    buttonAlpha.Text = "Alpha";
                    buttonOpenPara.Text = "(";
                    buttonClosePara.Text = ")";
                    buttonExponent.Text = "√()";
                    buttonSin.Text = "Sec()";
                    buttonCos.Text = "Csc()";
                    buttonTan.Text = "Cot()";
                    buttonEnter.Text = "Enter";
                    buttonClear.Text = "Clear";
                    buttonDelete.Text = "Delete";
                    buttonAdd.Text = "+";
                    buttonSubtract.Text = "-";
                    buttonMultiply.Text = "×";
                    buttonDivide.Text = "÷";
                    break;
            }

            debugLabel1.Text = latestInputIndexInt.ToString();
            debugLabel2.Text = "";
            //debugLabel2.Text = latestInputsList[latestInputIndexInt];
        }

        private void buttonExponent_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("f"); //^
                        break;
                    case 1:
                        addInput("g"); //sqrt(
                        break;
                    case 2:
                        addInput("g"); //sqrt(
                        break;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("@"); //all "2"
                        break;
                    case 1:
                        addInput("@");
                        break;
                    case 2:
                        addInput("@");
                        break;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("}"); //all "4"
                        break;
                    case 1:
                        addInput("}");
                        break;
                    case 2:
                        addInput("}");
                        break;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("%"); //all "5"
                        break;
                    case 1:
                        addInput("%");
                        break;
                    case 2:
                        addInput("%");
                        break;
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("_"); //all "7"
                        break;
                    case 1:
                        addInput("_");
                        break;
                    case 2:
                        addInput("_");
                        break;
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("?"); //all "8"
                        break;
                    case 1:
                        addInput("?");
                        break;
                    case 2:
                        addInput("?");
                        break;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            switch (buttonMode)
            {
                case 0:
                    addInput("!");
                    break;
                case 1:
                    addInput("!");
                    break;
                case 2:
                    addInput("!");
                    break;
            }
        }

        private void button0_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("}");
                        break;
                    case 1:
                        addInput("}");
                        break;
                    case 2:
                        addInput("}");
                        break;
                }
            }
        }

        private void buttonDecimal_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("l"); //all "."
                        break;
                    case 1:
                        addInput("l");
                        break;
                    case 2:
                        addInput("l");
                        break;
                }
            }
        }

        private void buttonNegative_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("z"); //all "(-)"
                        break;
                    case 1:
                        addInput("z");
                        break;
                    case 2:
                        addInput("z");
                        break;
                }
            }
        }

        private void buttonLog_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("j"); //Log(
                        break;
                    case 1:
                        addInput("k"); //Ln(
                        break;
                    case 2:
                        addInput("k"); //Ln(
                        break;
                }
            }
        }

        private void buttonAlt_Click(object sender, EventArgs e)
        {

        }

        private void buttonAlpha_Click(object sender, EventArgs e)
        {

        }

        private void buttonOpenPara_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("x"); //all "("
                        break;
                    case 1:
                        addInput("x");
                        break;
                    case 2:
                        addInput("x");
                        break;
                }
            }
        }

        private void buttonClosePara_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("c"); //all ")"
                        break;
                    case 1:
                        addInput("c");
                        break;
                    case 2:
                        addInput("c");
                        break;
                }
            }
        }

        private void buttonSin_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("q"); //sin(
                        break;
                    case 1:
                        addInput("r"); //arcsin(
                        break;
                    case 2:
                        addInput("i"); //sec(
                        break;
                }
            }
        }

        private void buttonCos_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("w"); //cos(
                        break;
                    case 1:
                        addInput("t"); //
                        break;
                    case 2:
                        addInput("u"); //
                        break;
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            inputLabel.Text = "Empty...";
            inputTrueLabel.Text = "";
            latestInputIndexInt = 0; //resets the latestInputsList and Index
            inputString = "";
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(inputTrueLabel.Text))
            {
                inputTrueLabel.Text = inputTrueLabel.Text.Substring(0, inputTrueLabel.Text.Length - 1);
            }

            updateInputLabelText();
        }



        private void buttonE_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("h"); //all e^(
                        break;
                    case 1:
                        addInput("h");
                        break;
                    case 2:
                        addInput("h");
                        break;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("#"); //all 3
                        break;
                    case 1:
                        addInput("#");
                        break;
                    case 2:
                        addInput("#");
                        break;
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput(">"); //all 6
                        break;
                    case 1:
                        addInput(">");
                        break;
                    case 2:
                        addInput(">");
                        break;
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("{"); //all 9
                        break;
                    case 1:
                        addInput("{");
                        break;
                    case 2:
                        addInput("{");
                        break;
                }
            }
        }

        private void buttonTan_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("e"); //tan(
                        break;
                    case 1:
                        addInput("y"); //atan(
                        break;
                    case 2:
                        addInput("o"); //cot(
                        break;
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("p"); //all +
                        break;
                    case 1:
                        addInput("p");
                        break;
                    case 2:
                        addInput("p");
                        break;
                }
            }
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("s"); //all /
                        break;
                    case 1:
                        addInput("s");
                        break;
                    case 2:
                        addInput("s");
                        break;
                }
            }
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("d"); //all *
                        break;
                    case 1:
                        addInput("d");
                        break;
                    case 2:
                        addInput("d");
                        break;
                }
            }
        }

        private void buttonSubtract_Click(object sender, EventArgs e)
        {
            {
                switch (buttonMode)
                {
                    case 0:
                        addInput("a"); //all -
                        break;
                    case 1:
                        addInput("a");
                        break;
                    case 2:
                        addInput("a");
                        break;
                }
            }
        }


        private void buttonEnter_Click(object sender, EventArgs e)
        {



        }

        
    }
}