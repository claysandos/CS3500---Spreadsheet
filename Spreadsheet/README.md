```
Author:     Clay Sandos
Partner:    None
Course:     CS3500, University of Utah, School of Computing
GitHub ID:  claysandos
Repo:       https://github.com/uofu-cs3500-spring24/spreadsheet-claysandos
Date:       18-February-2024 11:20 PM
Project:    Spreadsheet
Copyright:  CS3500 and Clay Sandos - This work may not be copied for use in Academic Coursework.
```

# Comments to Evaluators:

My work stands on its own.

# Assignment Specific Topics

Represents the complete modeling of a simple spreadsheet consisting of an infinite number of named cells containing a Name, Content, and Value. Cell names must 
not be empty, the first half must start with one or more letters, and the second half must end with one or more numbers - otherwise InvalidNameException is thrown. 
The cell contents can be a string, double, or Formula. If the contents is an empty string, the cell is empty. The value can be a string, double, or FormulaError. 
Variables refer to the value of a named Spreadsheet cell if it contains a double/formula. CircularException is thrown if a circular dependency is detected.
Supports versioning, saving, and XML parsing. Nullable syntax enabled.

# Consulted Peers:

I haven't consulted anyone.

# References:

	1. how to access JSON object in C# [duplicate] - https://stackoverflow.com/questions/16459155/how-to-access-json-object-in-c-sharp
	2. XPath Examples - https://learn.microsoft.com/en-us/previous-versions/dotnet/netframework-4.0/ms256086(v=vs.100)
	3. How to select nodes with XPath in C#? - https://stackoverflow.com/questions/1100156/how-to-select-nodes-with-xpath-in-c