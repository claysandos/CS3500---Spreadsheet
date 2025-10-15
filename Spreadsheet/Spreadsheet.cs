
using Microsoft.VisualBasic;
using SpreadsheetUtilities;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Text.Unicode;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SS
{
    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   None
    /// Date:      February 10, 2024
    /// Course:    CS3500, University of Utah, School of Computing
    /// Copyright: CS3500 & Clay Sandos - This work may not
    ///            be copied for use in Academic Coursework.
    /// 
    /// I, Clay Sandos, certify that I wrote this code from scratch and
    /// did not copy it in part or whole from another source. All
    /// references used in the completion of the assignments are cited
    /// in my README file.
    /// 
    /// File Contents
    ///
    /// Represents the complete modeling of a simple spreadsheet consisting of an infinite number of named cells containing a Name, Content, and Value. Cell names must
    /// not be empty, the first half must start with one or more letters, and the second half must end with one or more numbers - otherwise InvalidNameException is thrown.
    /// The cell contents can be a string, double, or Formula. If the contents is an empty string, the cell is empty. The value can be a string, double, or
    /// FormulaError. Variables refer to the value of a named Spreadsheet cell if it contains a double/formula. CircularException is thrown if a circular dependency is detected.
    /// Supports versioning, saving, and XML parsing. Nullable syntax enabled.
    /// 
    /// </summary>
    public class Spreadsheet : AbstractSpreadsheet
    {
        // Dictionary to keep track of all non-empty Cells
        Dictionary<string, Cell> allCells;

        // DependencyGraph to keep track of dependencies between non-empty Cells
        DependencyGraph spreadsheet;


        /// <summary>
        /// Default constructor
        /// </summary>
        public Spreadsheet() : this(s=>true, s=>s, "default")
        {

        }


        /// <summary>
        /// Three-argument Constructor to construct an empty Spreadsheet with specified isValid, normalize, and version parameters.
        /// </summary>
        /// <param name="isValid"> validation delegate </param>
        /// <param name="normalize"> normalization delegate </param>
        /// <param name="version"> version of file </param>
        public Spreadsheet(Func<string, bool> isValid, Func<string, string> normalize, string version) : base(isValid, normalize, version)
        {
            allCells = new Dictionary<string, Cell>();
            spreadsheet = new DependencyGraph();
            Changed = false;
        }


        /// <summary>
        /// Four-argument Constructor to construct a Spreadsheet from an existing saved Spreadsheet file
        /// </summary>
        /// <param name="filePath"> path of file </param>
        /// <param name="isValid"> validation delegate </param>
        /// <param name="normalize"> normalization delegate </param>
        /// <param name="version"> version of file </param>
        public Spreadsheet(string filePath, Func<string, bool> isValid, Func<string, string> normalize, string version) : this(isValid, normalize, version)
        {
            try
            {
                using(StreamReader reader = new StreamReader(filePath))
                {
                    XmlDocument document = new XmlDocument();
                    document.Load(reader);
                    // Default Namespace Manager
                    //XmlNamespaceManager manager = new XmlNamespaceManager(document.NameTable);
                    //string defaultNamespace = document.DocumentElement.GetNamespaceOfPrefix("");
                    //manager.AddNamespace("SS", defaultNamespace);

                    foreach (XmlNode node in document.SelectNodes("/spreadsheet/cell"))
                    {
                        string name = node.SelectSingleNode("name").InnerText;
                        string content = node.SelectSingleNode("contents").InnerText;
                        SetContentsOfCell(name, content);
                    }
                }
            }
            catch (Exception e)
            {
                throw new SpreadsheetReadWriteException("Error. " + e.Message);
            }
        }


        public override bool Changed { get; protected set; }


        public override object GetCellContents(string name)
        {
            string normalizedName = Normalize.Invoke(name);
            if (CheckName(normalizedName, IsValid))
            {
                if (allCells.TryGetValue(normalizedName, out Cell? cell))
                {
                    return cell.GetCellContent();
                }
                else
                {
                    // Empty cell
                    return "";
                }
            }
            else
            {
                throw new InvalidNameException();
            }
        }


        public override object GetCellValue(string name)
        {
            string normalizedName = Normalize.Invoke(name);
            if (CheckName(normalizedName, IsValid))
            {
                if (allCells.TryGetValue(normalizedName, out Cell? cell))
                {
                    return cell.GetCellValue();
                }
                else
                {
                    // Empty cell
                    return "";
                }
            }
            else
            {
                throw new InvalidNameException();
            }
        }


        public override IEnumerable<string> GetNamesOfAllNonemptyCells()
        {
            IEnumerable<string> cellNames = allCells.Keys;
            return cellNames;
        }


        public override string GetSavedVersion(string filename)
        {
            try
            {
                if (filename.Contains("\\") || filename.Contains(" ") || filename.Equals(""))
                {
                    throw new SpreadsheetReadWriteException("Error. Filename cannot be empty, contain '\\', or contain spaces.");
                }

                XmlDocument document = new XmlDocument();
                using (StreamReader reader = new StreamReader(filename))
                {
                    document.Load(reader);
                    return document.DocumentElement.GetAttribute("version");
                }
            }
            catch (Exception)
            {
                throw new SpreadsheetReadWriteException("error getting saved version, invalid filename.");
            }
        }


        public override string GetXML()
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = "    ";
            settings.Encoding = Encoding.UTF8;

            // Create XML Writer
            using (MemoryStream stream = new MemoryStream())
            using (XmlWriter xmlWriter = XmlWriter.Create(stream, settings))
            {
                xmlWriter.WriteStartDocument();
                // Starts "Spreadsheet"
                xmlWriter.WriteStartElement("spreadsheet");
                xmlWriter.WriteAttributeString("version", Version);

                foreach (string key in allCells.Keys)
                {
                    // Starts "Cell"
                    xmlWriter.WriteStartElement("cell");
                    xmlWriter.WriteElementString("name", allCells[key].GetCellName());

                    if (allCells[key].GetCellContent() is Formula)
                    {
                        xmlWriter.WriteElementString("contents", "=" + allCells[key].GetCellContent().ToString());
                    }
                    else
                    {
                        xmlWriter.WriteElementString("contents", allCells[key].GetCellContent().ToString());
                    }

                    // Ends "Cell"
                    xmlWriter.WriteEndElement();
                }
                // Ends "Spreadsheet"
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                xmlWriter.Flush();

                string result = Encoding.UTF8.GetString(stream.ToArray());
                Console.WriteLine(result);

                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }


        public override void Save(string filename)
        {
            if (filename.Contains(" ") || filename.Equals(""))
            {
                throw new SpreadsheetReadWriteException("Error. Filename cannot be empty, contain '\\', or contain spaces.");
            }

            if (!File.Exists(filename))
            {
                using (StreamWriter writer = File.CreateText(filename))
                {
                    writer.WriteLine(GetXML());
                }
            }
            else
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    writer.WriteLine(GetXML());
                }
            }

            Changed = false;
        }


        protected override IList<string> SetCellContents(string normalizedName, double number)
        {
            SetContents(normalizedName, number);

            return GetCellsToRecalculate(normalizedName).ToList();
        }


        protected override IList<string> SetCellContents(string normalizedName, string text)
        {
            SetContents(normalizedName, text);

            return GetCellsToRecalculate(normalizedName).ToList();
        }


        protected override IList<string> SetCellContents(string normalizedName, Formula formula)
        {
            object prevContent = GetCellContents(normalizedName);
            SetContents(normalizedName, formula);

            if (GetCellsToRecalculate(normalizedName) is CircularException)
            {
                SetContents(normalizedName, prevContent);
                throw new CircularException();
            }
            else
            {
                return GetCellsToRecalculate(normalizedName).ToList();
            }
        }
        

        public override IList<string> SetContentsOfCell(string name, string content)
        {
            string normalizedName = Normalize.Invoke(name);
            if (CheckName(normalizedName, IsValid))
            {
                if (content == "")
                {
                    SetContents(normalizedName, content);
                }
                else if(double.TryParse(content, out double num))
                {
                    SetCellContents(normalizedName, num);
                }

                else if(content.ElementAt(0) == '=')
                {
                    string equation = Normalize.Invoke(content.Replace("=", ""));
                    Formula formula = new Formula(equation, Normalize, IsValid);
                    SetCellContents(normalizedName, formula);
                }
                else
                {
                    SetCellContents(normalizedName, content);
                }
            }
            else
            {
                throw new InvalidNameException();
            }
            return GetCellsToRecalculate(normalizedName).ToList();
        }


        protected override IEnumerable<string> GetDirectDependents(string name)
        {
            string normalizedName = Normalize.Invoke(name);
            IEnumerable<string> dependentsEnum = spreadsheet.GetDependents(normalizedName);
            return dependentsEnum;
        }


        /// <summary>
        /// <para>
        /// Private helper method to check cell names.
        /// </para>
        /// 
        /// <para>
        /// Names must start with an underscore or letter, followed by any number of letters, digits, or underscores.
        /// </para>
        /// 
        /// <para>
        /// <param name="normalizedName"> normalized cell name, </param>
        /// <param name="isValid"> delegate to validate cell names </param>
        /// </para>
        /// 
        /// <para>
        /// <returns> returns true if the name is valid, false if not </returns>
        /// </para>
        /// </summary>
        private bool CheckName(string normalizedName, Func<string, bool> isValid)
        {
            if (normalizedName != null && normalizedName != "")
            {
                if (char.IsLetter(normalizedName, 0))
                {
                    bool number = false;
                    for (int j = 1; j < normalizedName.Length; j++)
                    {
                        if (char.IsDigit(normalizedName, j) && !number)
                        {
                            number = true;
                        }
                        else if ((char.IsLetter(normalizedName, j) && number) || (!char.IsLetterOrDigit(normalizedName, j)))
                        {
                            return false;
                        }
                    }

                    if (isValid.Invoke(normalizedName))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// <para>
        /// Private helper method to set the contents of cells.
        /// </para>
        /// 
        /// <para>
        /// Re-sets contents of existing cells and sets contents of new cells
        /// </para>
        /// 
        /// <para>
        /// If the contents is an empty string and the cell already exists, remove it. 
        /// </para>
        /// 
        /// <para>
        /// If the contents is an empty string and the cell doesn't exist, don't add it.
        /// </para>
        /// 
        /// <para>
        /// <param name="normalizedName"> normalized cell name, </param>
        /// <param name="contents"> cell contents, </param>
        /// <param name="allCells"> dictionary to keep track of all non-empty cells </param>
        /// </para>
        /// </summary>
        private void SetContents(string normalizedName, object contents)
        {
            if (!contents.Equals(null))
            {
                if (allCells.ContainsKey(normalizedName))
                {
                    if (contents.Equals(""))
                    {
                        VariableDependencyRemover(normalizedName);

                        DependentValueRecalculator(normalizedName, contents);

                        // Cell is empty, remove dependents after dependent values recalculated with ""
                        foreach (string dependent in GetDirectDependents(normalizedName))
                        {
                            spreadsheet.RemoveDependency(normalizedName, dependent);
                        }

                        // Remove Cell after dependents removed and values recalculated
                        allCells.Remove(normalizedName);
                        Changed = true;
                    }
                    else
                    {
                        VariableDependencyRemover(normalizedName);

                        // Replace cell after dependees removed, recalculate dependents
                        allCells[normalizedName] = new Cell(normalizedName, contents, Lookup);
                        Changed = true;

                        VariableDependencyAdder(normalizedName, contents);

                        DependentValueRecalculator(normalizedName, contents);
                    }
                }
                else
                {
                    if (!contents.Equals(""))
                    {
                        // Add new cell and its dependees, recalculate dependents
                        allCells.Add(normalizedName, new Cell(normalizedName, contents, Lookup));
                        Changed = true;

                        VariableDependencyAdder(normalizedName, contents);

                        DependentValueRecalculator(normalizedName, contents);
                    }
                }
            }
        }


        /// <summary>
        /// Private helper method to get the value of variables (cells) in a Formula
        /// </summary>
        /// <param name="normalizedName"> normalized cell name </param>
        /// <returns></returns>
        private double Lookup(string normalizedName)
        {
            if(double.TryParse(GetCellValue(normalizedName).ToString(), out double result))
            {
                return result;
            }
            else
            {
                throw new ArgumentException("Variable undefined.");
            }
        }


        /// <summary>
        /// Private helper method to remove a cell's variable dependencies
        /// </summary>
        /// <param name="normalizedName"> normalized cell name </param>
        private void VariableDependencyRemover(string normalizedName)
        {
            if (GetCellContents(normalizedName) is Formula)
            {
                Formula formula = (Formula)GetCellContents(normalizedName);
                // This cell depends on these other cells, remove dependencies
                foreach (string otherCell in formula.GetVariables())
                {
                    spreadsheet.RemoveDependency(otherCell, normalizedName);
                }
            }
        }


        /// <summary>
        /// Private helper method to add a cell's variable dependencies
        /// </summary>
        /// <param name="normalizedName"> normalized cell name </param>
        private void VariableDependencyAdder(string normalizedName, object contents)
        {
            if (contents is Formula)
            {
                Formula formula = (Formula)contents;
                // This cell depends on these other cells, add dependencies
                foreach (string otherCell in formula.GetVariables())
                {
                    spreadsheet.AddDependency(otherCell, normalizedName);
                }
            }
        }


        /// <summary>
        /// Private helper method to recalculate a cell's dependent values
        /// </summary>
        /// <param name="normalizedName"> normalized cell name </param>
        private void DependentValueRecalculator(string normalizedName, object contents)
        {
            if (contents.Equals(""))
            {
                // These other cells depend on this cell, recalculate their values
                foreach (string cellName in GetCellsToRecalculate(normalizedName))
                {
                    if (cellName == normalizedName)
                    {
                        allCells[cellName].SetCellContent("");
                    }
                    allCells[cellName].SetCellValue(allCells[cellName].GetCellContent(), Lookup);
                }
            }
            else
            {
                // These other cells depend on this cell, recalculate their values
                foreach (string cellName in GetCellsToRecalculate(normalizedName))
                {
                    if (cellName == normalizedName)
                    {
                        continue;
                    }
                    allCells[cellName].SetCellValue(allCells[cellName].GetCellContent(), Lookup);
                }
            }
        }


        /// <summary>
        /// Author:    Clay Sandos
        /// Partner:   None
        /// Date:      February 17, 2024
        /// Course:    CS3500, University of Utah, School of Computing
        /// Copyright: CS3500 & Clay Sandos - This work may not
        ///            be copied for use in Academic Coursework.
        /// 
        /// I, Clay Sandos, certify that I wrote this code from scratch and
        /// did not copy it in part or whole from another source. All
        /// references used in the completion of the assignments are cited
        /// in my README file.
        /// 
        /// File Contents
        ///
        /// <para>
        /// Cell class to hold the name, contents (string, double, Formula), and value (string, double, FormulaError) of a Cell
        /// </para>
        /// 
        /// <requires>
        /// The name that is passed in must be non-null and valid,
        /// The contents that is passed in must be non-null
        /// </requires>
        /// 
        /// </summary>
        public class Cell()
        {
            public string Name { get; set; }
            public object Content { get; set; }
            public object Value { get; set; }

            //private string Name = "";
            //private object Content = "";
            //private object Value = "";

            /// <summary>
            /// Cell constructor with name and a contents
            /// </summary>
            /// <param name="name"> cell name </param>
            /// <param name="contents"> cell contents </param>
            public Cell(string normalizedName, object contents, Func<string, double> lookup) : this()
            {
                Name = normalizedName;
                SetCellContent(contents);
                SetCellValue(contents, lookup);
            }

            /// <summary>
            /// Getter for Name
            /// </summary>
            /// <returns></returns>
            public string GetCellName()
            {
                return Name;
            }

            /// <summary>
            /// Getter for Content
            /// </summary>
            /// <returns></returns>
            public object GetCellContent()
            {
                return Content;
            }

            /// <summary>
            /// Setter for Content
            /// </summary>
            /// <param name="contents"> the contents to set </param>
            public void SetCellContent(object contents)
            {
                Content = contents;
            }

            /// <summary>
            /// Getter for Value
            /// </summary>
            /// <returns></returns>
            public object GetCellValue()
            {
                return Value;
            }

            /// <summary>
            /// Setter for Value
            /// </summary>
            public void SetCellValue(object contents, Func<string, double> lookup)
            {
                if(contents is string)
                {
                    Value = (string)contents;
                }
                else if (contents is double)
                {
                    Value = (double)contents;
                }
                else if (contents is Formula)
                {
                    Formula formula = (Formula)contents;
                    Value = formula.Evaluate(lookup);
                }
            }
        }
    }
}
