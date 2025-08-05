using FlatBuffers;
using MitLib.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MitLib.InfrastructureModules.FlatBuffers.Methods
{
    public class FbHelper<T> : IDisposable where T : struct
    {
        public FlatBufferBuilder _builder { get; set; }
        private StringOffset m_NameStrOffset;
        private Dictionary<string, object> PropertyNameToObject;

        public FbHelper(string builderName)
        {
            _builder = new FlatBufferBuilder(1);
            m_NameStrOffset = _builder.CreateString(builderName);
            PropertyNameToObject = new Dictionary<string, object>();
        }

        public void Dispose()
        {
            _builder = null;
        }

        /// <summary>
        ///
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <typeparam name="TDest"></typeparam>
        /// <param name="item"></param>
        /// <param name="PropertiesName">First row = Source, Second row = Dest</param>
        /// <returns></returns>
        public bool ConvertAndAddSingleValueOrStringItemToFb<TDest>(string varName, TDest value)
        {
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);
            try
            {
                if (typeTDest.IsValueType || typeTDest == typeof(string))
                {
                    if (typeFbClass.GetProperties().Where(x => x.Name == varName).ToList().Count > 0)
                    {
                        PropertyNameToObject.Add(varName, value);
                    }
                    else
                        throw new ArgumentException("No Properties with given name found!", "varName");
                }
                else
                    throw new ArgumentException("Wrong Type Cast Inserted!", "TDest");
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }

        public bool ConvertAndAddStructValueOrStringItemToFb<TDest>(string varName, ICollection<TDest> values)
        {
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);

            try
            {
                if (typeTDest.IsValueType || typeTDest == typeof(string))
                {
                    string NameInMainFB = string.Empty;
                    var typeTDestMethods = typeFbClass.GetMethods().Where(x => (Nullable.GetUnderlyingType(x.ReturnType) == null ? Nullable.GetUnderlyingType(x.ReturnType) : x.ReturnType) == typeTDest).ToList();
                    if (typeTDestMethods != null && typeTDestMethods.Count > 0)
                    {
                        NameInMainFB = typeTDestMethods.Find(x => x.Name == varName).Name;
                    }

                    if (string.IsNullOrEmpty(NameInMainFB))
                    {
                        if (values.Count > 0 && values != null)
                        {
                            var createMethod = FbUtility.GetCreateVectorMethod<T>(NameInMainFB);
                            if (createMethod != null)
                            {
                                var returnobj = createMethod.Invoke(null, new object[] { _builder, values });
                                PropertyNameToObject.Add(varName, returnobj);
                            }
                        }
                        else
                            throw new ArgumentException("Collection is null or has no Element!", "values");
                    }
                    else
                        throw new ArgumentException("Variable Name Not Found!", "varName");
                }
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }

        public bool ConvertAndAddSingleClassItemToFb<TSource, TDest>(string varName, TSource item, IEnumerable<string> NamePrefixes = null, params string[][] PropertiesName)
        {
            Type typeTSource = typeof(TSource);
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);

            string NameInMainFB = string.Empty;
            var typeTDestMethods = typeFbClass.GetMethods().Where(x => (Nullable.GetUnderlyingType(x.ReturnType) == null ? Nullable.GetUnderlyingType(x.ReturnType) : x.ReturnType) == typeTDest).ToList();
            if (typeTDestMethods != null && typeTDestMethods.Count > 0)
            {
                NameInMainFB = typeTDestMethods.Find(x => x.Name == varName).Name;
            }

            try
            {
                if (!string.IsNullOrEmpty(NameInMainFB))
                {
                    var createClassMethod = FbUtility.GetCreateMethod<TDest>(typeTDest.Name);
                    if (createClassMethod != null)
                    {
                        var createClassMethodParams = createClassMethod.GetParameters();
                        object[] paramobjs = new object[createClassMethodParams.Length];
                        for (int i = 0; i < paramobjs.Length; i++)
                            paramobjs[i] = new object();
                        paramobjs[0] = _builder;
                        for (int i = 0; i < createClassMethodParams.Length; i++)
                        {
                            if (createClassMethodParams[i].Name == "builder")
                                continue;
                            Type parameterType = createClassMethodParams[i].ParameterType;
                            if ((PropertiesName != null && PropertiesName.Length > 0 && PropertiesName[0].Length > 0) &&
                                (PropertiesName[0].Length == PropertiesName[1].Length))
                            {
                                string[] PropertiesNameAfterPrefixes = new string[PropertiesName[0].Length];
                                for (int j = 0; j < PropertiesName[0].Length; j++)
                                {
                                    PropertiesNameAfterPrefixes[j] = PropertiesName[0][j];
                                    if (NamePrefixes != null)
                                    {
                                        foreach (var namePrefix in NamePrefixes)
                                            PropertiesNameAfterPrefixes[j] = PropertiesNameAfterPrefixes[j].Replace(namePrefix, "");
                                    }
                                }
                                if (PropertiesNameAfterPrefixes.Contains(createClassMethodParams[i].Name))
                                {
                                    int sourceIndex = Array.IndexOf(PropertiesNameAfterPrefixes, createClassMethodParams[i].Name);
                                    var sourceObjValue = typeTSource.GetProperty(PropertiesName[0][sourceIndex]).GetValue(item, null);
                                    paramobjs[i] = Convert.ChangeType(sourceObjValue, parameterType);
                                }
                                else
                                {
                                    paramobjs[i] = parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null;
                                }
                            }
                            else
                            {
                                var props = typeTSource.GetProperties();
                                bool IsExist = false;
                                for (int j = 0; j < props.Length && !IsExist; j++)
                                {
                                    var name = props[j].Name;
                                    var nameAfterPrefixes = name;
                                    if (NamePrefixes != null)
                                    {
                                        foreach (var namePrefix in NamePrefixes)
                                            nameAfterPrefixes = nameAfterPrefixes.Replace(namePrefix, "");
                                    }
                                    if (nameAfterPrefixes == createClassMethodParams[i].Name)
                                    {
                                        IsExist = true;
                                    }
                                    if (IsExist)
                                        paramobjs[i] = Convert.ChangeType(props[j].GetValue(item, null), parameterType);
                                }
                            }
                        }
                        createClassMethod.Invoke(null, paramobjs);
                    }
                }
                else
                    throw new ArgumentException("No Properties with given name found!", "varName");
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }

        public bool ConvertAndAddStructClassItemToFb<TSource, TDest>(string varName, ICollection<TSource> items, IEnumerable<string> NamePrefixes = null, params string[][] PropertiesName)
        {
            Type typeTSource = typeof(TSource);
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);

            List<object> tempDestObjs = new List<object>();
            string NameInMainFB = string.Empty;
            var typeTDestMethods = typeFbClass.GetMethods().Where(x => (Nullable.GetUnderlyingType(x.ReturnType) == null ? Nullable.GetUnderlyingType(x.ReturnType) : x.ReturnType) == typeTDest).ToList();
            if (typeTDestMethods != null && typeTDestMethods.Count > 0)
            {
                NameInMainFB = typeTDestMethods.Find(x => x.Name == varName).Name;
            }

            try
            {
                if (!string.IsNullOrEmpty(NameInMainFB))
                {
                    if (items.Count > 0 && items != null)
                    {
                        //var methods = typeFbClass.GetMethods();
                        //var startMethod = methods.FirstOrDefault(x => x.Name == "Start" + NameInMainFB + "Vector");
                        var startMethod = FbUtility.GetStartVectorMethod<T>(NameInMainFB);
                        if (startMethod != null)
                        {
                            startMethod.Invoke(null, new object[] { _builder, items.Count });

                            foreach (var item in items)
                            {
                                //var destmethods = typeTDest.GetMethods();

                                //var createClassMethod = destmethods.FirstOrDefault(x => x.Name == "Create" + typeTDest.Name);
                                var createClassMethod = FbUtility.GetCreateMethod<TDest>(typeTDest.Name);
                                if (createClassMethod != null)
                                {
                                    var createClassMethodParams = createClassMethod.GetParameters();
                                    object[] paramobjs = new object[createClassMethodParams.Length];
                                    for (int i = 0; i < paramobjs.Length; i++)
                                        paramobjs[i] = new object();
                                    paramobjs[0] = _builder;
                                    for (int i = 0; i < createClassMethodParams.Length; i++)
                                    {
                                        if (createClassMethodParams[i].Name == "builder")
                                            continue;
                                        Type parameterType = createClassMethodParams[i].ParameterType;
                                        if ((PropertiesName != null && PropertiesName.Length > 0 && PropertiesName[0].Length > 0) &&
                                            (PropertiesName[0].Length == PropertiesName[1].Length))
                                        {
                                            string[] PropertiesNameAfterPrefixes = new string[PropertiesName[0].Length];
                                            for (int j = 0; j < PropertiesName[0].Length; j++)
                                            {
                                                PropertiesNameAfterPrefixes[j] = PropertiesName[0][j];
                                                if (NamePrefixes != null)
                                                {
                                                    foreach (var namePrefix in NamePrefixes)
                                                        PropertiesNameAfterPrefixes[j] = PropertiesNameAfterPrefixes[j].Replace(namePrefix, "");
                                                }
                                            }
                                            if (PropertiesNameAfterPrefixes.Contains(createClassMethodParams[i].Name))
                                            {
                                                int sourceIndex = Array.IndexOf(PropertiesNameAfterPrefixes, createClassMethodParams[i].Name);
                                                var sourceObjValue = typeTSource.GetProperty(PropertiesName[0][sourceIndex]).GetValue(item, null);
                                                paramobjs[i] = Convert.ChangeType(sourceObjValue, parameterType);
                                            }
                                            else
                                            {
                                                paramobjs[i] = parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null;
                                            }
                                        }
                                        else
                                        {
                                            var props = typeTSource.GetProperties();
                                            bool IsExist = false;
                                            for (int j = 0; j < props.Length && !IsExist; j++)
                                            {
                                                var name = props[j].Name;
                                                var nameAfterPrefixes = name;
                                                if (NamePrefixes != null)
                                                {
                                                    foreach (var namePrefix in NamePrefixes)
                                                        nameAfterPrefixes = nameAfterPrefixes.Replace(namePrefix, "");
                                                }
                                                if (nameAfterPrefixes == createClassMethodParams[i].Name)
                                                {
                                                    IsExist = true;
                                                }
                                                if (IsExist)
                                                    paramobjs[i] = Convert.ChangeType(props[j].GetValue(item, null), parameterType);
                                            }
                                        }
                                    }
                                    createClassMethod.Invoke(null, paramobjs);
                                }
                            }

                            if (_builder != null)
                            {
                                var returnobj = _builder.EndVector();
                                PropertyNameToObject.Add(NameInMainFB, returnobj);
                            }
                        }
                    }
                    else
                        throw new ArgumentException("Collection is null or has no Element!", "items");
                }
                else
                    throw new ArgumentException("Variable Name Not Found!", "varName");
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }

        public byte[] GetBuilderByteArray()
        {
            return _builder.SizedByteArray();
        }

        public void SerializeAllData()
        {
            Type typeFbClass = typeof(T);

            //var methods = typeFbClass.GetMethods();
            //var startMethod = methods.FirstOrDefault(x => x.Name == "Start" + typeFbClass.Name);
            var startMethod = FbUtility.GetStartMethod<T>(typeFbClass.Name);
            if (startMethod != null)
            {
                startMethod.Invoke(null, new object[] { _builder });

                foreach (var dictObj in PropertyNameToObject)
                {
                    Type typeDictObj = dictObj.Value.GetType();
                    if (typeDictObj == typeof(VectorOffset))
                    {
                        //var addMethod = methods.FirstOrDefault(x => x.Name == "Add" + dictObj.Key);
                        var addMethod = FbUtility.GetAddMethod<T>(dictObj.Key);
                        if (addMethod != null)
                        {
                            addMethod.Invoke(null, new object[] { _builder, dictObj.Value });
                        }
                    }
                }

                //var endMethod = methods.FirstOrDefault(x => x.Name == "End" + typeFbClass.Name);
                var endMethod = FbUtility.GetEndMethod<T>(typeFbClass.Name);
                if (endMethod != null)
                {
                    var returnobj = (Offset<T>)endMethod.Invoke(null, new object[] { _builder });
                    _builder.Finish(returnobj.Value);
                }
            }
        }

        public T DeserializeDataFromFile(string filename)
        {
            if (File.Exists(filename))
            {
                //FileStream stream = File.OpenRead(filename);
                //byte[] loadBuffer = (byte[])formatter.Deserialize(stream);
                byte[] loadBuffer;
                using (FileStream filestream = WaitForFile(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    BinaryReader binaryreader = new BinaryReader(filestream);
                    binaryreader.BaseStream.Position = 0;
                    loadBuffer = binaryreader.ReadBytes((int)filestream.Length);
                    if (loadBuffer.Length != 0)
                    {
                        var loadByteBuffer = new ByteBuffer(loadBuffer);
                        return FbUtility.Deserialize<T>(loadByteBuffer);
                    }
                }
                //byte[] loadBuffer = File.ReadAllBytes(filename);
                //stream.Close();
            }

            return default(T);
        }

        public T DeserializeDataFromMemory(byte[] inputArray)
        {
            var loadByteBuffer = new ByteBuffer(inputArray);
            return FbUtility.Deserialize<T>(loadByteBuffer);
        }

        public TDest DeserializeDataFromFile<TDest>(string filename, IEnumerable<string> NamePrefixes = null, params string[] TSourcePropertiesName)
        {
            //Type typeTSource = typeof(TSource);
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);

            if (File.Exists(filename))
            {
                //FileStream stream = File.OpenRead(filename);
                //byte[] loadBuffer = (byte[])formatter.Deserialize(stream);
                byte[] loadBuffer = File.ReadAllBytes(filename);
                //stream.Close();
                var loadByteBuffer = new ByteBuffer(loadBuffer);

                var objTSource = FbUtility.Deserialize<T>(loadByteBuffer);

                return AssignValueToDestionationObject<TDest>(objTSource, NamePrefixes, TSourcePropertiesName);
                #region
                /*
                var objTDest = Activator.CreateInstance(typeTDest);
                if (TSourcePropertiesName != null && TSourcePropertiesName.Length > 0)
                {
                    string[] PropertiesNameAfterPrefixes = new string[TSourcePropertiesName.Length];
                    var propsTSource = typeFbClass.GetProperties();
                    var methodsTsource = typeFbClass.GetMethods();
                    var propsTDest = typeTDest.GetProperties();

                    for (int j = 0; j < TSourcePropertiesName.Length; j++)
                    {
                        PropertiesNameAfterPrefixes[j] = TSourcePropertiesName[j];
                        if (NamePrefixes != null)
                        {
                            foreach (var namePrefix in NamePrefixes)
                            {
                                PropertiesNameAfterPrefixes[j] = namePrefix + PropertiesNameAfterPrefixes[j];
                            }
                        }

                        var propTSource = propsTSource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j]);
                        var methodTSource = methodsTsource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j]);

                        var propTDest = propsTDest.FirstOrDefault(x => x.Name == PropertiesNameAfterPrefixes[j]);

                        if (propTDest != null)
                        {
                            if (propTSource != null)
                            {
                                var valueTSource = propTSource.GetValue(objTSource, null);
                                propTDest.SetValue(objTDest, valueTSource, null);
                            }
                            else if (methodTSource != null)
                            {
                                var propTSourceLength = propsTSource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j] + "Length");
                                if (propTSourceLength != null)
                                {
                                    var valueTSourceLength = propTSourceLength.GetValue(objTSource, null);
                                    var returnType = Nullable.GetUnderlyingType(methodTSource.ReturnType);
                                    if (returnType == null)
                                        returnType = methodTSource.ReturnType;
                                    var structobjs = Array.CreateInstance(returnType, Convert.ToInt32(valueTSourceLength));
                                    for (int k = 0; k < (int)valueTSourceLength; k++)
                                    {
                                        //structobjs[k] = Activator.CreateInstance(returnType);
                                        var returnobj = methodTSource.Invoke(objTSource, new object[] { k });
                                        structobjs.SetValue(returnobj, k);
                                        //structobjs[k] = Convert.ChangeType(returnobj, returnType);
                                    }
                                    propTDest.SetValue(objTDest, structobjs, null);
                                }
                            }
                        }
                    }

                    return (TDest)objTDest;
                }
                else // 1 to 1 bringover
                {
                    var propsTSource = typeFbClass.GetProperties();
                    var methodsTsource = typeFbClass.GetMethods();
                    var propsTDest = typeTDest.GetProperties();
                    for (int j = 0; j < propsTSource.Length; j++)
                    {
                        var name = propsTSource[j].Name;
                        var nameAfterPrefixes = name;
                        if (NamePrefixes != null)
                        {
                            foreach (var namePrefix in NamePrefixes)
                                nameAfterPrefixes = namePrefix + nameAfterPrefixes;
                        }

                        var propTDest = propsTDest.FirstOrDefault(x => x.Name == nameAfterPrefixes);
                        if (propTDest != null)
                        {
                            var valueTSource = propsTSource[j].GetValue(objTSource, null);
                            propTDest.SetValue(objTDest, valueTSource, null);
                        }
                    }

                    var methodsTSourceForStruct = methodsTsource.Where(x => x.GetParameters().Length == 1 && x.GetParameters()[0].ParameterType == typeof(int)).ToArray();
                    if (methodsTSourceForStruct != null && methodsTSourceForStruct.Length > 0)
                    {
                        for (int j = 0; j < methodsTSourceForStruct.Length; j++)
                        {
                            //Source
                            int valueTSourceLength = 0;
                            var propTSourceLength = propsTSource.FirstOrDefault(x => x.Name == methodsTSourceForStruct[j].Name + "Length");
                            if (propTSourceLength != null)
                            {
                                valueTSourceLength = (int)propTSourceLength.GetValue(objTSource, null);
                            }
                            if (valueTSourceLength == 0)
                                continue;

                            var returnType = Nullable.GetUnderlyingType(methodsTSourceForStruct[j].ReturnType);
                            if (returnType == null) //Not Nullable
                                returnType = methodsTSourceForStruct[j].ReturnType;
                            var structobjs = Array.CreateInstance(returnType, valueTSourceLength);

                            if (returnType.IsValueType)
                            {
                                for (int k = 0; k < valueTSourceLength; k++)
                                {
                                    var singleClassObject = methodsTSourceForStruct[j].Invoke(objTSource, new object[] { k });
                                    structobjs.SetValue(singleClassObject, k);
                                    //structobjs[k] = Convert.ChangeType(singleClassObject, returnType);
                                }
                            }

                            //Dest
                            var name = methodsTSourceForStruct[j].Name;
                            var nameAfterPrefixes = name;
                            if (NamePrefixes != null)
                            {
                                foreach (var namePrefix in NamePrefixes)
                                    nameAfterPrefixes = namePrefix + nameAfterPrefixes;
                            }
                            var propTDest = propsTDest.FirstOrDefault(x => x.Name == nameAfterPrefixes);
                            if (propTDest != null)
                            {
                                propTDest.SetValue(objTDest, structobjs, null);
                            }
                        }
                    }

                    return (TDest)objTDest;
                }
                 */
                #endregion
            }

            return default(TDest);
        }

        public TDest DeserializeDataFromMemory<TDest>(byte[] inputArray, IEnumerable<string> NamePrefixes = null, params string[] TSourcePropertiesName)
        {
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);

            var loadByteBuffer = new ByteBuffer(inputArray);
            var objTSource = FbUtility.Deserialize<T>(loadByteBuffer);

            return AssignValueToDestionationObject<TDest>(objTSource, NamePrefixes, TSourcePropertiesName);
        }

        public TDest ConvertSinglePropertyFromFbByName<TSource, TDest>(TSource input, IEnumerable<string> NamePrefixes = null, params string[] ignoreSourceName)
        {
            if (input == null)
                return default(TDest);
            Type typeTSource = Nullable.GetUnderlyingType(typeof(TSource));
            if (typeTSource == null)
                typeTSource = typeof(TSource);
            Type typeTDest = typeof(TDest);

            var propsTSource = typeTSource.GetProperties();
            var propsTDest = typeTDest.GetProperties();

            var obj = Activator.CreateInstance(typeTDest);
            foreach (var prop in propsTSource)
            {
                if (ignoreSourceName.Contains(prop.Name))
                    continue;

                var nameAfterPrefixes = prop.Name;
                if (NamePrefixes != null)
                {
                    foreach (var namePrefix in NamePrefixes)
                    {
                        nameAfterPrefixes = namePrefix + nameAfterPrefixes;
                    }
                }

                var propTDest = typeTDest.GetProperties().FirstOrDefault(x => x.Name == nameAfterPrefixes);
                if (propTDest != null)
                {
                    if (!MethodPool.IsSimple(propTDest.PropertyType))
                    {
                        Type typeProp = prop.PropertyType;
                        var classobj = prop.GetValue(input, null);

                        Type typePropDest = propTDest.PropertyType;
                        var destclassobj = Activator.CreateInstance(typePropDest);

                        destclassobj = typeof(FbHelper<T>).GetMethod("ConvertSinglePropertyFromFbByName")
                            .MakeGenericMethod(new Type[] { typeProp, typePropDest })
                            .Invoke(this, new object[] { classobj, Type.Missing, new string[] { } });

                        propTDest.SetValue(obj, destclassobj, null);
                        //this.ConvertSinglePropertyFromFbByName(classobj, out destclassobj);
                    }
                    else
                    {
                        var valueTSource = prop.GetValue(input, null);
                        propTDest.SetValue(obj, valueTSource, null);
                    }
                }
            }
            return (TDest)obj;
        }

        public TDest ConvertSinglePropertyFromFbByIndex<TSource, TDest>(TSource input, params int[] ignoreSourceIndex)
        {
            if (input == null)
                return default(TDest);
            Type typeTSource = typeof(TSource);
            Type typeTDest = typeof(TDest);

            var propsTSource = typeTSource.GetProperties();
            var propsTDest = typeTDest.GetProperties();

            var obj = Activator.CreateInstance(typeTDest);
            for (int i = 0; i < propsTSource.Length; i++)
            {
                if (ignoreSourceIndex.Contains(i))
                    continue;

                var propTDest = propsTDest[i];
                if (propTDest != null)
                {
                    if (!MethodPool.IsSimple(propTDest.PropertyType))
                    {
                        Type typeProp = propsTSource[i].PropertyType;
                        var classobj = propsTSource[i].GetValue(input, null);

                        Type typePropDest = propTDest.PropertyType;
                        var destclassobj = Activator.CreateInstance(typePropDest);

                        destclassobj = typeof(FbHelper<T>).GetMethod("ConvertSinglePropertyFromFbByName")
                            .MakeGenericMethod(new Type[] { typeProp, typePropDest })
                            .Invoke(this, new object[] { classobj, Type.Missing, new string[] { } });

                        propTDest.SetValue(obj, destclassobj, null);
                        //this.ConvertSinglePropertyFromFbByName(classobj, out destclassobj);
                    }
                    else
                    {
                        var valueTSource = propsTSource[i].GetValue(input, null);
                        propTDest.SetValue(obj, valueTSource, null);
                    }
                }
            }

            return (TDest)obj;
        }

        private TDest AssignValueToDestionationObject<TDest>(object objTSource, IEnumerable<string> NamePrefixes, string[] TSourcePropertiesName)
        {
            Type typeTDest = typeof(TDest);
            Type typeFbClass = typeof(T);
            #region
            var objTDest = Activator.CreateInstance(typeTDest);
            if (TSourcePropertiesName != null && TSourcePropertiesName.Length > 0)
            {
                string[] PropertiesNameAfterPrefixes = new string[TSourcePropertiesName.Length];
                var propsTSource = typeFbClass.GetProperties();
                var methodsTsource = typeFbClass.GetMethods();
                var propsTDest = typeTDest.GetProperties();

                for (int j = 0; j < TSourcePropertiesName.Length; j++)
                {
                    PropertiesNameAfterPrefixes[j] = TSourcePropertiesName[j];
                    if (NamePrefixes != null)
                    {
                        foreach (var namePrefix in NamePrefixes)
                        {
                            PropertiesNameAfterPrefixes[j] = namePrefix + PropertiesNameAfterPrefixes[j];
                        }
                    }

                    var propTSource = propsTSource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j]);
                    var methodTSource = methodsTsource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j]);

                    var propTDest = propsTDest.FirstOrDefault(x => x.Name == PropertiesNameAfterPrefixes[j]);

                    if (propTDest != null)
                    {
                        if (propTSource != null)
                        {
                            var valueTSource = propTSource.GetValue(objTSource, null);
                            propTDest.SetValue(objTDest, valueTSource, null);
                        }
                        else if (methodTSource != null)
                        {
                            var propTSourceLength = propsTSource.FirstOrDefault(x => x.Name == TSourcePropertiesName[j] + "Length");
                            if (propTSourceLength != null)
                            {
                                var valueTSourceLength = propTSourceLength.GetValue(objTSource, null);
                                var returnType = Nullable.GetUnderlyingType(methodTSource.ReturnType);
                                if (returnType == null)
                                    returnType = methodTSource.ReturnType;
                                var structobjs = Array.CreateInstance(returnType, Convert.ToInt32(valueTSourceLength));
                                for (int k = 0; k < (int)valueTSourceLength; k++)
                                {
                                    //structobjs[k] = Activator.CreateInstance(returnType);
                                    var returnobj = methodTSource.Invoke(objTSource, new object[] { k });
                                    structobjs.SetValue(returnobj, k);
                                    //structobjs[k] = Convert.ChangeType(returnobj, returnType);
                                }
                                propTDest.SetValue(objTDest, structobjs, null);
                            }
                        }
                    }
                }

                return (TDest)objTDest;
            }
            else // 1 to 1 bringover
            {
                var propsTSource = typeFbClass.GetProperties();
                var methodsTsource = typeFbClass.GetMethods();
                var propsTDest = typeTDest.GetProperties();
                for (int j = 0; j < propsTSource.Length; j++)
                {
                    var name = propsTSource[j].Name;
                    var nameAfterPrefixes = name;
                    if (NamePrefixes != null)
                    {
                        foreach (var namePrefix in NamePrefixes)
                            nameAfterPrefixes = namePrefix + nameAfterPrefixes;
                    }

                    var propTDest = propsTDest.FirstOrDefault(x => x.Name == nameAfterPrefixes);
                    if (propTDest != null)
                    {
                        var valueTSource = propsTSource[j].GetValue(objTSource, null);
                        propTDest.SetValue(objTDest, valueTSource, null);
                    }
                }

                var methodsTSourceForStruct = methodsTsource.Where(x => x.GetParameters().Length == 1 && x.GetParameters()[0].ParameterType == typeof(int)).ToArray();
                if (methodsTSourceForStruct != null && methodsTSourceForStruct.Length > 0)
                {
                    for (int j = 0; j < methodsTSourceForStruct.Length; j++)
                    {
                        //Source
                        int valueTSourceLength = 0;
                        var propTSourceLength = propsTSource.FirstOrDefault(x => x.Name == methodsTSourceForStruct[j].Name + "Length");
                        if (propTSourceLength != null)
                        {
                            valueTSourceLength = (int)propTSourceLength.GetValue(objTSource, null);
                        }
                        if (valueTSourceLength == 0)
                            continue;

                        var returnType = Nullable.GetUnderlyingType(methodsTSourceForStruct[j].ReturnType);
                        if (returnType == null) //Not Nullable
                            returnType = methodsTSourceForStruct[j].ReturnType;
                        var structobjs = Array.CreateInstance(returnType, valueTSourceLength);

                        if (returnType.IsValueType)
                        {
                            for (int k = 0; k < valueTSourceLength; k++)
                            {
                                var singleClassObject = methodsTSourceForStruct[j].Invoke(objTSource, new object[] { k });
                                structobjs.SetValue(singleClassObject, k);
                                //structobjs[k] = Convert.ChangeType(singleClassObject, returnType);
                            }
                        }

                        //Dest
                        var name = methodsTSourceForStruct[j].Name;
                        var nameAfterPrefixes = name;
                        if (NamePrefixes != null)
                        {
                            foreach (var namePrefix in NamePrefixes)
                                nameAfterPrefixes = namePrefix + nameAfterPrefixes;
                        }
                        var propTDest = propsTDest.FirstOrDefault(x => x.Name == nameAfterPrefixes);
                        if (propTDest != null)
                        {
                            propTDest.SetValue(objTDest, structobjs, null);
                        }
                    }
                }

                return (TDest)objTDest;
            }
            #endregion
        }

        private FileStream WaitForFile(string fullPath, FileMode mode, FileAccess access, FileShare share)
        {
            for (int numTries = 0; numTries < 10; numTries++)
            {
                FileStream fs = null;
                try
                {
                    fs = new FileStream(fullPath, mode, access, share);
                    return fs;
                }
                catch (IOException)
                {
                    if (fs != null)
                    {
                        fs.Dispose();
                    }
                    Thread.Sleep(20);
                }
            }

            return null;
        }
    }
}