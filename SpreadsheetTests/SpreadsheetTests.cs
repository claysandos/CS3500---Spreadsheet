using Microsoft.VisualStudio.TestTools.UnitTesting;
using NuGet.Frameworks;
using SpreadsheetUtilities;
using SS;
using System;
namespace SpreadsheetTests
{
    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   None
    /// Date:      February 4, 2024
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
    /// This SpreadsheetTests MSTest project tests methods of Spreadsheet for use in my Spreadsheet program.
    /// 
    /// </summary>
    [TestClass]
    public class SpreadsheetTests
    {
        /// <summary>
        /// Tests that a CircularException is thrown when a circular dependency is detected between cells
        /// </summary>
        [TestMethod, ExpectedException(typeof(CircularException))]
        public void circularException()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=A3+2");
            spread.SetContentsOfCell("A2", "=A1+2");
            spread.SetContentsOfCell("A3", "=A2+2");
            Assert.Equals(spread.GetNamesOfAllNonemptyCells().Count(), 2);
        }

        /// <summary>
        /// Tests that a CircularException is thrown when a circular dependency is detected between cells, and the cell's content is reset to its previous
        /// </summary>
        [TestMethod, ExpectedException(typeof(CircularException))]
        public void circularExceptionReset()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=A3+2");
            spread.SetContentsOfCell("A2", "=A1+2");
            spread.SetContentsOfCell("A3", "=2+2");
            Assert.AreEqual(spread.GetCellContents("A3"), "2+2");
            spread.SetContentsOfCell("A3", "=A2+2");
            Assert.AreEqual(spread.GetCellContents("A3"), "2+2");
        }

        /// <summary>
        /// Tests that a CircularException is thrown when a circular dependency is detected between a cell's dependents
        /// </summary>
        [TestMethod, ExpectedException(typeof(CircularException))]
        public void circularExceptionDependents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=A3+A4");
            spread.SetContentsOfCell("A2", "=A1+A4");
            spread.SetContentsOfCell("A3", "=A2+A4");
            Assert.Equals(spread.GetNamesOfAllNonemptyCells().Count(), 2);
        }

        [TestMethod, ExpectedException(typeof(CircularException))]
        public void circularExceptions()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=A2+2");
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.GetCellContents("A2"), "");
        }

        /// <summary>
        /// Tests that a SpreadsheetReadWriteException is thrown if getting the saved version of an invalid file name
        /// </summary>
        [TestMethod, ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void getSavedVersionInvalid()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            spread.Save("save.txt");
            spread.GetSavedVersion("");
        }

        /// <summary>
        /// Tests that a SpreadsheetReadWriteException is thrown if constructing a Spreadsheet from ""
        /// </summary>
        [TestMethod, ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void saveAndConstructSpreadEmpty()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "4");
            spread.SetContentsOfCell("A3", "=A1+A2");
            spread.Save("empty.txt");
            Spreadsheet newSpread = new Spreadsheet("", s => true, s => s, "first");
        }

        /// <summary>
        /// Tests that a SpreadsheetReadWriteException is thrown if constructing a Spreadsheet from " "
        /// </summary>
        [TestMethod, ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void saveAndConstructSpreadSpace()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "4");
            spread.SetContentsOfCell("A3", "=A1+A2");
            spread.Save("space.txt");
            Spreadsheet newSpread = new Spreadsheet(" ", s => true, s => s, "first");
        }

        /// <summary>
        /// Tests that a SpreadsheetReadWriteException is thrown if constructing a Spreadsheet from null
        /// </summary>
        [TestMethod, ExpectedException(typeof(SpreadsheetReadWriteException))]
        public void saveAndConstructSpreadNull()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "4");
            spread.SetContentsOfCell("A3", "=A1+A2");
            spread.Save("null.txt");
            Spreadsheet newSpread = new Spreadsheet(null, s => true, s => s, "first");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when getting the contents of an invalid cell name
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellContentsInvalidName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello!");
            spread.GetCellContents("1A");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when getting the contents of a name with a special character
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellContentsSpecialChar()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello!");
            spread.GetCellContents("A$");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when getting the contents of an empty string name
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellContentsEmptyStringName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.GetCellContents("");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when getting the contents of a null name
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellContentsNullName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.GetCellContents(null);
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when getting the contents of a whitespace name
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellContentsWhiteSpaceName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.GetCellContents(" ");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an empty string name to a double contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsDoubleNullName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("", "2.0");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an empty string name to a string contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsStringNullName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("", "Hello!");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an empty string name to a Formula contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsFormulaNullName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("", "=2+2");
        }

        /// <summary>
        /// Tests that an ArgumentNullException is thrown when setting a string contents to null
        /// </summary>
        [TestMethod, ExpectedException(typeof(ArgumentNullException))]
        public void setCellContentsStringNull()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", null);
        }

        /// <summary>
        /// Tests that an ArgumentNullException is thrown when setting a formula contents to null
        /// </summary>
        [TestMethod, ExpectedException(typeof(ArgumentNullException))]
        public void setCellContentsFormulaNull()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", null);
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an invalid name to a double contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsDoubleInvalidName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("1_", "2.0");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an invalid name to a string contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsStringInvalidName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("$A", "Hello!");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown when setting an invalid name to a Formula contents
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void setCellContentsFormulaInvalidName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("2A", "=2+2");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown if the name is invalid
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellValueInvalidName()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            spread.GetCellValue("1A");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown if the name is invalid
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void getCellValueInvalidName2()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            spread.GetCellValue("A1A");
        }

        /// <summary>
        /// Tests that an InvalidNameException is thrown if the name doesn't pass the isValid delegate
        /// </summary>
        [TestMethod, ExpectedException(typeof(InvalidNameException))]
        public void isNotValid()
        {
            Spreadsheet spread = new Spreadsheet(s => false, s => s, "1.0");
            spread.SetContentsOfCell("A1", "2.0");
        }

        /// <summary>
        /// Tests that the cell is removed when setting a double contents to an empty string
        /// </summary>
        [TestMethod]
        public void setCellContentsDoubleNullContents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 1);
            spread.SetContentsOfCell("A1", "");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 0);
        }

        /// <summary>
        /// Tests that the cell is removed when setting a string contents to an empty string
        /// </summary>
        [TestMethod]
        public void setCellContentsStringNullContents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello!");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 1);
            spread.SetContentsOfCell("A1", "");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 0);
        }

        /// <summary>
        /// Tests that the cell is removed when setting a Formula contents to an empty string
        /// </summary>
        [TestMethod]
        public void setCellContentsFormulaNullContents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=2+2");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 1);
            spread.SetContentsOfCell("A1", "");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), 0);
        }

        /// <summary>
        /// Tests that a an empty string is returned when getting the contents of a cell that doesn't exist
        /// </summary>
        [TestMethod]
        public void getCellContentsDoesntExist()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello!");
            Assert.AreEqual(spread.GetCellContents("A3"), "");
        }

        /// <summary>
        /// Tests that a cell contents of string is properly set and got
        /// </summary>
        [TestMethod]
        public void setAndGetCellContentsString()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello!");
            Assert.AreEqual(spread.GetCellContents("A1"), "Hello!");
        }

        /// <summary>
        /// Tests that a cell contents of double is properly set and got
        /// </summary>
        [TestMethod]
        public void setAndGetCellContentsDouble()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "5.0");
            Assert.AreEqual(spread.GetCellContents("A1"), 5.0);
        }

        /// <summary>
        /// Tests that a cell contents of Formula is properly set and got
        /// </summary>
        [TestMethod]
        public void setAndGetCellContentsFormula()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=2 + 2");
            Assert.AreEqual(spread.GetCellContents("A1"), "2+2");
        }

        /// <summary>
        /// Tests that a cell contents of string is properly re-set
        /// </summary>
        [TestMethod]
        public void setCellContentsStringAlreadyExists()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hi");
            Assert.AreEqual(spread.GetCellContents("A1"), "Hi");
            spread.SetContentsOfCell("A1", "Hello");
            Assert.AreEqual(spread.GetCellContents("A1"), "Hello");
        }

        /// <summary>
        /// Tests that a cell contents of double is properly re-set
        /// </summary>
        [TestMethod]
        public void setCellContentsDoubleAlreadyExists()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            Assert.AreEqual(spread.GetCellContents("A1"), 2.0);
            spread.SetContentsOfCell("A1", "4.0");
            Assert.AreEqual(spread.GetCellContents("A1"), 4.0);
        }

        /// <summary>
        /// Tests that a cell contents of Formula is properly re-set
        /// </summary>
        [TestMethod]
        public void setCellContentsFormulaAlreadyExists()
        {
            Formula formula1 = new Formula("2+2");
            Formula formula2 = new Formula("4+4");
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=2+2");
            Assert.AreEqual(spread.GetCellContents("A1"), formula1);
            spread.SetContentsOfCell("A1", "=4+4");
            Assert.AreEqual(spread.GetCellContents("A1"), formula2);
        }

        /// <summary>
        /// Tests that an IEnumerable<string> of all non-empty cell names is properly returned
        /// </summary>
        [TestMethod]
        public void getNamesNonEmptyCells()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "1");
            spread.SetContentsOfCell("A2", "2");
            spread.SetContentsOfCell("A3", "3");
            string[] list = ["A1", "A2", "A3"];
            for(int i = 0; i < list.Length; i++)
            {
                Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().ToArray().GetValue(i), list[i]);
            }
        }

        /// <summary>
        /// Tests that an IEnumerable<string> of all non-empty cell names is properly returned when there are no cells
        /// </summary>
        [TestMethod]
        public void getNamesNoCells()
        {
            Spreadsheet spread = new Spreadsheet();
            List<string> list = new List<string>();
            IEnumerable<string> num = list;
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), num.Count());
        }

        /// <summary>
        /// Tests that SetCellContents properly returns a HashSet<string> of all direct/indirect dependents for a Formula
        /// </summary>
        [TestMethod]
        public void setCellContentsFormulaDependents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.SetContentsOfCell("A1", "=2+2").Count(), 2);
        }

        /// <summary>
        /// Tests that SetCellContents properly returns a HashSet<string> of all direct/indirect dependents for a double
        /// </summary>
        [TestMethod]
        public void setCellContentsDoubleDependents()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.SetContentsOfCell("A1", "2.0").Count(), 2);
        }

        /// <summary>
        /// Tests that SetCellContents properly returns a HashSet<string> of all direct/indirect dependents for a string
        /// </summary>
        [TestMethod]
        public void setCellContentsStringDependents()
        {
            Spreadsheet spread = new Spreadsheet();
            Assert.AreEqual(spread.SetContentsOfCell("A1", "Hi").Count(), 1);
        }

        /// <summary>
        /// Tests that GetCellValue properly returns a double value
        /// </summary>
        [TestMethod]
        public void getCellValueDouble()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            Assert.AreEqual(spread.GetCellValue("A1"), 2.0);
        }

        /// <summary>
        /// Tests that GetCellValue properly returns a string value
        /// </summary>
        [TestMethod]
        public void getCellValueString()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "Hello there!");
            Assert.AreEqual(spread.GetCellValue("A1"), "Hello there!");
        }

        /// <summary>
        /// Tests that GetCellValue properly returns a Formula value
        /// </summary>
        [TestMethod]
        public void getCellValueFormula()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=2+2");
            Assert.AreEqual(spread.GetCellValue("A1"), 4.0);
        }

        /// <summary>
        /// Tests that GetCellValue properly returns a Formula value with variables
        /// </summary>
        [TestMethod]
        public void getCellValueFormulaVars()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "=2+2");
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.GetCellValue("A2"), 6.0);
        }

        /// <summary>
        /// Tests that GetCellValue properly returns an empty string if the cell is empty
        /// </summary>
        [TestMethod]
        public void getCellValueEmpty()
        {
            Spreadsheet spread = new Spreadsheet();
            Assert.AreEqual(spread.GetCellValue("A1"), "");
        }

        /// <summary>
        /// Tests that setting a Formula to an empty string will remove its dependents and dependees
        /// </summary>
        [TestMethod]
        public void setContentsOfCellEmptyDependent()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.SetContentsOfCell("A1", "=2+2").Count(), 2);
            Assert.AreEqual(spread.SetContentsOfCell("A2", "").Count(), 1);
            Assert.AreEqual(spread.SetContentsOfCell("A1", "=2+2").Count(), 1);
        }

        /// <summary>
        /// Tests that setting a double to an empty string will remove its dependents
        /// </summary>
        [TestMethod]
        public void setContentsOfCellEmptyDependee()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.SetContentsOfCell("A1", "2.0").Count(), 2);
            Assert.AreEqual(spread.SetContentsOfCell("A1", "").Count(), 1);
        }

        /// <summary>
        /// Tests that a variable with no value sets the Formula value to a FormulaError
        /// </summary>
        [TestMethod]
        public void getCellValueFormulaEmptyVars()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.GetCellValue("A2").GetType(), typeof(FormulaError));
        }

        /// <summary>
        /// Tests that re-setting a cell value will recalculate its dependents' values
        /// </summary>
        [TestMethod]
        public void resetCellValueRecalculated()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.GetCellValue("A2"), 4.0);
            spread.SetContentsOfCell("A1", "4");
            Assert.AreEqual(spread.GetCellValue("A2"), 6.0);
        }

        /// <summary>
        /// Tests that re-setting a cell value to "" will recalculate its dependents' values to a FormulaError
        /// </summary>
        [TestMethod]
        public void resetCellValueRecalculatedFormulaError()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "=A1+2");
            Assert.AreEqual(spread.GetCellValue("A2"), 4.0);
            spread.SetContentsOfCell("A1", "");
            Assert.AreEqual(spread.GetCellValue("A2").GetType(), typeof(FormulaError));
        }

        /// <summary>
        /// Tests that Save properly writes the Spreadsheet to a file, and the filePath constructor properly constructors
        /// a Spreadsheet from it
        /// </summary>
        [TestMethod]
        public void saveAndConstructSpread()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2");
            spread.SetContentsOfCell("A2", "4");
            spread.SetContentsOfCell("A3", "=A1+A2");
            spread.Save("firstsave.txt");
            Spreadsheet newSpread = new Spreadsheet("firstsave.txt", s => true, s => s, "first");
            Assert.AreEqual(spread.GetNamesOfAllNonemptyCells().Count(), newSpread.GetNamesOfAllNonemptyCells().Count());
        }

        /// <summary>
        /// Tests that getSavedVersion properly returns default Spreadsheet version information
        /// </summary>
        [TestMethod]
        public void getSavedVersionDefault()
        {
            Spreadsheet spread = new Spreadsheet();
            spread.SetContentsOfCell("A1", "2.0");
            spread.Save("default.txt");
            Assert.AreEqual(spread.GetSavedVersion("default.txt"), "default");
        }

        /// <summary>
        /// Tests that getSavedVersion properly returns custom Spreadsheet version information
        /// </summary>
        [TestMethod]
        public void getSavedVersionCustom()
        {
            Spreadsheet spread = new Spreadsheet(s => true, s => s, "first");
            spread.SetContentsOfCell("A1", "2.0");
            spread.Save("first.txt");
            Assert.AreEqual(spread.GetSavedVersion("first.txt"), "first");
        }
    }
}