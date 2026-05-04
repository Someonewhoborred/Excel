//0xxxxxxxxxxxxxx
//y
//y
//y
//y
using System.Diagnostics;
using System.Xml;
using Microsoft.VisualBasic;
using System.Text;
using System.IO;
using System.Dynamic;

///Error code 0000 = Tanimlanmamis girdi veya hatali basilmis tus ihtimali
///Error code 0001 = array yazdirmada Cakisma var
///Error code AV01 = Yanlis tip type girdisi
///Error code AV02 = eksik ya da fazla bilgi girildi
/// Error code CL01 = CLear oparasyonlari icin yazilan cagirma/selection yanlis yazilmistir ve bu yuzden okunmamistir.
/// Error code *01 = eksik ya da fazla bilgi girildi
/// Error code +01 = eksik ya da fazla bilgi girildi
/// Error code /01 = eksik ya da fazla bilgi girildi
/// Error code -01 = eksik ya da fazla bilgi girildi
/// kendi error tespit codelarim
/// 
/// 
/// 
/// 
/// 
/// A=0
/// 1=0
/// B=1
/// 2=1
/// 
/* CELL num ogrenme
 int Column = Convert.ToInt16(cell[0]) - 65;
   string holder1 = cell.Substring(1);
 int Row = int.Parse(holder1) - 1;
*/
/// 
/// 
/// 
/// 
/// 
/// 
/// Hocam bunu okuyorsaniz ben bu odevi tum talihsizliklere karsi teslim etmeyi basarmisin demektir.
/// hocam benim bilgisaayrim 9 Aralikta ssd si ariza yasadi herseyi sildi ve ben bu odevi tekrardan 10 Aralik aksamindan bu vakte yetistirdim
/// kodun en az %80 i ni en bastan tekrardan yazdim eski kodumun cok benzeri
/// sadece hatalari aramak icin vaktim olmadigindan hata bulmada AI dan yardim aldim
/// ama tum hatalari kendim duzelttim.
/// VE EN ONEMLILERINDEN 
/// file operasyonlarini daha yeni isledik ve ben son derslerin ilk yarilarini kacirdim bu yuzden file ops ta yardim aldim\
/// iyi gunler
/// 
/// 

Console.Clear();
//max(15,10)




// spreadsheet file path used for persistence
// keep the path the user had originally; update only via file content
// StreamReader was here before but was unused - we'll load/save with dedicated functions below












int[,] ints = new int[15, 10];
string?[,] strings = new string?[15, 10];
int CurrentRowCount = 8;
int CurrentColumnCount = 5;
bool commandworked = false;
bool[,,] Assigned = new bool[15, 10, 2];
// 0 = string / 1 = integer
for (int i = 0; i < Assigned.GetLength(0); i++)
{
    for (int j = 0; j < Assigned.GetLength(1); j++)
    {
        Assigned[i, j, 0] = false;
        Assigned[i, j, 1] = false;
    }
}

// File path for persistence (same path the program originally referenced)
string filePath = "C:\\Users\\Victus\\OneDrive\\yedekleme alanı Tarama\\Masaüstü\\spreadsheet.txt";
// Attempt to load the spreadsheet state from file
LoadFromFile(filePath, ints, strings, Assigned, ref CurrentRowCount, ref CurrentColumnCount);

