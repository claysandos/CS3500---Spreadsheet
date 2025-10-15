using System.Security.AccessControl;
using Microsoft.Maui.Controls;
using CommunityToolkit.Maui;
using SS;
using CommunityToolkit.Maui.Storage;
using System.IO;
using System.Threading;
using System.Text;
using SpreadsheetUtilities;

namespace GUI
{
    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   Noah Senesac
    /// Date:      March 3, 2024
    /// Course:    CS3500, University of Utah, School of Computing
    /// Copyright: CS3500, Clay Sandos, Noah Senesac - This work may not
    ///            be copied for use in Academic Coursework.
    /// 
    /// We, Clay Sandos & Noah Senesac, certify that we wrote this code from scratch and
    /// did not copy it in part or whole from another source. All
    /// references used in the completion of the assignments are cited
    /// in our README file.
    /// 
    /// File Contents
    ///
    /// Represents the "Controller" portion of the Spreadsheet solution.
    /// 
    /// </summary>
    public partial class MainPage : ContentPage
    {
        /// <summary>
        /// Cancellation token for cancelling file processes
        /// </summary>
        CancellationTokenSource cancelTokenSource = null;



        /// <summary>
        /// Dictionary to hold all cells/entries in the Spreadsheet
        /// </summary>
        private Dictionary<string, Entry> GridEntries = new Dictionary<string, Entry>();



        /// <summary>
        /// Spreadsheet to model cells and the relationships between them
        /// </summary>
        Spreadsheet sheet;


        
        /// <summary>
        /// Main method
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            sheet = new Spreadsheet(s => true, s => s.ToUpper(), "six");
        }



        /// <summary>
        /// When the page is loaded, build the grid and focus the first cell (A1)
        /// </summary>
        /// <param name="sender"> NOT USED </param>
        /// <param name="e"> NOT USED </param>
        private void OnPageLoaded(object sender, EventArgs e)
        {
            const int columns = 26;
            const int rows = 99;
            buildGrid(columns, rows);

            GridEntries.TryGetValue("A1", out Entry result);
            result.Focus();
        }



        /// <summary>
        /// Opens the help menu
        /// </summary>
        /// <param name="sender"> NOT USED </param>
        /// <param name="e"> NOT USED </param>
        async void HelpMenu(object sender, EventArgs e)
        {
            await DisplayAlert("Help", "Enter - Set cell, Tab - Next cell, CTRL S - Save, CTRL N - New, CTRL O - Open\nContents bar sets the contents of the last cell focused.", "Ok");
        }



        /// <summary>
        /// Opens a new empty Spreadsheet
        /// If the current Spreadsheet is modified: warns the user that creating a new Spreadsheet will override it, asks to save
        /// </summary>
        /// <param name="sender"> NOT USED </param>
        /// <param name="e"> NOT USED </param>
        async void FileMenuNew(object sender, EventArgs e)
        {
            if(sheet.Changed == true)
            {
                bool answer = await DisplayAlert("Warning", "Creating a new file will override current file\nWould you like to continue?", "Yes", "No");
                if(answer == true)
                {
                    newSheet();
                }
            }
        }



        /// <summary>
        /// Opens the existing Spreadsheet specified by the user
        /// If the current Spreadsheet is modified: warns the user that opening a new Spreadsheet will override it, asks to save
        /// </summary>
        /// <param name="sender"> NOT USED </param>
        /// <param name="e"> NOT USED </param>
        async void FileMenuOpenAsync(object sender, EventArgs e)
        {
            cancelTokenSource = new CancellationTokenSource();
            var cancelToken = cancelTokenSource.Token;

            if (sheet.Changed == true)
            {
                checkSave();
            }

            openFile(cancelToken);
        }



        /// <summary>
        /// Saves the modified Spreadsheet at the directory specified by the user
        /// </summary>
        /// <param name="sender"> NOT USED </param>
        /// <param name="e"> NOT USED </param>
        async void FileMenuSaveAsync(object sender, EventArgs e)
        {
            using var stream = new MemoryStream(Encoding.Default.GetBytes(sheet.GetXML()));
            var fileSaverResult = await FileSaver.Default.SaveAsync("spreadsheet.sprd", stream);

            if (!fileSaverResult.IsSuccessful)
            {
                return;
            }

            await DisplayAlert("Saved", "New Spreadsheet has been saved", "OK");
        }



