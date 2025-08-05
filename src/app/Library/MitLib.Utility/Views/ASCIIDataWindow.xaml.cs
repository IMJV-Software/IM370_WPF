// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ASCIIDataWindow.xaml.cs" company="MIT">
//
// </copyright>
// <summary>
//   Interaction logic for ASCIIDataWindow.xaml
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Utility.Views
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Windows;

    /// <summary>
    /// Interaction logic for ASCIIDataWindow.xaml
    /// </summary>
    [Export]
    public partial class ASCIIDataWindow : Window
    {
        #region Fields

        private const int base10 = 10;
        private char[] cHexa = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };

        private string[] asciidefault = {"NUL","SOH","STX","ETX","EOT","ENQ","ACK","BEL","BS","HT",
                                 "LF","VT","FF","CR","SO","SI","DLE","DE1","DEC2","DEC3",
                                 "DC4","NAK","SYN","ETB","CAN","EM","SUB","ESC","FS","GS",
                                 "RS","US","SP"};

        #endregion Fields

        public ASCIIDataWindow()
        {
            InitializeComponent();
            asciigrid.ItemsSource = GetData();
        }

        #region Private function

        private List<ASCIIData> GetData()
        {
            List<ASCIIData> ASCIIList = new List<ASCIIData>();
            for (int i = 0; i < 256; i++)
            {
                ASCIIData data = new ASCIIData();

                data.Decimal = i.ToString();
                data.Binary = DecimalToBase(i, 2).PadLeft(8, '0');
                data.Octal = DecimalToBase(i, 8).PadLeft(3, '0');
                data.Hex = DecimalToBase(i, 16).PadLeft(2, '0');
                if ((i >= 0) && (i <= 32))
                {
                    data.ASCII = asciidefault[i];
                }
                else if (i == 127)
                {
                    data.ASCII = "DEL";
                }
                else
                {
                    data.ASCII = string.Format("{0}", (char)i);
                }

                ASCIIList.Add(data);
            }
            return ASCIIList;
        }

        /// <summary>
        /// DecimalToBase
        /// </summary>
        /// <param name="iDec"></param>
        /// <param name="numbase"></param>
        /// <returns></returns>
        private string DecimalToBase(int iDec, int numbase)
        {
            string strBin = "";
            int[] result = new int[32];
            int MaxBit = 32;
            for (; iDec > 0; iDec /= numbase)
            {
                int rem = iDec % numbase;
                result[--MaxBit] = rem;
            }
            for (int i = 0; i < result.Length; i++)
                if ((int)result.GetValue(i) >= 10)
                    strBin += cHexa[(int)result.GetValue(i) % 10];
                else
                    strBin += result.GetValue(i);
            strBin = strBin.TrimStart(new char[] { '0' });
            return strBin;
        }

        #endregion Private function
    }

    /// <summary>
    ///  ASCIIData class
    /// </summary>
    public class ASCIIData
    {
        /// <summary>
        ///
        /// </summary>
        public ASCIIData()
        {
            this.Decimal = "";
            this.Binary = "";
            this.Octal = "";
            this.Hex = "";
            this.ASCII = "";
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="copyFrom"></param>
        public ASCIIData(ASCIIData copyFrom)
        {
            this.Decimal = copyFrom.Decimal;
            this.Binary = copyFrom.Binary;
            this.Octal = copyFrom.Octal;
            this.Hex = copyFrom.Hex;
            this.ASCII = copyFrom.ASCII;
        }

        public string Decimal { get; set; }
        public string Binary { get; set; }
        public string Octal { get; set; }
        public string Hex { get; set; }
        public string ASCII { get; set; }
    }
}