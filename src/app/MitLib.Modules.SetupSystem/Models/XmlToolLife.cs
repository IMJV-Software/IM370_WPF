namespace MitLib.Modules.SetupSystem.Models
{
    using InfrastructureModules.DataConstant;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using System.Xml.Linq;
    using MitLib.Infrastructure.Data;

    public class XmlToolLife
    {
        private const string XML_TOOL_LIFE_PATH = "D:\\Machine\\Ini\\ToolLife.xml";
        private string strFilename = XML_TOOL_LIFE_PATH;
        private string NameAttribute = "Name";
        private string ToolLifeDataTag = "ToolLifeData";
        private string ModuleTag = "Module";
        private string LimitCheckBasedTag = "LimitCheckBased";
        private string HourLimitTag = "HourLimit";
        private string LifeLimitTag = "LifeLimit";
        private string WarningHourLimitTag = "WarningHourLimit";
        private string WarningLifeLimitTag = "WarningLifeLimit";
        private string TimeInstalledTag = "TimeInstalled";
        private string CurrentLifeCountTag = "CurrentLifeCount";

        public XmlToolLife()
        {
        }

        public List<string> GetModuleName()
        {
            List<string> modulenamelist = new List<string>() { "Chip Ejector" };

            for (int i = 0; i < ModuleDataConstant.TURRET_MAX_HD; i++)
            {
                string csTemp = String.Format("PnP {0}", i + 1);
                modulenamelist.Add(csTemp);
            }

            return modulenamelist;
        }

        public void CreateXmlFile(List<ToolLifeDto> ToolLifeList)
        {
            if (ToolLifeList == null)
            {
                return;
            }
            if (ToolLifeList.Count == 0)
            {
                return;
            }
            if (File.Exists(strFilename))
            {
                if (!IsXmlDataExist(strFilename))
                {
                    File.Delete(strFilename);
                    goto CREATE_FILE;
                }

                UpdateXmlDataList(ToolLifeList);
                return;
            }

        CREATE_FILE:
            // Create a new file   
            XmlTextWriter textWriter = new XmlTextWriter(strFilename, null);
            // Opens the document  
            textWriter.WriteStartDocument();
            // Write comments  
            textWriter.WriteComment("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            textWriter.WriteStartElement(ToolLifeDataTag);

            //</ToolLifeData>
            textWriter.WriteEndElement();
            // Ends the document.  
            textWriter.WriteEndDocument();
            // close writer  
            textWriter.Close();
        }

        public bool IsXmlDataExist(string filename)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filename);
                return true;
            }
            catch (XmlException exc)
            {
                //invalid file
                return false;
            }
        }

        public void UpdateXmlDataList(List<ToolLifeDto> ToolLifeList)
        {
            if (ToolLifeList == null)
            {
                return;
            }
            if (ToolLifeList.Count == 0)
            {
                return;
            }
            foreach (ToolLifeDto toollife in ToolLifeList)
            {
                UpdateXmlData(toollife);
            }
        }

        public void UpdateXmlData(ToolLifeDto ToolLife)
        {
            if (ToolLife == null)
            {
                return;
            }

            XDocument xmldoc = XDocument.Load(strFilename);
            foreach (XElement tlife in xmldoc.Root.Descendants(ModuleTag))
            {
                if (tlife.Attribute(NameAttribute).Value == ToolLife.ModuleName)
                {
                    tlife.Element(LimitCheckBasedTag).Value = ToolLife.LimitCheckBased.ToString();
                    tlife.Element(HourLimitTag).Value = ToolLife.HourLimit.ToString();
                    tlife.Element(LifeLimitTag).Value = ToolLife.LifeLimit.ToString();
                    tlife.Element(WarningHourLimitTag).Value = ToolLife.WarningHourLimit.ToString();
                    tlife.Element(WarningLifeLimitTag).Value = ToolLife.WarningLifeLimit.ToString();
                    tlife.Element(TimeInstalledTag).Value = ToolLife.TimeInstalled.ToString();
                    xmldoc.Save(strFilename);
                }
            }
        }

        public long GetCurrentLifeCounter(ToolLifeDto ToolLife)
        {
            long currentcount = 0;
            if (ToolLife == null)
            {
                return currentcount;
            }

            XDocument xmldoc = XDocument.Load(strFilename);
            foreach (XElement tlife in xmldoc.Root.Descendants(ModuleTag))
            {
                if (tlife.Attribute(NameAttribute).Value == ToolLife.ModuleName)
                {
                    tlife.Element(LimitCheckBasedTag).Value = ToolLife.LimitCheckBased.ToString();
                    tlife.Element(HourLimitTag).Value = ToolLife.HourLimit.ToString();
                    tlife.Element(LifeLimitTag).Value = ToolLife.LifeLimit.ToString();
                    tlife.Element(WarningHourLimitTag).Value = ToolLife.WarningHourLimit.ToString();
                    tlife.Element(WarningLifeLimitTag).Value = ToolLife.WarningLifeLimit.ToString();
                    currentcount = Convert.ToInt32(tlife.Element(CurrentLifeCountTag).Value);
                }
            }
            return currentcount;
        }

        public void ResetXmlDataToolCount(ToolLifeDto ToolLife)
        {
            if (ToolLife == null)
            {
                return;
            }

            XDocument xmldoc = XDocument.Load(strFilename);
            foreach (XElement tlife in xmldoc.Root.Descendants(ModuleTag))
            {
                if (tlife.Attribute(NameAttribute).Value == ToolLife.ModuleName)
                {
                        tlife.Element(CurrentLifeCountTag).Value = "0";
                        xmldoc.Save(strFilename);
                }
            }
        }

        public void AddXmlData(ToolLifeDto ToolLife)
        {
            bool bupdate = false;
            string movieListXML = strFilename;
            XDocument doc = XDocument.Load(movieListXML);

            foreach (XElement toollife in doc.Root.Descendants(ModuleTag))
            {
                if (toollife.Attribute(NameAttribute).Value == ToolLife.ModuleName)
                {
                    toollife.Add(new XElement(LimitCheckBasedTag, ToolLife.LimitCheckBased));
                    toollife.Add(new XElement(HourLimitTag, ToolLife.HourLimit));
                    toollife.Add(new XElement(LifeLimitTag, ToolLife.LifeLimit));
                    toollife.Add(new XElement(WarningHourLimitTag, ToolLife.WarningHourLimit));
                    toollife.Add(new XElement(WarningLifeLimitTag, ToolLife.WarningLifeLimit));
                    toollife.Add(new XElement(TimeInstalledTag, ToolLife.TimeInstalled));
                    toollife.Add(new XElement(CurrentLifeCountTag, "0"));

                    doc.Save(movieListXML);
                    bupdate = true;
                }
            }

            if (!bupdate)
            {
                XDocument doc1 = XDocument.Load(strFilename);
                XElement root = new XElement(ModuleTag);
                root.Add(new XAttribute(NameAttribute, ToolLife.ModuleName));

                root.Add(new XElement(LimitCheckBasedTag, ToolLife.LimitCheckBased));
                root.Add(new XElement(HourLimitTag, ToolLife.HourLimit));
                root.Add(new XElement(LifeLimitTag, ToolLife.LifeLimit));
                root.Add(new XElement(WarningHourLimitTag, ToolLife.WarningHourLimit));
                root.Add(new XElement(WarningLifeLimitTag, ToolLife.WarningLifeLimit));
                root.Add(new XElement(TimeInstalledTag, ToolLife.TimeInstalled));
                root.Add(new XElement(CurrentLifeCountTag, "0"));

                doc1.Element(ToolLifeDataTag).Add(root);
                doc1.Save(strFilename);
            }
        }

        public void DeleteXmlData(ToolLifeDto ToolLife)
        {
            if (ToolLife == null)
            {
                return;
            }
            string text = System.IO.File.ReadAllText(strFilename);
            // create the XML, load the contents
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(text);

            // find a node - here the one with name='abc'
            string str = String.Format("/ToolLifeData/Module[@Name='{0}']", ToolLife.ModuleName);
            XmlNode node = doc.SelectSingleNode(str);

            // if found....
            if (node != null)
            {
                // get its parent node
                XmlNode parent = node.ParentNode;

                // remove the child node
                parent.RemoveChild(node);

                // verify the new XML structure
                string newXML = doc.OuterXml;

                // save to file or whatever....
                doc.Save(strFilename);

            }
        }        
    }
}