        /// <summary>
        /// Sets the cell name and contents
        /// Sets the CellInfoWidgets to the new cell name, value, and contents
        /// Displays the cell value as the cell text
        /// </summary>
        /// <param name="sender"> Used to get the completed cell </param>
        /// <param name="e"> NOT USED </param>
        private async void OnEntryComplete(object sender, EventArgs e)
        {
            Entry entry = sender as Entry;
            string otherName = null;
            string name = entry.Placeholder;

            otherName = await completeEntry(entry, otherName, name);
        }



        /// <summary>
        /// Sets the CellInfoWidgets to the existing cell name, value, and contents
        /// Displays the cell contents as the cell text
        /// </summary>
        /// <param name="sender"> Used to get the focused cell </param>
        /// <param name="e"> NOT USED </param>
        private void OnEntryFocus(object sender, EventArgs e)
        {
            Entry entry = sender as Entry;
            string name = entry.Placeholder;

            focusEntry(entry, name);
        }



        /// <summary>
        /// Redisplays the cell value as the cell text
        /// </summary>
        /// <param name="sender"> Used to get the unfocused cell </param>
        /// <param name="e"> NOT USED </param>
        private void OnEntryUnfocus(object sender, EventArgs e)
        {
            Entry entry = sender as Entry;
            string name = entry.Placeholder;
            GridEntries[name].Text = sheet.GetCellValue(name).ToString();
        }



