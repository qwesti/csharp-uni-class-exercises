using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml;
using Newtonsoft.Json;

namespace Exercise2
{
    internal class Scene
    {
        class XmlTag
        {
            public string Name { get; set; }
            public Dictionary<string, string> Attributes { get; set; } = new();
            public List<XmlTag> Children { get; set; } = new();
            public XmlTag Connection { get; set; } 
        }

        public static void Run()
        {
            string filePath = "input-03.dae";
            XDocument doc = XDocument.Load(filePath);
            Dictionary<string, XmlTag> tagMap = new(); 

            XmlTag root = ParseElement(doc.Root, tagMap);
            LinkConnections(tagMap);

            string json = JsonConvert.SerializeObject(root, Newtonsoft.Json.Formatting.Indented,
                new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            File.WriteAllText("output.json", json);
        }

        static XmlTag ParseElement(XElement element, Dictionary<string, XmlTag> tagMap)
        {
            XmlTag tag = new() { Name = element.Name.LocalName };

            foreach (XAttribute attr in element.Attributes())
            {
                tag.Attributes[attr.Name.LocalName] = attr.Value;
                if (attr.Name.LocalName == "id")
                {
                    tagMap[attr.Value] = tag; // Записване на таг по id
                }
            }

            foreach (XElement child in element.Elements())
            {
                tag.Children.Add(ParseElement(child, tagMap));
            }

            return tag;
        }

        static void LinkConnections(Dictionary<string, XmlTag> tagMap)
        {
            foreach (var tag in tagMap.Values)
            {
                foreach (var attr in tag.Attributes)
                {
                    if (attr.Value.StartsWith("#"))
                    {
                        string refId = attr.Value.Substring(1);
                        if (tagMap.ContainsKey(refId))
                        {
                            tag.Connection = tagMap[refId];
                        }
                    }
                }
            }
        }
    }
}
