using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using Newtonsoft.Json;

/**
 * CSE 445 Assignment 4 submission file.
 * Keep the namespace, class name, variable names, and method names unchanged.
 */

namespace ConsoleApp1
{
    public class Submission
    {
        public static string xmlURL = "https://valuno.github.io/ideal-funicular/NationalParks.xml";
        public static string xmlErrorURL = "https://valuno.github.io/ideal-funicular/NationalParksErrors.xml";
        public static string xsdURL = "https://valuno.github.io/ideal-funicular/NationalParks.xsd";

        public static void Main(string[] args)
        {
            string result = Verification(xmlURL, xsdURL);
            Console.WriteLine(result);

            result = Verification(xmlErrorURL, xsdURL);
            Console.WriteLine(result);

            result = Xml2Json(xmlURL);
            Console.WriteLine(result);
        }

        // Q2.1
        public static string Verification(string xmlUrl, string xsdUrl)
        {
            List<string> errors = new List<string>();

            try
            {
                string xmlContent = DownloadContent(xmlUrl);
                string xsdContent = DownloadContent(xsdUrl);

                XmlSchemaSet schemas = new XmlSchemaSet();
                using (StringReader xsdStringReader = new StringReader(xsdContent))
                using (XmlReader xsdReader = XmlReader.Create(xsdStringReader))
                {
                    schemas.Add(null, xsdReader);
                }

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                settings.Schemas = schemas;
                settings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings;
                settings.ValidationEventHandler += delegate (object sender, ValidationEventArgs e)
                {
                    errors.Add(e.Severity.ToString() + ": " + e.Message);
                };

                using (StringReader xmlStringReader = new StringReader(xmlContent))
                using (XmlReader reader = XmlReader.Create(xmlStringReader, settings))
                {
                    while (reader.Read())
                    {
                    }
                }

                if (errors.Count == 0)
                {
                    return "No errors are found";
                }

                return string.Join(Environment.NewLine, errors.ToArray());
            }
            catch (Exception ex)
            {
                if (errors.Count > 0)
                {
                    return string.Join(Environment.NewLine, errors.ToArray()) + Environment.NewLine + ex.Message;
                }

                return ex.Message;
            }
        }

        // Q2.2
        public static string Xml2Json(string xmlUrl)
        {
            string xmlContent = DownloadContent(xmlUrl);
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlContent);

            string jsonText = JsonConvert.SerializeXmlNode(doc, Newtonsoft.Json.Formatting.Indented);
            return jsonText;
        }

        // Helper method to download content from URL
        private static string DownloadContent(string url)
        {
            using (System.Net.WebClient client = new System.Net.WebClient())
            {
                return client.DownloadString(url);
            }
        }
    }
}