while (true)
{
    Console.Clear();
    Console.SetCursorPosition(0, 0);
    commandworked = false;
    FullDisplay(CurrentColumnCount, CurrentRowCount, ints, strings, Assigned);
    Console.SetCursorPosition(0, 20);
    for (int i = 0; i < 15; i++)
    {
        Console.WriteLine("                                                  ");
    }
    Console.SetCursorPosition(0, 20);
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write(" AssignValue \n ClearCell \n ClearAll \n AddRow \n AddColumn \n Copy \n CopyColumn \n CopyRow \n X \n XColumn \n XRow \n *, +, /, - \n # \n Cell(exp:A1) \n ");
    Console.ForegroundColor = ConsoleColor.White;
    Console.SetCursorPosition(0, 34);
    for (int i = 0; i < 10; i++)
    {
        Console.WriteLine("                                                  ");
    }
    Console.SetCursorPosition(0, 34);
    Console.Write("Choose your operation: ");

    string Input1 = (Console.ReadLine() ?? "").ToUpper(); //command
    if (Input1.StartsWith("ASS") || Input1.StartsWith("CLE") || Input1.StartsWith("ADD") || Input1.StartsWith("COP") || Input1.StartsWith("X") || Input1.StartsWith("*") || Input1.StartsWith("+") || Input1.StartsWith("/") || Input1.StartsWith("-") || Input1.StartsWith("#") || Input1 == "AV" || Input1 == "CLC" || Input1 == "CLA" || Input1 == "AR" || Input1 == "AC" || Input1 == "C" || Input1 == "CC" || Input1 == "CR" || Input1 == "X" || Input1 == "XR" || Input1 == "XC" || Input1 == "CELL")
    {
        if (Input1 == "ASSIGNVALUE" || Input1.StartsWith("ASS") || Input1 == "AV")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("(Assignvalue_ cell,type,value) \n Assignvalue_ ");
            Console.ForegroundColor = ConsoleColor.White;
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');
            if (Info.Length != 3)
            {
                Console.Write("wrong number of data. Error code AV02");
                Console.ReadLine();
            }
            else
            {
                Info[0] = Info[0].ToUpper();
                Info[1] = Info[1].ToUpper();
                ASSIGNVALUE(Info[0], Info[1], Info[2], ints, strings, Assigned);
                Console.WriteLine("Success");
            }
        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1.StartsWith("CLEAR") || Input1 == "CLC" || Input1 == "CLA")
        {
            if (Input1 == "CLEARCELL" || Input1 == "CLC")
            {
                Console.Write("Cell: ");
                Console.ForegroundColor = ConsoleColor.Green;
                string? cell = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
                cell = cell.ToUpper();
                ClearCell(cell, ints, strings, Assigned);
                FullDisplay(CurrentColumnCount, CurrentRowCount, ints, strings, Assigned);
                Console.SetCursorPosition(0, 34);
                commandworked = true;
                if (commandworked == true)
                {
                    Console.WriteLine("Success");
                    Console.ReadLine();
                }
                else if (commandworked == false)
                {
                    Console.WriteLine("Error code CL01");
                    Console.ReadLine();
                }
            }
            if (Input1 == "CLEARALL" || Input1 == "CLA")
            {

                ClearALL(ints, strings, Assigned);
                commandworked = true;
            }
            if (commandworked == true)
            {
                Console.WriteLine("Success");
                Console.ReadLine();
            }
            else if (commandworked == false)
            {
                Console.WriteLine("Error code CL01");
                Console.ReadLine();
            }
        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1.StartsWith("ADD") || Input1 == "AR" || Input1 == "AC")
        {
            if (Input1 == "ADDROW" || Input1 == "AR")
            {
                if (CurrentRowCount == 15) { Console.Write("Maximum row"); Console.ReadLine(); continue; }
                Console.Write("Row_NUM (1-based): ");
                int RowNumInput = int.Parse(Console.ReadLine());
                if (RowNumInput < 1 || RowNumInput > CurrentRowCount)
                {
                    Console.Write("Illegal position assignment!"); Console.ReadLine(); continue;
                }
                int RowNum = RowNumInput - 1;
                Console.Write("Direction(up or down): ");
                string? Direction = Console.ReadLine();
                Direction = Direction.ToUpper();
                CurrentRowCount = ADDROW(RowNum, Direction, ints, strings, Assigned, CurrentRowCount);

            }
            if (Input1 == "ADDCOLUMN" || Input1 == "AC")
            {
                if (CurrentColumnCount == 15) { Console.Write("Maximum column"); Console.ReadLine(); continue; }
                Console.Write("Column_NUM: ");
                string? holder = Console.ReadLine();
                holder = holder.ToUpper();
                int ColumnNum = Convert.ToInt16(holder[0]) - 65;
                if (ColumnNum < 0 || ColumnNum > CurrentColumnCount)
                {
                    Console.Write("Illegal position assignment!"); Console.ReadLine(); continue;
                }
                Console.Write("Direction: ");
                string? Direction = Console.ReadLine();
                Direction = Direction.ToUpper();
                CurrentColumnCount = ADDCOLUMN(ColumnNum, Direction, ints, strings, Assigned, CurrentColumnCount);
            }

        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1.StartsWith("COP") || Input1 == "C" || Input1 == "CC" || Input1 == "CR")
        {
            if (Input1 == "COPY" || Input1 == "C")
            {
                Console.Write("Cell 1: ");
                string? cell1 = Console.ReadLine();
                Console.Write("to Cell 2: ");
                string? cell2 = Console.ReadLine();
                int Column1 = Convert.ToInt16(cell1[0]) - 65;
                string holder1 = cell1.Substring(1);
                int Row1 = int.Parse(holder1) - 1;
                int Column2 = Convert.ToInt16(cell2[0]) - 65;
                string holder2 = cell2.Substring(1);
                int Row2 = int.Parse(holder2) - 1;
                Copy(Row1, Row2, Column1, Column2, ints, strings, Assigned);
            }
            if (Input1 == "COPYCOLUMN" || Input1 == "CC")
            {
                Console.Write("Column 1");
                string? column1 = Console.ReadLine();
                Console.Write("to Column 2");
                string? column2 = Console.ReadLine();
                int Column1 = Convert.ToInt16(column1[0]) - 65;
                int Column2 = Convert.ToInt16(column2[0]) - 65;
                CopyColumn(Column1, Column2, ints, strings, Assigned);
            }
            if (Input1 == "COPYROW" || Input1 == "CR")
            {
                Console.Write("Row1: ");
                string? row1 = Console.ReadLine();
                Console.Write("to Row 2: ");
                string? row2 = Console.ReadLine();
                int Row1 = int.Parse(row1) - 1;
                int Row2 = int.Parse(row2) - 1;
                CopyRow(Row1, Row2, ints, strings, Assigned);

            }

        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1.StartsWith("X") || Input1 == "XR" || Input1 == "XC")
        {
            if (Input1 == "X")
            {
                Console.Write("Cell 1: ");
                string? cell1 = Console.ReadLine();
                Console.Write("to Cell 2: ");
                string? cell2 = Console.ReadLine();
                int Column1 = Convert.ToInt16(cell1[0]) - 65;
                string holder1 = cell1.Substring(1);
                int Row1 = int.Parse(holder1) - 1;
                int Column2 = Convert.ToInt16(cell2[0]) - 65;
                string holder2 = cell2.Substring(1);
                int Row2 = int.Parse(holder2) - 1;
                X(Row1, Row2, Column1, Column2, ints, strings, Assigned);
            }
            if (Input1 == "XCOLUMN" || Input1 == "XC")
            {
                Console.Write("Column 1");
                string? column1 = Console.ReadLine();
                Console.Write("to Column 2");
                string? column2 = Console.ReadLine();
                int Column1 = Convert.ToInt16(column1[0]) - 65;
                int Column2 = Convert.ToInt16(column2[0]) - 65;
                Xcolumn(Column1, Column2, ints, strings, Assigned);
            }
            if (Input1 == "XROW" || Input1 == "XR")
            {
                Console.Write("Row1: ");
                string? row1 = Console.ReadLine();
                Console.Write("to Row 2: ");
                string? row2 = Console.ReadLine();
                int Row1 = int.Parse(row1) - 1;
                int Row2 = int.Parse(row2) - 1;
                Xrow(Row1, Row2, ints, strings, Assigned);
            }

        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1 == "#")
        {
            Console.Write("Input Cell locations (example A1,A2,A3): ");
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');

            if (Info.Length != 3)
            {
                Console.Write("wrong number of data. Error code *01");
                Console.ReadLine();
            }
            else
            {
                Info[0] = Info[0].ToUpper();
                Info[1] = Info[1].ToUpper();
                Info[2] = Info[2].ToUpper();

                ENCRYPT(Info[0], Info[1], Info[2], ints, strings, Assigned);
            }


        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1 == "*")
        {
            Console.Write("Input Cell locations (example A1,A2,A3)");
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');
            if (Info.Length != 3)
            {
                Console.Write("wrong number of data. Error code *01");
                Console.ReadLine();
            }
            else
            {
                Info[0] = Info[0].ToUpper();
                Info[1] = Info[1].ToUpper();
                Info[2] = Info[2].ToUpper();
                MULT(Info[0], Info[1], Info[2], ints, strings, Assigned);
            }

        }
        if (Input1 == "+")
        {
            Console.Write("Input Cell locations (example min A1,A2,A3 - max A1,A2,A3,A4)");
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');
            if (Info.Length != 3 || Info.Length != 4)
            {
                Console.Write("wrong number of data. Error code +01");
                Console.ReadLine();
            }
            else
            {
                for (int i = 0; i < Info.Length; i++)
                {
                    Info[i] = Info[i].ToUpper();
                }
                ADDITION(Info.Length, Info[0], Info[1], Info[2], Info[3], ints, strings, Assigned);
            }

        }
        if (Input1 == "/")
        {
            Console.Write("Input Cell locations (example A1,A2,A3)");
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');
            if (Info.Length != 3)
            {
                Console.Write("wrong number of data. Error code /01");
                Console.ReadLine();
            }
            else
            {
                for (int i = 0; i < Info.Length; i++)
                {
                    Info[i] = Info[i].ToUpper();
                }
                Divide(Info[0], Info[1], Info[2], ints, strings, Assigned);
            }

        }
        if (Input1 == "-")
        {
            Console.Write("Input Cell locations (example A1,A2,A3)");
            string? holder = Console.ReadLine();
            string[] Info = holder.Split(',');
            if (Info.Length != 3)
            {
                Console.Write("wrong number of data. Error code -01");
                Console.ReadLine();
            }
            else
            {
                for (int i = 0; i < Info.Length; i++)
                {
                    Info[i] = Info[i].ToUpper();
                }
                Extraction(Info[0], Info[1], Info[2], ints, strings, Assigned);
            }

        }
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------
        if (Input1 == "CELL")
        {
            Console.Write("Cell: ");
            Console.ForegroundColor = ConsoleColor.Green;
            string? cell = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.White;
            cell = cell.ToUpper();
            int Column = Convert.ToInt16(cell[0]) - 65;
            string holder1 = cell.Substring(1);
            int Row = int.Parse(holder1) - 1;
            if (!Assigned[Row, Column, 1] && !Assigned[Row, Column, 0])
            {
                //Empty
                Console.ReadLine();
            }
            else if (Assigned[Row, Column, 1] && strings[Row, Column] == null)
            {
                Console.Write(ints[Row, Column]);
                Console.ReadLine();
            }
            else if (Assigned[Row, Column, 0] && strings[Row, Column] != null)
            {
                Console.Write(strings[Row, Column]);
                Console.ReadLine();
            }


        }
        Console.Write("Operation is done!"); // it doesnt mean it was succesfull
        Console.ReadLine();
        // Persist changes after each operation
        SaveToFile(filePath, ints, strings, Assigned, CurrentRowCount, CurrentColumnCount);
    }
    else
    {
        Console.Write("Unrecognized Input Error code 0000");
        Console.ReadLine();
    }
}
















