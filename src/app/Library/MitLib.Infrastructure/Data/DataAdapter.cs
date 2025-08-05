// --------------------------------------------------------------------------------------------------------------------
// <copyright file="DataAdapter.cs" company="">
//
// </copyright>
// <summary>
//   The database adapter.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MitLib.Infrastructure.Data
{
    using MitLib.Infrastructure.Behavior;
    using MitLib.Infrastructure.Logging;
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.OleDb;
    using System.Globalization;
    using System.Reflection;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    /// The database adapter.
    /// </summary>
    /// <typeparam name="T">
    /// </typeparam>
    public class DatabaseAdapter<T>
    //where T : new()
    {
        #region Fields

        /// <summary>
        /// The _primary key.
        /// </summary>
        //private readonly string primaryKey;
        private string primaryKey;

        /// <summary>
        /// This is orgiginal primary key name
        /// </summary>
        private string primaryKeyorg;

        /// <summary>
        /// The _primary key value.
        /// </summary>
        private object primarykeyvalue;

        /// <summary>
        /// The _secondary key.
        /// </summary>
        private string secondaryKey;

        /// <summary>
        /// The _secondary key value.
        /// </summary>
        private string secondarykeyvalue;

        /// <summary>
        /// orderByKey name
        /// </summary>
        private string _orderByColumn;

        public string OrderByColumn
        {
            get { return _orderByColumn; }
            set { _orderByColumn = value; }
        }
        
        
        private string columnName;

        /// <summary>
        /// The _property dict.
        /// </summary>
        private readonly Dictionary<string, PropertyAttributes> propertyDict;

        /// <summary>
        /// The _table name.
        /// </summary>
        private readonly string tableName;

        private List<string> ColumnNameListInTable = new List<string>();

        #endregion Fields

        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseAdapter{T}"/> class.
        /// </summary>
        public DatabaseAdapter()
        {
            this.propertyDict = new Dictionary<string, PropertyAttributes>();
            Type type = typeof(T);
            this.primaryKey = null;
            this.tableName = null;

            var tableAttribute = (TableAttribute)Attribute.GetCustomAttribute(type, typeof(TableAttribute));
            if (tableAttribute != null)
            {
                this.tableName = tableAttribute.Name;
            }

            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo propertyInfo in properties)
            {
                var attributes = (ColumnAttribute[])propertyInfo.GetCustomAttributes(typeof(ColumnAttribute), false);
                foreach (ColumnAttribute attribute in attributes)
                {
                    var propertyAttributes = new PropertyAttributes(propertyInfo, attribute);
                    if (propertyInfo.PropertyType.IsEnum && attribute.MapEnum)
                    {
                        propertyAttributes.Mapper = this.GetMapperForType(propertyInfo.PropertyType);
                    }

                    this.propertyDict.Add(attribute.Name, propertyAttributes);
                    if (attribute.IsPrimaryKey)
                    {
                        this.primaryKey = attribute.Name;
                        this.primaryKeyorg = attribute.Name;
                    }
                }
            }
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// Gets the primary key name.
        /// </summary>
        public string PrimaryKeyName
        {
            get
            {
                return this.primaryKey;
            }

            set
            {
                this.primaryKey = value;
            }
        }

        /// <summary>
        /// Primary Key Value
        /// </summary>
        public object PrimaryKeyValue
        {
            get
            {
                return this.primarykeyvalue;
            }

            set
            {
                this.primarykeyvalue = value;
            }
        }

        /// <summary>
        /// Gets the secondary key name.
        /// </summary>
        public string SecondaryKeyName
        {
            get
            {
                return this.secondaryKey;
            }

            set
            {
                this.secondaryKey = value;
            }
        }

        /// <summary>
        /// secondary Key Value
        /// </summary>
        public string SecondaryKeyValue
        {
            get
            {
                return this.secondarykeyvalue;
            }

            set
            {
                this.secondarykeyvalue = value;
            }
        }

        /// <summary>
        /// Gets the primary key name.
        /// </summary>
        public string PrimaryKeyNameOrg
        {
            get
            {
                return this.primaryKeyorg;
            }

            set
            {
                this.primaryKeyorg = value;
            }
        }

        public string ColumnName
        {
            get
            {
                return this.columnName;
            }

            set
            {
                this.columnName = value;
            }
        }

        /// <summary>
        /// Gets the select all string.
        /// </summary>
        public string SelectAllString
        {
            get
            {
                string sqlCmd;
                if (!String.IsNullOrEmpty(this.OrderByColumn))
                {
                    sqlCmd = String.Format(CultureInfo.InvariantCulture, "select * from [{0}] order by [{1}];", this.TableName, this.OrderByColumn);
                }
                else
                {
                    sqlCmd = String.Format(CultureInfo.InvariantCulture, "select * from [{0}];", this.TableName);
                }
                return sqlCmd;
            }
        }

        /// <summary>
        /// Gets the select string.
        /// </summary>
        public string SelectString
        {
            get
            {
                string sqlCmd;
                if (!String.IsNullOrEmpty(this.OrderByColumn))
                {
                    sqlCmd = String.Format(
                    "select * from [{0}] where [{1}] = @{2} order by [{3}];",
                    this.TableName,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name,
                    this.OrderByColumn);
                }
                else
                {
                    sqlCmd = String.Format(
                    "select * from [{0}] where [{1}] = @{2};",
                    this.TableName,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
                }

                return sqlCmd;
            }
        }

        public string SelectColumn
        {
            get
            {
                return String.Format("select [{0}] from [{1}]", ColumnName, TableName);
            }
        }

        /// <summary>
        /// Gets the delete string.
        /// </summary>
        public string DeleteString
        {
            get
            {
                return String.Format(
                    "delete from [{0}] where [{1}] = @{2};",
                    this.TableName,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
            }
        }

        /// <summary>
        /// Gets the add string.
        /// </summary>
        public string AddString
        {
            get
            {
                return String.Format(
                    "insert into [{0}] ([{1}]) values ([{2}]);",
                    this.TableName,
                    this.PrimaryKeyName,
                    this.PrimaryKeyValue);
            }
        }

        /// <summary>
        /// Gets the table name.
        /// </summary>
        public string TableName
        {
            get
            {
                return this.tableName;
            }
        }

        /// <summary>
        /// Gets the update string.
        /// </summary>
        public string UpdateString
        {
            get
            {
                string setString = String.Empty;
                bool isFirst = true;
                foreach (string columnName in this.propertyDict.Keys)
                {
                    if (columnName == this.PrimaryKeyName)
                    {
                        continue;
                    }

                    PropertyAttributes propertyInfo = this.propertyDict[columnName];
                    if (!isFirst)
                    {
                        setString += ", ";
                    }

                    isFirst = false;
                    setString += String.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name);
                }

                return String.Format(
                    "update [{0}] set {1} where [{2}] = @{3};",
                    this.TableName,
                    setString,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
            }
        }

        /// <summary>
        /// Gets the update string for Two Key Name.
        /// </summary>
        public string UpdateStringForTwoKeyName
        {
            get
            {
                string setString = String.Empty;
                bool isFirst = true;
                foreach (string columnName in this.propertyDict.Keys)
                {
                    if (columnName == this.PrimaryKeyName)
                    {
                        continue;
                    }

                    PropertyAttributes propertyInfo = this.propertyDict[columnName];
                    if (!isFirst)
                    {
                        setString += ", ";
                    }

                    isFirst = false;
                    setString += String.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name);
                }

                return String.Format(
                    "update [{0}] set {1} where [{2}] = @{3} and [{4}] = @{5};",
                    this.TableName,
                    setString,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name,
                    this.SecondaryKeyName,
                    this.SecondaryKeyValue);
            }
        }

        /// <summary>
        /// Gets the add item string.
        /// </summary>
        public string AddItemString
        {
            get
            {
                string setString = String.Empty;
                string columnString = String.Empty;
                bool isFirst = true;
                foreach (string columnName in this.propertyDict.Keys)
                {
                    // if (columnName == this.PrimaryKeyName)
                    // {
                    //     continue;
                    // }

                    PropertyAttributes propertyInfo = this.propertyDict[columnName];
                    if (!isFirst)
                    {
                        setString += ", ";
                        columnString += ", ";
                    }

                    isFirst = false;
                    setString += String.Format("@{0}", propertyInfo.PropertyInfo.Name);
                    columnString += String.Format("[{0}]", columnName);
                }

                return String.Format(
                    "insert into [{0}] ({1}) values ({2});",
                    this.TableName,
                    columnString,
                    setString);
            }
        }

        #endregion Public Properties

        #region Public Methods and Operators

        /// <summary>
        /// The add parameters.
        /// </summary>
        /// <param name="cmd">
        /// The cmd.
        /// </param>
        /// <param name="obj">
        /// The obj.
        /// </param>
        public void AddParameters(OleDbCommand cmd, T obj)
        {
            var regex = new Regex(@"@(\w+)");
            Match match = regex.Match(cmd.CommandText);
            while (match.Success)
            {
                string parName = match.Groups[1].Value;
                match = match.NextMatch();
                foreach (string columnName in this.propertyDict.Keys)
                {
                    if (this.propertyDict[columnName].PropertyInfo.Name == parName)
                    {
                        PropertyAttributes propertyInfo = this.propertyDict[columnName];
                        object value = propertyInfo.PropertyInfo.GetValue(obj, null);
                        cmd.Parameters.AddWithValue("@" + parName, value ?? DBNull.Value);

                        // once found, break the foreach to proceed with next data
                        //break;
                    }
                }
            }
        } //Jannex To Be Remove

        ///// <summary>
        ///// Add database single row
        ///// </summary>
        ///// <returns></returns>
        //public string GetAddRowString()
        //{
        //    string setString = string.Empty;
        //    string columnString = string.Empty;
        //    StringBuilder setStringBuilder = new StringBuilder();
        //    StringBuilder columnStringBuidler = new StringBuilder();
        //    foreach (string columnName in this.propertyDict.Keys)
        //    {
        //        // if (columnName == this.PrimaryKeyName)
        //        // {
        //        //     continue;
        //        // }

        //        PropertyAttributes propertyInfo = this.propertyDict[columnName];

        //        setStringBuilder.Append(string.Format("@{0}", propertyInfo.PropertyInfo.Name)).Append(",");
        //        columnStringBuidler.Append(string.Format("[{0}]", columnName)).Append(",");

        //    }
        //    setString = setStringBuilder.ToString().TrimEnd(new char[] { ',' });
        //    columnString = columnStringBuidler.ToString().TrimEnd(new char[] { ',' });

        //    return string.Format(
        //        "insert into [{0}] ({1}) values ({2});",
        //        this.TableName,
        //        columnString,
        //        setString);
        //}

        public string[] GetAddRowString()
        {
            int propcount = propertyDict.Count;
            int setCount = (int)Math.Ceiling((double)propcount / 100);
            StringBuilder[] setStringBuilders = new StringBuilder[setCount];
            StringBuilder[] columnStringBuilders = new StringBuilder[setCount];
            string[] setStrings = new string[setCount];
            string[] columnStrings = new string[setCount];
            for (int i = 0; i < setCount; i++)
            {
                setStringBuilders[i] = new StringBuilder();
                columnStringBuilders[i] = new StringBuilder();
                setStrings[i] = String.Empty;
                columnStrings[i] = String.Empty;
            }

            int count = 0;
            foreach (string columnName in this.propertyDict.Keys)
            {
                int index = (int)((double)count / 100);

                PropertyAttributes propertyInfo = this.propertyDict[columnName];

                if (index == 0)
                {
                    setStringBuilders[index].Append(String.Format("@{0}", propertyInfo.PropertyInfo.Name)).Append(",");
                    columnStringBuilders[index].Append(String.Format("[{0}]", columnName)).Append(",");
                }
                else
                {
                    setStringBuilders[index].Append(String.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name)).Append(",");
                }

                count++;
            }
            string[] resultstr = new string[setCount];
            for (int i = 0; i < setCount; i++)
            {
                setStrings[i] = setStringBuilders[i].ToString().TrimEnd(new char[] { ',' });
                if (i == 0)
                {
                    columnStrings[i] = columnStringBuilders[i].ToString().TrimEnd(new char[] { ',' });
                    resultstr[i] = String.Format(
                                "insert into [{0}] ({1}) values ({2});",
                                this.TableName,
                                columnStrings[i],
                                setStrings[i]);
                }
                else
                {
                    resultstr[i] = String.Format(
                                "update [{0}] set {1} where [{2}] = @{3};",
                                this.tableName,
                                setStrings[i],
                                this.PrimaryKeyName,
                                this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
                }
            }

            return resultstr;
        }

        /// <summary>
        /// Update database single row
        /// </summary>
        /// <returns></returns>
        public string[] GetUpdateRowString()
        {
            int propcount = propertyDict.Count;
            int setCount = (int)Math.Ceiling((double)propcount / 100);
            StringBuilder[] stringBuilders = new StringBuilder[setCount];
            string[] setStrings = new string[setCount];
            for (int i = 0; i < setCount; i++)
            {
                stringBuilders[i] = new StringBuilder();
                setStrings[i] = string.Empty;
            }

            //StringBuilder builder = new StringBuilder();
            //string setString = string.Empty;
            int count = 0;
            foreach (string columnName in this.propertyDict.Keys)
            {
                int index = (int)((double)count / 100);

                if (columnName == PrimaryKeyName)
                    continue;

                PropertyAttributes propertyInfo = this.propertyDict[columnName];

                //builder.Append(string.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name)).Append(",");
                stringBuilders[index].Append(String.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name)).Append(",");

                count++;
            }
            //setString = builder.ToString().TrimEnd(new char[] { ',' });

            string[] resultstr = new string[setCount];

            for (int i = 0; i < setCount; i++)
            {
                setStrings[i] = stringBuilders[i].ToString().TrimEnd(new char[] { ',' });
                resultstr[i] = String.Format(
                "update [{0}] set {1} where [{2}] = @{3};",
                this.tableName,
                setStrings[i],
                this.PrimaryKeyName,
                this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
            }

            //return string.Format(
            //    "update [{0}] set {1} where [{2}] = @{3};",
            //    this.tableName,
            //    setString,
            //    this.PrimaryKeyName,
            //    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);

            return resultstr;
        }

        /// <summary>
        /// Update database single column in single row
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public string GetUpdateRowString(string columnName)
        {
            string setString = string.Empty;

            PropertyAttributes propertyInfo = this.propertyDict[columnName];
            setString += String.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name);
            return String.Format(
                "update [{0}] set {1} where [{2}] = @{3};",
                this.TableName,
                setString,
                this.PrimaryKeyName,
                this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
        }

        /// <summary>
        /// Update database multiple columns in single row
        /// </summary>
        /// <param name="columnNames"></param>
        /// <returns></returns>
        public string GetUpdateRowString(params string[] columnNames)
        {
            string setString = string.Empty;
            StringBuilder builder = new StringBuilder();
            foreach (string columnName in columnNames)
            {
                PropertyAttributes propertyInfo = this.propertyDict[columnName];
                builder.Append(string.Format("[{0}] = @{1}", columnName, propertyInfo.PropertyInfo.Name)).Append(",");
            }
            setString = builder.ToString().TrimEnd(new char[] { ',' });

            return String.Format(
                "update [{0}] set {1} where [{2}] = @{3};",
                this.TableName,
                setString,
                this.PrimaryKeyName,
                this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
        }

        /// <summary>
        /// Delete database single row
        /// </summary>
        /// <returns></returns>
        public string GetDeleteString()
        {
            return String.Format(
                    "delete from [{0}] where [{1}] = @{2};",
                    this.TableName,
                    this.PrimaryKeyName,
                    this.propertyDict[this.PrimaryKeyName].PropertyInfo.Name);
        }

        /// <summary>
        /// Select database single column
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public string GetSelectColumnString(string columnName)
        {
            string setString = string.Empty;
            return String.Format(
                "SELECT [{0}] FROM [{1}]",
                columnName,
                TableName);
        }

        public void AddParameterValue(OleDbCommand cmd, string columnName, object obj)
        {
            PropertyAttributes propertyInfo = this.propertyDict[columnName];
            cmd.Parameters.AddWithValue("@" + propertyInfo.PropertyInfo.Name, obj);
            cmd.Parameters.AddWithValue("@" + this.PrimaryKeyName, this.PrimaryKeyValue);
        }

        /*   public void AddItemParameters(OleDbCommand cmd, T obj)
          {
               var regex = new Regex(@"@(\w+)");
              Match match = regex.Match(cmd.CommandText);
              while (match.Success)
              {
                  string parName = match.Groups[1].Value;
                  match = match.NextMatch();
                  foreach (string columnName in this.propertyDict.Keys)
                  {
                      if (this.propertyDict[columnName].PropertyInfo.Name == parName)
                      {
                          PropertyAttributes propertyInfo = this.propertyDict[columnName];
                          object value = propertyInfo.PropertyInfo.GetValue(obj, null);
                          cmd.Parameters.AddWithValue("@" + parName, value);
                      }
                  }
              }
            }*/

        /// <summary>
        /// get cell value based on column name in current row
        /// </summary>
        /// <param name="dataRecord"></param>
        /// <returns></returns>
        public object GetColumnItem(IDataRecord dataRecord)
        {
            try
            {
                return dataRecord[ColumnName];
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// The get item.
        /// </summary>
        /// <param name="dataRecord">
        /// The data record.
        /// </param>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        public T GetItem(IDataRecord dataRecord)
        {
            var d = Activator.CreateInstance<T>();
            //var d = new T();
            foreach (var columnName in this.propertyDict.Keys)
            {
                var propertyAttribute = this.propertyDict[columnName];
                
                var value = dataRecord[columnName];
                if (value is DBNull && propertyAttribute.Attribute.Default != null)
                {
                    value = propertyAttribute.Attribute.Default;
                }

                if (propertyAttribute.PropertyInfo.PropertyType.IsEnum)
                {
                    if (propertyAttribute.Attribute.MapEnum)
                    {
                        var stringValue = value as string;
                        object obj = propertyAttribute.Mapper.EnumValue(stringValue);
                        propertyAttribute.PropertyInfo.SetValue(d, obj, null);
                    }
                    else
                    {
                        if (value == null)
                        {
                            propertyAttribute.PropertyInfo.SetValue(d, null, null);
                        }
                        else
                        {
                            var valueType = value.GetType();
                            try
                            {
                                if (valueType == typeof(string))
                                {
                                    var stringValue = value as string;
                                    if (stringValue != null)
                                    {
                                        value = int.Parse(stringValue);
                                    }
                                }

                                propertyAttribute.PropertyInfo.SetValue(
                                    d,
                                    Enum.ToObject(propertyAttribute.PropertyInfo.PropertyType, value),
                                    null);
                            }
                            catch (Exception e)
                            {
                                this.Log()
                                    .Error(
                                        String.Format(
                                            "Failed to set {0} for enum {1}",
                                            value,
                                            propertyAttribute.PropertyInfo.PropertyType),
                                        e);
                            }
                        }
                    }
                }
                else
                {
                    //system exception if we try to convert type that is DBNull
                    // MitPkg.DB has Null-Primary keys--Lim HS
                    if (!(value is DBNull))
                        propertyAttribute.PropertyInfo.SetValue(
                            d,
                            Convert.ChangeType(value, propertyAttribute.PropertyInfo.PropertyType),
                            null);
                }
            }

            return d;
        }

        public List<string> GetColumnName()
        {
            List<string> columnname = new List<string>();
            foreach (string columnName in this.propertyDict.Keys)
            {
                columnname.Add(columnName);
            }
            return columnname;
        }

        /// <summary>
        /// Get the Column Data
        /// </summary>
        /// <param name="cmd"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public List<ColumnInfo> GetParameters(OleDbCommand cmd, T obj)
        {
            List<ColumnInfo> columndatalist = new List<ColumnInfo>();
            var regex = new Regex(@"@(\w+)");
            Match match = regex.Match(cmd.CommandText);
            while (match.Success)
            {
                string parName = match.Groups[1].Value;
                match = match.NextMatch();
                ColumnInfo coldata = new ColumnInfo();
                foreach (string columnName in this.propertyDict.Keys)
                {
                    if (this.propertyDict[columnName].PropertyInfo.Name == parName)
                    {
                        PropertyAttributes propertyInfo = this.propertyDict[columnName];
                        object value = propertyInfo.PropertyInfo.GetValue(obj, null);
                        coldata.ColumnName = columnName;
                        coldata.columnData = value;
                        columndatalist.Add(coldata);
                    }
                }
            }
            cmd.Dispose();
            return columndatalist;
        }

        /// <summary>
        /// GetColumnNameFromTable
        /// </summary>
        /// <param name="datatable"></param>
        /// <returns></returns>
        public List<string> GetColumnNameFromTable(DataTable datatable)
        {
            List<string> listacolumnas = new List<string>();
            //For each field in the table...
            foreach (DataRow myField in datatable.Rows)
            {
                //For each property of the field...
                foreach (DataColumn myProperty in datatable.Columns)
                {
                    //Display the field name and value.
                    // Console.WriteLine(myProperty.ColumnName + " = " + myField[myProperty].ToString());
                    if (myProperty.ColumnName != "")
                    {
                        listacolumnas.Add(myField[myProperty].ToString());
                        break;
                    }
                }
            }
            return listacolumnas;
        }
        /// <summary>
        /// IsNeedToUpdateTableColumns
        /// </summary>
        /// <param name="datatable"></param>
        /// <returns></returns>
        public bool IsNeedToUpdateTableColumns(DataTable datatable)
        {
            ColumnNameListInTable.Clear();
            ColumnNameListInTable.TrimExcess();

            var columnnameinsourcecode = GetColumnName();
            ColumnNameListInTable = GetColumnNameFromTable(datatable);
            if (columnnameinsourcecode.Count != ColumnNameListInTable.Count)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        /// <summary>
        /// Can call after call IsNeedToUpdateTableColumns only, otherwise will be null.
        /// </summary>
        /// <returns></returns>
        public List<string> GetColumnNameFromTable()
        {
            return ColumnNameListInTable;
        }
        #endregion Public Methods and Operators

        #region Methods

        /// <summary>
        /// The get mapper for type.
        /// </summary>
        /// <param name="type">
        /// The type.
        /// </param>
        /// <returns>
        /// The <see cref="IEnumMapper"/>.
        /// </returns>
        private IEnumMapper GetMapperForType(Type type)
        {
            Type enumMapperType = typeof(EnumMapper<>).GetGenericTypeDefinition().MakeGenericType(type);
            object mapper = Activator.CreateInstance(enumMapperType);
            return mapper as IEnumMapper;
        }

        #endregion Methods
    }

    public class ColumnInfo
    {
        public ColumnInfo()
        {
            ColumnName = "";
            columnData = null;
        }

        public string ColumnName;
        public object columnData;
    }

    /// <summary>
    /// The property attributes.
    /// </summary>
    public class PropertyAttributes
    {
        #region Constructors and Destructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyAttributes"/> class.
        /// </summary>
        /// <param name="info">
        /// The info.
        /// </param>
        /// <param name="attribute">
        /// The attribute.
        /// </param>
        public PropertyAttributes(PropertyInfo info, ColumnAttribute attribute)
        {
            this.PropertyInfo = info;
            this.Attribute = attribute;
            this.Mapper = null;
        }

        #endregion Constructors and Destructors

        #region Public Properties

        /// <summary>
        /// The mapper.
        /// </summary>
        public IEnumMapper Mapper { get; set; }

        /// <summary>
        /// Gets or sets the attribute.
        /// </summary>
        public ColumnAttribute Attribute { get; set; }

        /// <summary>
        /// Gets or sets the property info.
        /// </summary>
        public PropertyInfo PropertyInfo { get; set; }

        #endregion Public Properties
    }
}