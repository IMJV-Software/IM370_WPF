using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace MitLib.Utility.SerializeData
{
    public class SerializeDataClass
    {
        /// <summary>
        /// SerializeParams
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="doc"></param>
        /// <param name="paramList"></param>
        public static void SerializeParams<T>(XDocument doc, List<T> paramList)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(paramList.GetType());

            System.Xml.XmlWriter writer = doc.CreateWriter();

            serializer.Serialize(writer, paramList);

            writer.Close();
        }

        /// <summary>
        ///Sample Code:
        /// XDocument doc = XDocument.Load(filename);
        //List<LotMessageInfo> data = SerializeDataClass.DeserializeParams<LotMessageInfo>(doc);
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="doc"></param>
        /// <returns></returns>
        public static List<T> DeserializeParams<T>(XDocument doc)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<T>));

            System.Xml.XmlReader reader = doc.CreateReader();

            List<T> result = (List<T>)serializer.Deserialize(reader);
            reader.Close();

            return result;
        }

        /// <summary>
        /// SerializeTableToString
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public static string SerializeTableToString(DataTable table)
        {
            if (table == null)
            {
                return null;
            }
            else
            {
                using (var sw = new StringWriter())
                using (var tw = new XmlTextWriter(sw))
                {
                    // Must set name for serialization to succeed.
                    table.TableName = @"MyTable";

                    // --

                    tw.Formatting = Formatting.Indented;

                    tw.WriteStartDocument();
                    tw.WriteStartElement(@"data");

                    ((IXmlSerializable)table).WriteXml(tw);

                    tw.WriteEndElement();
                    tw.WriteEndDocument();

                    // --

                    tw.Flush();
                    tw.Close();
                    sw.Flush();

                    return sw.ToString();
                }
            }
        }
    }
}