//-----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void FullDisplay(int CurrentColumnCount, int CurrentRowCount, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    ScreenTemplate(CurrentColumnCount, CurrentRowCount);
    for (int i = 0; i < CurrentRowCount; i++)
    {
        for (int j = 0; j < CurrentColumnCount; j++)
        {
            string holder = Convert.ToString(ints[i, j]);
            Console.SetCursorPosition(9 + j * 10, i + 2);
            if (!Assigned[i, j, 0] && !Assigned[i, j, 1])
            {
                //Empty
            }
            else if (Assigned[i, j, 1] && strings[i, j] == null)
            {
                if (holder.Length > 5)
                {
                    holder = holder.Substring(0, 5);
                    Console.Write(holder + "_");
                }
                else
                    Console.Write(holder);
            }
            else if (Assigned[i, j, 0] && strings[i, j] != null)
            {
                if (strings[i, j].Length > 5)
                {
                    string holder2 = strings[i, j].Substring(0, 5);
                    Console.Write(holder2 + "_");
                }
                else Console.Write(strings[i, j]);
            }
            else if (ints[i, j] != 0 && strings[i, j] != null && Assigned[i, j, 1] && Assigned[i, j, 0])
            {
                Console.Write("Error code 0001");
                Console.ReadLine();
            }
        }
    }
}
static void ScreenTemplate(int CurrentColumnCount, int CurrentRowCount)
{
    Console.SetCursorPosition(8, 2);
    for (int i = 0; i <= CurrentColumnCount; i++)
    {
        for (int j = 0; j < CurrentRowCount; j++)
        {

            Console.SetCursorPosition(8 + i * 10, j + 2);
            Console.Write("|");
        }
    }
    for (int i = 0; i < CurrentColumnCount; i++)
    {
        Console.SetCursorPosition(15 + i * 10, 0);
        Console.Write(Convert.ToChar(65 + i));
        Console.SetCursorPosition(15 + i * 10, 1);
        Console.Write("-");
    }
    for (int i = 0; i < CurrentRowCount; i++)
        if (i < 9)
        {
            Console.SetCursorPosition(7, i + 2);
            Console.Write(i + 1);
        }
        else
        {
            Console.SetCursorPosition(6, i + 2);
            Console.Write(i + 1);
        }
}
//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void ASSIGNVALUE(string cell, string type, string value, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    int Column = Convert.ToInt16(cell[0]) - 65;
    string holder1 = cell.Substring(1);
    int Row = int.Parse(holder1) - 1;
    if (type == "INT" || type == "İNT")
    {
        int valueI = int.Parse(value);
        ints[Row, Column] = valueI;
        Assigned[Row, Column, 1] = true;
        Assigned[Row, Column, 0] = false;
        strings[Row, Column] = null;
    }
    else if (type == "STRING" || type == "STRİNG" || type.StartsWith("STR"))
    {
        strings[Row, Column] = value;
        Assigned[Row, Column, 0] = true;
        Assigned[Row, Column, 1] = false;
    }
    else
    {
        Console.SetCursorPosition(0, 0);
        Console.Write("Error code AV01");
        Console.Read();
    }



}
//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void ClearCell(string cell, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    int Column = Convert.ToInt16(cell[0]) - 65;
    string holder1 = cell.Substring(1);
    int Row = int.Parse(holder1) - 1;
    ints[Row, Column] = 0;
    strings[Row, Column] = null;
    Assigned[Row, Column, 0] = false;
    Assigned[Row, Column, 1] = false;
}
static void ClearALL(int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    for (int i = 0; i < 15; i++)
    {
        for (int j = 0; j < 10; j++)
        {
            ints[i, j] = 0;
            strings[i, j] = null;
            Assigned[i, j, 0] = false;
            Assigned[i, j, 1] = false;
        }
    }
}
//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static int ADDROW(int rownum, string Direction, int[,] ints, string?[,] strings, bool[,,] Assigned, int CurrentRowCount)
{
    if (Direction == "UP")
    {
        for (int i = CurrentRowCount - 1; i >= rownum; i--)
        {
            for (int k = 0; k < 10; k++)
            {
                ints[i + 1, k] = ints[i, k];
                strings[i + 1, k] = strings[i, k];
                Assigned[i + 1, k, 1] = Assigned[i, k, 1];
                Assigned[i + 1, k, 0] = Assigned[i, k, 0];
            }
        }
        for (int i = 0; i < 10; i++)
        {
            ints[rownum, i] = 0;
            strings[rownum, i] = null;
            Assigned[rownum, i, 1] = false;
            Assigned[rownum, i, 0] = false;

        }
    }
    if (Direction == "DOWN")
    {
        for (int i = CurrentRowCount - 1; i >= rownum + 1; i--)
        {
            for (int k = 0; k < 10; k++)
            {
                ints[i + 1, k] = ints[i, k];
                strings[i + 1, k] = strings[i, k];
                Assigned[i + 1, k, 1] = Assigned[i, k, 1];
                Assigned[i + 1, k, 0] = Assigned[i, k, 0];
            }
        }
        for (int i = 0; i < 10; i++)
        {
            ints[rownum + 1, i] = 0;
            strings[rownum + 1, i] = null;
            Assigned[rownum + 1, i, 1] = false;
            Assigned[rownum + 1, i, 0] = false;

        }
    }

    CurrentRowCount++;
    return CurrentRowCount;
}
static int ADDCOLUMN(int columnnum, string Direction, int[,] ints, string?[,] strings, bool[,,] Assigned, int CurrentColumnCount)
{
    if (Direction == "RIGHT")
    {
        for (int i = CurrentColumnCount - 1; i >= columnnum + 1; i--)
        {
            for (int k = 0; k < 15; k++)
            {
                ints[i, k + 1] = ints[i, k];
                strings[i, k + 1] = strings[i, k];
                Assigned[i, k + 1, 1] = Assigned[i, k, 1];
                Assigned[i, k + 1, 0] = Assigned[i, k, 0];
            }
        }
        for (int i = 0; i < 10; i++)
        {
            ints[i, columnnum + 1] = 0;
            strings[i, columnnum + 1] = null;
            Assigned[i, columnnum + 1, 1] = false;
            Assigned[i, columnnum + 1, 0] = false;
        }

    }
    if (Direction == "LEFT")
    {
        for (int i = CurrentColumnCount - 1; i >= columnnum; i--)
        {
            for (int k = 0; k < 15; k++)
            {
                ints[k, i + 1] = ints[k, i];
                strings[k, i + 1] = strings[k, i];
                Assigned[k, i + 1, 1] = Assigned[k, i, 1];
                Assigned[k, i + 1, 0] = Assigned[k, i, 0];
            }
        }
        for (int i = 0; i < 10; i++)
        {
            ints[i, columnnum] = 0;
            strings[i, columnnum] = null;
            Assigned[i, columnnum, 1] = false;
            Assigned[i, columnnum, 0] = false;

        }
    }

    CurrentColumnCount++;
    return CurrentColumnCount;
}

