using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace MitSupportApp
{
    public partial class Form1 : Form
    {
        public string TableName = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "mdb files (*.mdb)|*.mdb|.h files (*.h)|*.h";

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBox_LoadFile.Text = dialog.FileName;
            }

            if (textBox_LoadFile.Text == "")
            {
                MessageBox.Show("Empty Database File Name! Please Select Database file name!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string fileExt = Path.GetExtension(dialog.FileName);
            if (fileExt == ".mdb")
            {
                btnConvertTable.Enabled = true;
                btnConvertGemcpp.Enabled = false;
                cboTable.Items.Clear();
                List<string> Tables = GetTables(textBox_LoadFile.Text);
                foreach (string table in Tables)
                {
                    cboTable.Items.Add(table);
                }
                cboTable.SelectedIndex = 0;
            }
            else if (fileExt == ".h")
            {
                cboTable.Items.Clear();
                btnConvertTable.Enabled = false;
                btnConvertGemcpp.Enabled = true;
            }
            else
            {
                btnConvertTable.Enabled = false;
                btnConvertGemcpp.Enabled = false;
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            DialogResult result;
            string msg;

            if (textBox_LoadFile.Text == "")
            {
                MessageBox.Show("Empty Database File Name! Please Load Database file name!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cboTable.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Empty Table Item Name! Please Select Table Item Name from Combo Box!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            msg = string.Format("Do You Want to Convert Database Table [{0}] to [{1}Dto.cs] File!", cboTable.SelectedItem, GetName(cboTable.SelectedItem.ToString()));
            result = MessageBox.Show(msg, "Confirmation!!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                // Closes the parent form.
                return;
            }

            List<ColumnData> coldata = new List<ColumnData>();
            coldata = GetColumnData();

            TableName = GetName(cboTable.SelectedItem.ToString());
            string filename = "";
            //create Database table .cs file
            filename = CreateDatabaseTableFile(TableName, coldata);
            msg = string.Format("Converted database table File[{0}] is successful!", filename);
            MessageBox.Show(msg, "SuccessFul Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Get the table name from database table
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static List<string> GetTables(string file)
        {
            System.Data.DataTable tables;
            using (System.Data.OleDb.OleDbConnection connection = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + file))
            {
                connection.Open();
                tables = connection.GetOleDbSchemaTable(System.Data.OleDb.OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
            }
            System.Collections.Generic.List<string> Tables = new System.Collections.Generic.List<string>();
            for (int i = 0; i < tables.Rows.Count; i++)
            {
                Tables.Add(tables.Rows[i][2].ToString());
            }
            return Tables;
        }

        /// <summary>
        /// Get column name ans Column Type
        /// </summary>
        /// <returns></returns>
        public List<ColumnData> GetColumnData()
        {
            List<ColumnData> coldata = new List<ColumnData>();
            OleDbConnection cn = new OleDbConnection();
            OleDbCommand cmd = new OleDbCommand();
            DataTable schemaTable;
            OleDbDataReader myReader;

            //Open a connection to the SQL Server Northwind database.
            string contString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source= " + textBox_LoadFile.Text;
            cn.ConnectionString = contString;
            cn.Open();

            //Retrieve records from the Employees table into a DataReader.
            cmd.Connection = cn;
            cmd.CommandText = "SELECT * FROM [" + cboTable.SelectedItem + "]";
            myReader = cmd.ExecuteReader(CommandBehavior.KeyInfo);
            //Retrieve column schema into a DataTable.
            schemaTable = myReader.GetSchemaTable();

            //For each field in the table...
            foreach (DataRow myField in schemaTable.Rows)
            {
                //For each property of the field...
                ColumnData _coldata = new ColumnData();
                foreach (DataColumn myProperty in schemaTable.Columns)
                {
                    //Display the field name and value.
                    // Console.WriteLine(myProperty.ColumnName + " = " + myField[myProperty].ToString());
                    if (myProperty.ColumnName == "ColumnName")
                    {
                        _coldata.ColumnName = myField[myProperty].ToString();
                    }
                    if (myProperty.ColumnName == "DataType")
                    {
                        _coldata.DataType = myField[myProperty].ToString();
                    }
                }
                coldata.Add(_coldata);
            }

            //Always close the DataReader and connection.
            myReader.Close();
            cn.Close();

            return coldata;
        }

        /// <summary>
        /// Create database table .cs file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="coldatalist"></param>
        public string CreateDatabaseTableFile(string tablename, List<ColumnData> coldatalist)
        {
            string strText = "";
            string filename = "";
            string currentdirpath = System.IO.Directory.GetCurrentDirectory();
            filename = string.Format("{0}\\{1}Dto.cs", currentdirpath, tablename);
            string filenameenum = string.Format("{0}\\{1}Enum.cs", currentdirpath, tablename);

            // Create a writer and open the file:
            StreamWriter fp;
            StreamWriter fp1;
            fp = new StreamWriter(filename);
            fp1 = new StreamWriter(filenameenum);

            //Header

            fp.WriteLine("//--------------------------------------------------------------------------------------------------------------------");
            strText = string.Format("//<copyright file=\"{0}Dto.cs\" company= \"MIT\">", tablename);
            fp.WriteLine(strText);
            fp.WriteLine("//");
            fp.WriteLine("// </copyright>");
            fp.WriteLine("// <summary>");
            strText = string.Format("//   The {0}Dto is used to transfer the information from the {1}Table to the application.", tablename, tablename);
            fp.WriteLine(strText);
            fp.WriteLine("// </summary>");
            fp.WriteLine("// --------------------------------------------------------------------------------------------------------------------");

            fp.WriteLine();
            fp.WriteLine("namespace MitLib.Infrastructure.Data");
            fp.WriteLine("{");//{
            fp.WriteLine("\t/// <summary>");
            strText = string.Format("\t///  The {0}Dto is used to transfer the information from the {1}Table to the application.", tablename, tablename);
            fp.WriteLine(strText);
            strText = string.Format("\t///[Total Column in Table = \"{0}\")]", coldatalist.Count.ToString());
            fp.WriteLine(strText);
            fp.WriteLine("\t/// </summary>");
            fp.WriteLine("");

            fp1.WriteLine("//--------------------------------------------------------------------------------------------------------------------");
            strText = string.Format("//<copyright file=\"{0}Enum.cs\" company= \"MIT\">", tablename);
            fp1.WriteLine(strText);
            fp1.WriteLine("//");
            fp1.WriteLine("// </copyright>");
            fp1.WriteLine("// <summary>");
            strText = string.Format("//   The {0}Enum is used to transfer the information from the {1}Table to the application.", tablename, tablename);
            fp1.WriteLine(strText);
            fp1.WriteLine("// </summary>");
            fp1.WriteLine("// --------------------------------------------------------------------------------------------------------------------");

            fp1.WriteLine();
            fp1.WriteLine("namespace MitLib.InfrastructureModules.Data");
            fp1.WriteLine("{");//{
            fp1.WriteLine("\t/// <summary>");
            strText = string.Format("\t///  The {0}Enum is used to transfer the information from the {1}Table to the application.", tablename, tablename);
            fp1.WriteLine(strText);
            strText = string.Format("\t///[Total Column in Table = \"{0}\")]", coldatalist.Count.ToString());
            fp1.WriteLine(strText);
            fp1.WriteLine("\t/// </summary>");
            fp1.WriteLine("");

            strText = string.Format("\t[Table(Name = \"{0}\")]", cboTable.SelectedItem.ToString());
            fp.WriteLine(strText);
            strText = string.Format("\tpublic class {0}Dto", tablename);
            fp.WriteLine(strText);
            fp.WriteLine("\t{");
            fp.WriteLine("\t\t#region Public Properties");
            fp.WriteLine("");

            strText = string.Format("\tpublic enum {0}Enum", tablename);
            fp1.WriteLine(strText);
            fp1.WriteLine("\t{");
            fp1.WriteLine("");

            bool bfirestdata = false;
            foreach (ColumnData cdata in coldatalist)
            {
                fp.WriteLine("\t\t/// <summary>");
                string strcolName = GetName(cdata.ColumnName);

                strText = string.Format("\t\t{0},", strcolName);
                fp1.WriteLine(strText);

                strText = string.Format("\t\t/// Gets or sets the {0}.", cdata.ColumnName);
                fp.WriteLine(strText);
                fp.WriteLine("\t\t/// </summary>");

                if (!bfirestdata)
                {
                    bfirestdata = true;
                    strText = string.Format("\t\t[Column(Name = \"{0}\", IsPrimaryKey = true)]", cdata.ColumnName);
                }
                else
                {
                    strText = string.Format("\t\t[Column(Name = \"{0}\")]", cdata.ColumnName);
                }
                fp.WriteLine(strText);

                string strdataType = "";
                if (cdata.DataType == "System.DateTime")
                {
                    //strdataType= "DateTime";
                    strdataType = "string"; //To fix format
                }
                else if (cdata.DataType == "System.Int16")
                {
                    strdataType = "short";
                }
                else if (cdata.DataType == "System.Int32")
                {
                    strdataType = "int";
                }
                else if (cdata.DataType == "System.Double")
                {
                    strdataType = "double";
                }
                else if (cdata.DataType == "System.Boolean")
                {
                    strdataType = "bool";
                }
                else if (cdata.DataType == "System.Int64")
                {
                    strdataType = "long";
                }
                else
                {
                    strdataType = "string";
                }
                strText = string.Format("\t\tpublic {0} {1} {{ get; set; }}", strdataType, strcolName);
                fp.WriteLine(strText);
                fp.WriteLine();
            }

            fp.WriteLine();
            fp.WriteLine("\t\t#endregion Public Properties");
            fp.WriteLine("\t}");//}
            fp.WriteLine("}");//}

            fp1.WriteLine("\t};");//}
            fp1.WriteLine("}");//}

            // Close the stream:
            fp.Close();
            fp1.Close();
            return filename;
        }

        /// <summary>
        /// Get name without space between words
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string GetName(string name)
        {
            string strName = "";
            strName = name.Replace("-", "");
            strName = strName.Replace(" ", "");
            strName = strName.Replace("/", "");
            strName = strName.Replace("1", "One");
            strName = strName.Replace("2", "Two");
            strName = strName.Replace("3", "Three");
            strName = strName.Replace("4", "Four");
            strName = strName.Replace("5", "Five");
            strName = strName.Replace("6", "Six");
            strName = strName.Replace("7", "Seven");
            strName = strName.Replace("8", "Eight");
            strName = strName.Replace("9", "Nine");
            strName = strName.Replace("0", "Zero");

            return strName;
        }

        /// <summary>
        /// column data class
        /// </summary>
        public class ColumnData
        {
            public string ColumnName { get; set; }
            public string DataType { get; set; }

            public ColumnData()
            {
            }
        }

        private void btnConvertGemcpp_Click(object sender, EventArgs e)
        {
            List<GemCppData> datalist = new List<GemCppData>();
            datalist = ReadfromGemcppbaseFile(textBox_LoadFile.Text);
            string filename = CreateGemcppFile(datalist);
            string msg = string.Format("Converted gemcppbsae File[{0}] is successful!", filename);
            MessageBox.Show(msg, "SuccessFul Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public List<GemCppData> ReadfromGemcppbaseFile(string filename)
        {
            List<GemCppData> datalist = new List<GemCppData>();

            StreamReader objReader = new StreamReader(filename);
            string textLine = string.Empty;
            string[] splitLine;
            int iEmptyLineCnt = 0;

            try
            {
                do
                {
                    textLine = objReader.ReadLine();

                    if (!string.IsNullOrEmpty(textLine))
                    {
                        iEmptyLineCnt = 0;
                        string field1 = "";
                        string field2 = "";
                        splitLine = textLine.Split(' ');
                        if (splitLine.Length == 3)
                        {
                            field1 = splitLine[1].Trim();
                            field2 = splitLine[2].Trim();
                            datalist.Add(new GemCppData(field1, field2));
                        }
                    }
                    else
                    {
                        iEmptyLineCnt++;
                        if (iEmptyLineCnt > 5)
                        {
                            iEmptyLineCnt = 0;
                            break;
                        }
                    }
                } while (objReader.Peek() != -1);
                objReader.Close();

                return datalist;
            }
            catch
            {
                string msg = string.Format("Error:Read lot file error:[{0}]!", filename);
                MessageBox.Show(msg, "Error:", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
        }

        /// <summary>
        /// Create database table .cs file
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="coldatalist"></param>
        public string CreateGemcppFile(List<GemCppData> datalist)
        {
            string strText = "";
            string filename = "";
            string currentdirpath = System.IO.Directory.GetCurrentDirectory();
            filename = string.Format("{0}\\gemcppbase.cs", currentdirpath);

            // Create a writer and open the file:
            StreamWriter fp;
            fp = new StreamWriter(filename);

            //Header

            fp.WriteLine("//--------------------------------------------------------------------------------------------------------------------");
            strText = string.Format("//<copyright file=\"gemcppbase.cs\" company= \"MIT\">");
            fp.WriteLine(strText);
            fp.WriteLine("//");
            fp.WriteLine("// </copyright>");
            fp.WriteLine("// <summary>");
            strText = string.Format("//   The gemcppbase.cs is used to send secsgem data to host.");
            fp.WriteLine(strText);
            fp.WriteLine("// </summary>");
            fp.WriteLine("// --------------------------------------------------------------------------------------------------------------------");

            fp.WriteLine();
            fp.WriteLine("namespace MitLib.Infrastructure.Data");
            fp.WriteLine("{");//{
            fp.WriteLine("\t/// <summary>");
            strText = string.Format("\t///  The gemcppbase.cs is used to send secsgem data to host");
            fp.WriteLine(strText);
            fp.WriteLine("\t/// </summary>");
            fp.WriteLine("");

            strText = string.Format("\t public class Gemcppbase");
            fp.WriteLine(strText);
            fp.WriteLine("\t{");
            fp.WriteLine("\t\t#region Public constant Field");
            fp.WriteLine("");
            foreach (GemCppData cdata in datalist)
            {
                strText = string.Format("\t\tpublic const int {0} =  {1};", cdata.DataName, cdata.DatValue);
                fp.WriteLine(strText);
                fp.WriteLine();
            }

            fp.WriteLine();
            fp.WriteLine("\t\t#endregion Public data Field");
            fp.WriteLine("\t}");//}
            fp.WriteLine("}");//}

            // Close the stream:
            fp.Close();
            return filename;
        }
    }

    public class GemCppData
    {
        public string DataName { get; set; }
        public string DatValue { get; set; }

        public GemCppData(string dataname, string datavalue)
        {
            DataName = dataname;
            DatValue = datavalue;
        }
    }
}