        /// <summary>
        /// Private helper method for opening a file using FilePicker
        /// </summary>
        /// <param name="token"></param>
        private async void openFile(CancellationToken token)
        {
            var customFile =
                new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new [] { ".sprd" } },
                    { DevicePlatform.macOS, new [] { ".sprd" } }
                });

            FileResult? fileResult = null;

            fileResult = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = customFile
            });

            if(fileResult == null)
            {
                return;
            }

            sheet = new Spreadsheet(fileResult.FullPath, s=>GridEntries.ContainsKey(s), s => s.ToUpper(), "six");

            foreach (string entry in sheet.GetNamesOfAllNonemptyCells())
            {
                GridEntries[entry].Text = sheet.GetCellValue(entry).ToString();
            }

            this.FindByName<Label>("value").Text = "";
            this.FindByName<Label>("name").Text = "";
            this.FindByName<Entry>("contents").Text = "";

            await DisplayAlert("Loaded", "New Spreadsheet has been loaded\nNumber of cells populated: " + sheet.GetNamesOfAllNonemptyCells().Count(), "OK");
        }



        /// <summary>
        /// Private helper method to check if the user wants to save their file before overriding
        /// </summary>
        private async void checkSave()
        {
            bool answer = await DisplayAlert("Warning", "Opening a new file will override current file\nWould you like to save?", "Yes", "No");
            if (answer == true)
            {
                FileMenuSaveAsync(this, EventArgs.Empty);
            }
        }



        /// <summary>
        /// Private helper method to create a new spreadsheet
        /// Prompts the user to continue and/or save their modified spreadsheet
        /// </summary>
        private async void newSheet()
        {
            checkSave();

            foreach (string entry in sheet.GetNamesOfAllNonemptyCells())
            {
                GridEntries[entry].Text = "";
            }

            sheet = new Spreadsheet();
            this.FindByName<Label>("value").Text = "";
            this.FindByName<Label>("name").Text = "";
            this.FindByName<Entry>("contents").Text = "";
        }



        /// <summary>
        /// Private helper method to set the contents of a cell
        /// Sets the name, value, and contents widgets
        /// Recalculates all cell values
        /// </summary>
        /// <param name="entry"> completed entry </param>
        /// <param name="otherName"> name of last focused entry to complete (contents widget) </param>
        /// <param name="name"> name of entry to complete </param>
        /// <returns> modified cell name </returns>
        private async Task<string> completeEntry(Entry entry, string otherName, string name)
        {
            if (name == "CONTENTS")
            {
                otherName = this.FindByName<Label>("name").Text;
                sheet.SetContentsOfCell(otherName.ToUpper(), entry.Text);
                GridEntries[otherName].Text = sheet.GetCellValue(otherName).ToString();

                this.FindByName<Label>("value").Text = sheet.GetCellValue(otherName).ToString();
                this.FindByName<Entry>("contents").Text = sheet.GetCellContents(otherName).ToString();
            }
            else if (name != "CONTENTS")
            {
                bool error = false;
                this.FindByName<Label>("name").Text = name.ToUpper();
                try
                {
                    sheet.SetContentsOfCell(name.ToUpper(), entry.Text);
                }
                catch (InvalidNameException)
                {
                    await DisplayAlert("Invalid Name", "Invalid cell name used in formula, detected in cell: " + name, "Ok");
                    error = true;
                }
                catch (CircularException)
                {
                    await DisplayAlert("Circular Exception", "Circular dependency detected in cell: " + name, "Ok");
                    error = true;
                }
                catch (FormulaFormatException)
                {
                    await DisplayAlert("Invalid Formula", "Invalid formula detected in cell: " + name, "Ok");
                    error = true;
                }

                if (!error)
                {
                    entry.Text = sheet.GetCellValue(name).ToString();
                    this.FindByName<Label>("value").Text = entry.Text;
                    this.FindByName<Entry>("contents").Text = sheet.GetCellContents(name).ToString();
                }
            }

            // Update values of affected cells
            foreach (string cellName in sheet.GetNamesOfAllNonemptyCells())
            {
                GridEntries[cellName].Text = sheet.GetCellValue(cellName).ToString();
            }

            return otherName;
        }



        /// <summary>
        /// Private helper method to focus an entry
        /// Sets the background color to pink
        /// </summary>
        /// <param name="entry"> entry to focus </param>
        /// <param name="name"> name of entry to focus </param>
        private void focusEntry(Entry entry, string name)
        {
            this.FindByName<Label>("name").Text = name;

            this.FindByName<Label>("value").Text = entry.Text;

            this.FindByName<Entry>("contents").Text = sheet.GetCellContents(name).ToString();

            GridEntries[name].Text = sheet.GetCellContents(name).ToString();
        }



        /// <summary>
        /// Builds a number of columns (x) by number of rows (y) Spreadsheet grid of labels and cells
        /// Adds all cells to a Dictionary: Key = name, Value = cell
        /// Checks if the cell has been focused or completed
        /// </summary>
        /// <param name="columns"> grid width (x) </param>
        /// <param name="rows"> grid height (y) </param>
        private void buildGrid(int columns, int rows)
        {
            for (int i = -1; i < columns; i++)
            {
                if (i == -1)
                {
                    TopLabels.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 40,
                        WidthRequest = 150,
                        HorizontalOptions = LayoutOptions.Center,
                        Content =
                            new Label
                            {
                                Text = $"{"Labels"}",
                                BackgroundColor = Color.FromRgb(200, 200, 250),
                                HorizontalTextAlignment = TextAlignment.Center
                            }
                    });

                }
                else
                {
                    TopLabels.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 40,
                        WidthRequest = 150,
                        HorizontalOptions = LayoutOptions.Center,
                        Content =
                            new Label
                            {
                                Text = $"{(char)('A' + i)}",
                                BackgroundColor = Color.FromRgb(200, 200, 250),
                                HorizontalTextAlignment = TextAlignment.Center
                            }
                    });
                }
            }

            for (int j = 1; j <= rows; j++)
            {
                LeftLabels.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 40,
                        WidthRequest = 150,
                        HorizontalOptions = LayoutOptions.Center,
                        Content =
                            new Label
                            {
                                Text = $"{j}",
                                BackgroundColor = Color.FromRgb(200, 200, 250),
                                HorizontalTextAlignment = TextAlignment.Center
                            }
                    });
            }

            for (int k = 1; k <= rows; k++)
            {
                var gridRow = new HorizontalStackLayout();
                for (int l = 0; l < columns; l++)
                {
                    Entry entry = new Entry
                    {
                        Style = (Style)Resources["CellStyle"],
                        Text = $"{""}",
                        HorizontalTextAlignment = TextAlignment.Center,
                        VerticalTextAlignment = TextAlignment.Center,
                        Placeholder = String.Concat(((char)('A' + l)) + "" + k)
                    };
                    entry.Completed += OnEntryComplete;
                    entry.Focused += OnEntryFocus;
                    entry.Unfocused += OnEntryUnfocus;
                    gridRow.Add(
                        new Border
                        {
                            Stroke = Color.FromRgb(0, 0, 0),
                            StrokeThickness = 1,
                            HeightRequest = 40,
                            WidthRequest = 150,
                            HorizontalOptions = LayoutOptions.Center,
                            Content = entry
                        }); ;
                    
                    if(!GridEntries.TryGetValue(entry.Placeholder.ToUpper(), out Entry result))
                        GridEntries.Add(entry.Placeholder.ToUpper(), entry);
                }
                Grid.Add(gridRow);
            }
        }
    }
}