//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void Copy(int row1, int row2, int column1, int column2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    if (Assigned[row1, column1, 0] == true && Assigned[row1, column1, 1] == false)
    {
        Assigned[row2, column2, 0] = true;
        Assigned[row2, column2, 1] = false;
        ints[row2, column2] = 0;
        strings[row2, column2] = strings[row1, column1];
    }
    if (Assigned[row1, column1, 1] == true && Assigned[row1, column1, 0] == false)
    {
        Assigned[row2, column2, 1] = true;
        Assigned[row2, column2, 0] = false;
        strings[row2, column2] = null;
        ints[row2, column2] = ints[row1, column1];
    }
}
static void CopyRow(int row1, int row2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    for (int i = 0; i < 10; i++)
    {
        Assigned[row2, i, 0] = Assigned[row1, i, 0];
        Assigned[row2, i, 1] = Assigned[row1, i, 1];
        ints[row2, i] = ints[row1, i];
        strings[row2, i] = strings[row1, i];
    }
}
static void CopyColumn(int column1, int column2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    for (int i = 0; i < 15; i++)
    {
        Assigned[i, column2, 0] = Assigned[i, column1, 0];
        Assigned[i, column2, 1] = Assigned[i, column1, 1];
        ints[i, column2] = ints[i, column1];
        strings[i, column2] = strings[i, column1];
    }
}

