using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.Schema;
using Newtonsoft.Json;

namespace ConsoleApp1
{
    public class Submission
    {
        public static string xmlURL = "https://raw.githubusercontent.com/Valuno/ideal-funicular/main/NationalParks.xml";
            public static string xmlErrorURL = "https://raw.githubusercontent.com/Valuno/ideal-funicular/main/NationalParksErrors.xml";
                public static string xsdURL = "https://raw.githubusercontent.com/Valuno/ideal-funicular/main/NationalParks.xsd";

                    public static void Main(string[] args)
                    {
                        try
                        {
                            string result = Verification(xmlURL, xsdURL);
                            Console.WriteLine(result);

                            result = Verification(xmlErrorURL, xsdURL);
                            Console.WriteLine(result);

                            result = Xml2Json(xmlURL);
                            Console.WriteLine(result);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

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
                                errors.Add(e.Message);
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

                    public static string Xml2Json(string xmlUrl)
                    {
                        try
                        {
                            string xmlContent = DownloadContent(xmlUrl);
                            XmlDocument doc = new XmlDocument();
                            doc.LoadXml(xmlContent);

                            return JsonConvert.SerializeXmlNode(doc.DocumentElement, Newtonsoft.Json.Formatting.Indented);
                        }
                        catch (Exception ex)
                        {
                            return ex.Message;
                        }
                    }

                    private static string DownloadContent(string url)
                    {
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                        request.Method = "GET";
                        request.UserAgent = "Mozilla/5.0";

                        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                        using (Stream stream = response.GetResponseStream())
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            return reader.ReadToEnd();
                        }
                    }
    }
}