//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void X(int row1, int row2, int column1, int column2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    Copy(row1, row2, column1, column2, ints, strings, Assigned);
    Assigned[row1, column1, 0] = false;
    Assigned[row1, column1, 1] = false;
    ints[row1, column1] = 0;
    strings[row1, column1] = null;
}
static void Xrow(int row1, int row2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    CopyRow(row1, row2, ints, strings, Assigned);
    for (int i = 0; i < 10; i++)
    {
        Assigned[row1, i, 0] = false;
        Assigned[row1, i, 1] = false;
        ints[row1, i] = 0;
        strings[row1, i] = null;
    }
}
static void Xcolumn(int column1, int column2, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    CopyColumn(column1, column2, ints, strings, Assigned);
    for (int i = 0; i < 15; i++)
    {
        Assigned[i, column1, 0] = false;
        Assigned[i, column1, 1] = false;
        ints[i, column1] = 0;
        strings[i, column1] = null;
    }
}

//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void ENCRYPT(string cell1, string cell2, string outputCell,
                    int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    // -----------------------------
    // 1) CELL → row/column çöz
    // -----------------------------
    int c1 = cell1[0] - 'A';
    int r1 = int.Parse(cell1.Substring(1)) - 1;

    int c2 = cell2[0] - 'A';
    int r2 = int.Parse(cell2.Substring(1)) - 1;

    int outC = outputCell[0] - 'A';
    int outR = int.Parse(outputCell.Substring(1)) - 1;

    // -----------------------------
    // 2) Hücre tiplerini al
    // -----------------------------
    string type1, type2, val1, val2;

    // cell1
    if (Assigned[r1, c1, 1]) // integer
    {
        type1 = "integer";
        val1 = ints[r1, c1].ToString();
    }
    else if (Assigned[r1, c1, 0]) // string
    {
        type1 = "string";
        val1 = strings[r1, c1]!;
    }
    else
    {
        Console.WriteLine("Illegal operation! Unassigned cell cannot be used!");
        return;
    }

    // cell2
    if (Assigned[r2, c2, 1]) // integer
    {
        type2 = "integer";
        val2 = ints[r2, c2].ToString();
    }
    else if (Assigned[r2, c2, 0]) // string
    {
        type2 = "string";
        val2 = strings[r2, c2]!;
    }
    else
    {
        Console.WriteLine("Illegal operation! Unassigned cell cannot be used!");
        return;
    }

    // -----------------------------
    // 3) Tip kontrolü
    // -----------------------------
    if (type1 == "string" && type2 == "string")
    {
        Console.WriteLine("Illegal operation! String - String operation is not allowed!");
        return;
    }

    if (type1 == "integer" && type2 == "integer")
    {
        Console.WriteLine("Illegal operation! Integer - Integer operation is not allowed!");
        return;
    }

    // -----------------------------
    // 4) Integer değerini bul
    // -----------------------------
    int shift;
    string text;

    if (type1 == "integer")
    {
        shift = int.Parse(val1);
        text = val2;
    }
    else
    {
        shift = int.Parse(val2);
        text = val1;
    }

    // -----------------------------
    // 5) Aralık kontrolü
    // -----------------------------
    if (shift < -20 || shift > 30)
    {
        Console.WriteLine("The integer parameter should be in [-20, 30]");
        return;
    }

    // -----------------------------
    // 6) Şifreleme işlemi
    // -----------------------------
    string result = "";

    foreach (char ch in text)
    {
        char enc = (char)(ch + shift);
        result += enc;
    }

    // -----------------------------
    // 7) Sonucu output hücresine yaz
    // -----------------------------
    strings[outR, outC] = result;

    Assigned[outR, outC, 0] = true;   // string atandı
    Assigned[outR, outC, 1] = false;  // integer değil

    Console.WriteLine("Operation is done!");
}
//----------------------------------------------------------------------------------------------------------------------------------------------------------------
static void MULT(string cel_1, string cel_2, string cel_3, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    string holderholder = "";
    int Column1 = Convert.ToInt16(cel_1[0]) - 65;
    string holder1 = cel_1.Substring(1);
    int Row1 = int.Parse(holder1) - 1;
    int Column2 = Convert.ToInt16(cel_2[0]) - 65;
    string holder2 = cel_2.Substring(1);
    int Row2 = int.Parse(holder2) - 1;
    int Column3 = Convert.ToInt16(cel_3[0]) - 65;
    string holder3 = cel_3.Substring(1);
    int Row3 = int.Parse(holder3) - 1;
    if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 0] == true)
    {
        Console.WriteLine("Illegal operation! \n String – String operation is not allowed!");
        return;
    }
    if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 1] == true)
    {
        if (ints[Row2, Column2] > 0)
        {
            for (int i = 0; i < ints[Row2, Column2]; i++)
            {
                holderholder += strings[Row1, Column1];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row2, Column2] == 0)
        {
            holderholder = " ";
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row2, Column2] < 0)
        {
            string holderholderholder = strings[Row1, Column1];
            string reversed = "";
            for (int i = holderholderholder.Length - 1; i >= 0; i--)
            {
                reversed += holderholderholder[i];
            }
            for (int i = 0; i < ints[Row2, Column2]; i++)
            {
                holderholder += reversed;
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
    }

    if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 0] == true)
    {
        if (ints[Row1, Column1] > 0)
        {
            for (int i = 0; i < ints[Row1, Column1]; i++)
            {
                holderholder += strings[Row2, Column2];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row1, Column1] == 0)
        {
            holderholder = " ";
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row1, Column1] < 0)
        {
            string holderholderholder = strings[Row2, Column2];
            string reversed = "";
            for (int i = holderholderholder.Length - 1; i >= 0; i--)
            {
                reversed += holderholderholder[i];
            }
            for (int i = 0; i < ints[Row2, Column2]; i++)
            {
                holderholder += reversed;
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
    }
    if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 1] == true)
    {
        ints[Row3, Column3] = ints[Row1, Column1] * ints[Row2, Column2];
        Assigned[Row3, Column3, 1] = true;
        Assigned[Row3, Column3, 0] = false;
        strings[Row3, Column3] = null;
    }
}
static void ADDITION(int Infonum, string cel_1, string cel_2, string cel_3, string cel_4, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    bool en_az_1_tane_string_ve_integer_var; //my personal flagim :D HICBIR ISE YARAMIYOR SUAN
    int stringler = 0;
    int integerlar = 0; //baska yontem gelmedi aklima
    string HOLDER = "";
    int Counter = 0;
    string holderholder = "";
    int Column1 = Convert.ToInt16(cel_1[0]) - 65;
    string holder1 = cel_1.Substring(1);
    int Row1 = int.Parse(holder1) - 1;
    int Column2 = Convert.ToInt16(cel_2[0]) - 65;
    string holder2 = cel_2.Substring(1);
    int Row2 = int.Parse(holder2) - 1;
    int Column3 = Convert.ToInt16(cel_3[0]) - 65;
    string holder3 = cel_3.Substring(1);
    int Row3 = int.Parse(holder3) - 1;
    int Column4 = Convert.ToInt16(cel_4[0]) - 65;
    string holder4 = cel_4.Substring(1);
    int Row4 = int.Parse(holder4) - 1;

    if (Infonum == 4)
    {

        if (Assigned[Row1, Column1, 0] == true) { stringler++; }
        if (Assigned[Row1, Column1, 1] == true) { integerlar++; }
        if (Assigned[Row2, Column2, 0] == true) { stringler++; }
        if (Assigned[Row2, Column2, 1] == true) { integerlar++; }
        if (Assigned[Row3, Column3, 0] == true) { stringler++; }
        if (Assigned[Row3, Column3, 1] == true) { integerlar++; }
        if (stringler != 0 && integerlar != 0)
        {
            Console.Write("Concatenation operation will be applied! \n Please select letter case: ");
            string choice = Console.ReadLine();
            if (choice == "up")
            {
                if (Assigned[Row1, Column1, 0] == true) { HOLDER += strings[Row1, Column1].ToUpper(); }
                if (Assigned[Row1, Column1, 1] == true) { HOLDER += Convert.ToString(ints[Row1, Column1]); }
                if (Assigned[Row2, Column2, 0] == true) { HOLDER += strings[Row2, Column2].ToUpper(); }
                if (Assigned[Row2, Column2, 1] == true) { HOLDER += Convert.ToString(ints[Row2, Column2]); }
                if (Assigned[Row3, Column3, 0] == true) { HOLDER += strings[Row3, Column3].ToUpper(); }
                if (Assigned[Row3, Column3, 1] == true) { HOLDER += Convert.ToString(ints[Row3, Column3]); }
                strings[Row4, Column4] = HOLDER;
                Assigned[Row4, Column4, 0] = true;
                Assigned[Row4, Column4, 1] = false;
                ints[Row4, Column4] = 0;
            }
            if (choice == "low")
            {
                if (Assigned[Row1, Column1, 0] == true) { HOLDER += strings[Row1, Column1].ToLower(); }
                if (Assigned[Row1, Column1, 1] == true) { HOLDER += Convert.ToString(ints[Row1, Column1]); }
                if (Assigned[Row2, Column2, 0] == true) { HOLDER += strings[Row2, Column2].ToLower(); }
                if (Assigned[Row2, Column2, 1] == true) { HOLDER += Convert.ToString(ints[Row2, Column2]); }
                if (Assigned[Row3, Column3, 0] == true) { HOLDER += strings[Row3, Column3].ToLower(); }
                if (Assigned[Row3, Column3, 1] == true) { HOLDER += Convert.ToString(ints[Row3, Column3]); }
                strings[Row4, Column4] = HOLDER;
                Assigned[Row4, Column4, 0] = true;
                Assigned[Row4, Column4, 1] = false;
                ints[Row4, Column4] = 0;
            }

        }
        if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 0] == true && Assigned[Row3, Column3, 0] == true)
        {
            holderholder = strings[Row1, Column1] + " " + strings[Row2, Column2] + " " + strings[Row3, Column3];
            strings[Row4, Column4] = holderholder;
            Assigned[Row4, Column4, 0] = true;
            Assigned[Row4, Column4, 1] = false;
            ints[Row4, Column4] = 0;
        }
        if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 1] == true && Assigned[Row3, Column3, 1] == true)
        {
            Counter = ints[Row1, Column1] + ints[Row2, Column2] + ints[Row3, Column3];
            ints[Row4, Column4] = Counter;
            Assigned[Row4, Column4, 1] = true;
            Assigned[Row4, Column4, 0] = false;
            strings[Row4, Column4] = null;
        }

    }
    if (Infonum == 3)
    {
        if (Assigned[Row1, Column1, 0] == true) stringler++;
        if (Assigned[Row1, Column1, 1] == true) integerlar++;
        if (Assigned[Row2, Column2, 0] == true) stringler++;
        if (Assigned[Row2, Column2, 1] == true) integerlar++;
        if (stringler != 0 && integerlar != 0)
        {
            Console.Write("Concatenation operation will be applied! \n Please select letter case: ");
            string choice = Console.ReadLine();
            if (choice == "up")
            {
                if (Assigned[Row1, Column1, 0] == true) { HOLDER += strings[Row1, Column1].ToUpper(); }
                if (Assigned[Row1, Column1, 1] == true) { HOLDER += Convert.ToString(ints[Row1, Column1]); }
                if (Assigned[Row2, Column2, 0] == true) { HOLDER += strings[Row2, Column2].ToUpper(); }
                if (Assigned[Row2, Column2, 1] == true) { HOLDER += Convert.ToString(ints[Row2, Column2]); }
                strings[Row3, Column3] = HOLDER;
                Assigned[Row3, Column3, 0] = true;
                Assigned[Row3, Column3, 1] = false;
                ints[Row3, Column3] = 0;
            }
            if (choice == "low")
            {
                if (Assigned[Row1, Column1, 0] == true) { HOLDER += strings[Row1, Column1].ToLower(); }
                if (Assigned[Row1, Column1, 1] == true) { HOLDER += Convert.ToString(ints[Row1, Column1]); }
                if (Assigned[Row2, Column2, 0] == true) { HOLDER += strings[Row2, Column2].ToLower(); }
                if (Assigned[Row2, Column2, 1] == true) { HOLDER += Convert.ToString(ints[Row2, Column2]); }
                strings[Row3, Column3] = HOLDER;
                Assigned[Row3, Column3, 0] = true;
                Assigned[Row3, Column3, 1] = false;
                ints[Row3, Column3] = 0;
            }
        }

        if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 0] == true)
        {
            holderholder = strings[Row1, Column1] + " " + strings[Row2, Column2];
            strings[Row3, Column3] = holderholder;
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;

        }
        if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 1] == true)
        {
            Counter = ints[Row1, Column1] + ints[Row2, Column2];
            ints[Row3, Column3] = Counter;
            Assigned[Row3, Column3, 1] = true;
            Assigned[Row3, Column3, 0] = false;
            strings[Row3, Column3] = null;
        }

    }

}
static void Divide(string cel_1, string cel_2, string cel_3, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    string holderholder = "";
    int Column1 = Convert.ToInt16(cel_1[0]) - 65;
    string holder1 = cel_1.Substring(1);
    int Row1 = int.Parse(holder1) - 1;
    int Column2 = Convert.ToInt16(cel_2[0]) - 65;
    string holder2 = cel_2.Substring(1);
    int Row2 = int.Parse(holder2) - 1;
    int Column3 = Convert.ToInt16(cel_3[0]) - 65;
    string holder3 = cel_3.Substring(1);
    int Row3 = int.Parse(holder3) - 1;
    if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 0] == true)
    {
        Console.WriteLine("Illegal operation! \n String – String operation is not allowed!");
        return;
    }
    if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 1] == true)
    {
        if (ints[Row2, Column2] > 0)
        {
            for (int i = 0; i < strings[Row1, Column1].Length / ints[Row2, Column2]; i++)
            {
                holderholder += strings[Row1, Column1][i];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row2, Column2] == 0)
        {
            Console.WriteLine("MATH ERROR");
            Console.ReadLine();
        }
        if (ints[Row2, Column2] < 0)
        {
            string holderholderholder = strings[Row1, Column1];
            string reversed = "";
            for (int i = holderholderholder.Length - 1; i >= 0; i--)
            {
                reversed += holderholderholder[i];
            }
            for (int i = 0; i < strings[Row1, Column1].Length / ints[Row2, Column2]; i++)
            {
                holderholder += reversed[i];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
    }
    if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 0] == true)
    {
        if (ints[Row1, Column1] > 0)
        {
            for (int i = 0; i < strings[Row2, Column2].Length / ints[Row1, Column1]; i++)
            {
                holderholder += strings[Row2, Column2][i];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }
        if (ints[Row1, Column1] == 0)
        {
            Console.WriteLine("MATH ERROR");
            Console.ReadLine();
        }
        if (ints[Row1, Column1] < 0)
        {
            string holderholderholder = strings[Row2, Column2];
            string reversed = "";
            for (int i = holderholderholder.Length - 1; i >= 0; i--)
            {
                reversed += holderholderholder[i];
            }
            for (int i = 0; i < strings[Row2, Column2].Length / ints[Row1, Column1]; i++)
            {
                holderholder += reversed[i];
            }
            Assigned[Row3, Column3, 0] = true;
            Assigned[Row3, Column3, 1] = false;
            ints[Row3, Column3] = 0;
            strings[Row3, Column3] = holderholder;
        }

    }
    if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 1] == true)
    {
        if (ints[Row1, Column1] != 0 || ints[Row2, Column2] != 0)
        {
            ints[Row3, Column3] = ints[Row1, Column1] / ints[Row2, Column2];
            Assigned[Row3, Column3, 1] = true;
            Assigned[Row3, Column3, 0] = false;
            strings[Row3, Column3] = null;
        }
        else
        {
            Console.WriteLine("MATH ERROR");
            Console.ReadLine();
        }
    }


}
static void Extraction(string cel_1, string cel_2, string cel_3, int[,] ints, string?[,] strings, bool[,,] Assigned)
{
    string HOLDER = "";
    int Holder = 0;
    int stringler = 0;
    int integerlar = 0;
    int Column1 = Convert.ToInt16(cel_1[0]) - 65;
    string holder1 = cel_1.Substring(1);
    int Row1 = int.Parse(holder1) - 1;
    int Column2 = Convert.ToInt16(cel_2[0]) - 65;
    string holder2 = cel_2.Substring(1);
    int Row2 = int.Parse(holder2) - 1;
    int Column3 = Convert.ToInt16(cel_3[0]) - 65;
    string holder3 = cel_3.Substring(1);
    int Row3 = int.Parse(holder3) - 1;
    if (Assigned[Row1, Column1, 0] == true) stringler++;
    if (Assigned[Row1, Column1, 1] == true) integerlar++;
    if (Assigned[Row2, Column2, 0] == true) stringler++;
    if (Assigned[Row2, Column2, 1] == true) integerlar++;
    if (stringler != 0 && integerlar != 0)
    {
        if (Assigned[Row1, Column1, 0] == true) { HOLDER = strings[Row1, Column1]; }
        if (Assigned[Row1, Column1, 1] == true) { if (ints[Row1, Column1] > 32 && 127 > ints[Row1, Column1]) { Holder = ints[Row1, Column1]; } } else { Console.WriteLine("Illegal operation! \n The integer parameter should be in [33, 126]"); Console.ReadLine(); return; }
        if (Assigned[Row2, Column2, 0] == true) { HOLDER = strings[Row2, Column2]; }
        if (Assigned[Row2, Column2, 1] == true) { if (ints[Row2, Column2] > 32 && 127 > ints[Row2, Column2]) { Holder = ints[Row2, Column2]; } } else { Console.WriteLine("Illegal operation! \n The integer parameter should be in [33, 126]"); Console.ReadLine(); return; }
        char the_true_Holder = Convert.ToChar(Holder);
        for (int i = 0; i < HOLDER.Length; i++)
        {
            if (HOLDER[i] != the_true_Holder)
            {
                string the_fake_holder = "";
                the_fake_holder += HOLDER[i];
            }
        }

    }
    if (Assigned[Row1, Column1, 0] == true && Assigned[Row2, Column2, 0] == true)
    {
        RemoveSubstring(strings[Row1, Column1], strings[Row2, Column2]);
    }
    if (Assigned[Row1, Column1, 1] == true && Assigned[Row2, Column2, 1] == true)
    {
        int Counter = ints[Row1, Column1] + ints[Row2, Column2];
        ints[Row3, Column3] = Counter;
        Assigned[Row3, Column3, 1] = true;
        Assigned[Row3, Column3, 0] = false;
        strings[Row3, Column3] = null;
    }
}
static string RemoveSubstring(string s1, string s2)
{
    // Hangisi kısa hangisi uzun?
    string longStr = s1.Length >= s2.Length ? s1 : s2;
    string shortStr = s1.Length < s2.Length ? s1 : s2;

    // Kısa string uzun string içinde geçiyorsa tümünü sil
    return longStr.Replace(shortStr, "");
}


//------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
//FILE icin AI dan yardim aldim

// Save and Load functions to persist spreadsheet state
static void SaveToFile(string filePath, int[,] ints, string?[,] strings, bool[,,] Assigned, int currentRowCount, int currentColumnCount)
{
    string? dir = Path.GetDirectoryName(filePath);
    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
    using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
    {
        sw.WriteLine(currentRowCount + "," + currentColumnCount);
        for (int r = 0; r < currentRowCount; r++)
        {
            for (int c = 0; c < currentColumnCount; c++)
            {
                if (Assigned[r, c, 0])
                {
                    string valueB64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(strings[r, c] ?? string.Empty));
                    sw.WriteLine($"{r},{c},STR,{valueB64}");
                }
                else if (Assigned[r, c, 1])
                {
                    sw.WriteLine($"{r},{c},INT,{ints[r, c]}");
                }
            }
        }
    }
}

static void LoadFromFile(string filePath, int[,] ints, string?[,] strings, bool[,,] Assigned, ref int currentRowCount, ref int currentColumnCount)
{
    if (!File.Exists(filePath)) return;
    string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
    if (lines.Length == 0) return;
    string[] header = lines[0].Split(',');
    if (header.Length >= 2 && int.TryParse(header[0], out int rows) && int.TryParse(header[1], out int cols))
    {
        if (rows >= 1 && rows <= ints.GetLength(0)) currentRowCount = rows;
        if (cols >= 1 && cols <= ints.GetLength(1)) currentColumnCount = cols;
    }

    // Clear arrays
    for (int i = 0; i < ints.GetLength(0); i++)
    {
        for (int j = 0; j < ints.GetLength(1); j++)
        {
            ints[i, j] = 0;
            strings[i, j] = null;
            Assigned[i, j, 0] = false;
            Assigned[i, j, 1] = false;
        }
    }

    for (int li = 1; li < lines.Length; li++)
    {
        string[] parts = lines[li].Split(new[] { ',' }, 4);
        if (parts.Length < 4) continue;
        if (!int.TryParse(parts[0], out int r)) continue;
        if (!int.TryParse(parts[1], out int c)) continue;
        string type = parts[2];
        string val = parts[3];
        if (r < 0 || r >= ints.GetLength(0) || c < 0 || c >= ints.GetLength(1)) continue;
        if (type == "STR")
        {
            if (IsBase64String(val))
            {
                strings[r, c] = Encoding.UTF8.GetString(Convert.FromBase64String(val));
            }
            else
            {
                strings[r, c] = val;
            }
            ints[r, c] = 0;
            Assigned[r, c, 0] = true;
            Assigned[r, c, 1] = false;
        }
        else if (type == "INT")
        {
            if (int.TryParse(val, out int iv))
            {
                ints[r, c] = iv;
                strings[r, c] = null;
                Assigned[r, c, 1] = true;
                Assigned[r, c, 0] = false;
            }
        }
    }
}

static bool IsBase64String(string s)
{
    if (s == null) return false;
    if (s.Length == 0) return true; // treat empty string as valid base64 for our usage
    if (s.Length % 4 != 0) return false;
    int paddingCount = 0;
    for (int i = s.Length - 1; i >= 0 && s[i] == '='; i--) paddingCount++;
    if (paddingCount > 2) return false;
    for (int i = 0; i < s.Length - paddingCount; i++)
    {
        char ch = s[i];
        if (!(char.IsLetterOrDigit(ch) || ch == '+' || ch == '/')) return false;
    }
    for (int i = s.Length - paddingCount; i < s.Length; i++) if (s[i] != '=') return false;
    return true;
}






//----------------------------------------------------------------------------------------------------------------------------------------------------------------
