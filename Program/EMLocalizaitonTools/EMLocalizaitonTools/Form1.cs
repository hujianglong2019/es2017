using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Reflection;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace EMLocalizaitonTools
{
    public partial class Form1 : Form
    {
        public List<string> _languageNames;
        public List<FileInfo> _localFileInfos;
        public List<DataTable> _localData;
        public Form1()
        {
            InitializeComponent();

            _localFileInfos = GetLocalFiles();
            _localData = new List<DataTable>();
            for (int i=0;i< _localFileInfos.Count;i++)
            {
                string[] names = _localFileInfos[i].Name.Split('_');
                this.listBox1.Items.Add(names[names.Length-1]);
                _localData.Add(LoadLocalizationFileToData(_localFileInfos[i]));
            }

            this.listBox1.SelectedIndex = 0;


        }

        private DataTable LoadLocalizationFileToData(FileInfo fileInfo)
        {
 
            XSSFWorkbook book = new XSSFWorkbook();

            #region//初始化信息  
            try
            {
                using (FileStream file = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
                {
                    book = new XSSFWorkbook(file);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + fileInfo.Name, "error");
                throw e;
            }
            #endregion

            NPOI.SS.UserModel.ISheet sheet = book.GetSheetAt(0);
            System.Collections.IEnumerator rows = sheet.GetRowEnumerator();

            DataTable dt = new DataTable();
            for (int j = 0; j < (sheet.GetRow(0).LastCellNum); j++)
            {
                dt.Columns.Add(Convert.ToChar(((int)'A') + j).ToString());
            }
            dt.Columns[0].ReadOnly = true;

            while (rows.MoveNext())
            {
                XSSFRow row = (XSSFRow)rows.Current;
                DataRow dr = dt.NewRow();
                for (int i = 0; i < row.LastCellNum; i++)
                {
                    NPOI.SS.UserModel.ICell cell = row.GetCell(i);
                    string cellValue = "";
                    if (cell != null)
                    {
                        cellValue = cell.ToString();
                    }
                    dr[i] = cellValue;
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private string GetLocalizationFilePath()
        {
            string path = Assembly.GetExecutingAssembly().Location;
            path = path.Substring(0, path.LastIndexOf('\\'));
            path = Path.Combine(path, "LocalizationFiles");
            if (!Directory.Exists(path))
            {
                MessageBox.Show("path error:" + path, "error", MessageBoxButtons.OK);
            }
            return path;
        }

        private List<FileInfo> GetLocalFiles()
        {
            string path = GetLocalizationFilePath();

            DirectoryInfo dir = new DirectoryInfo(path);
            FileInfo[] inf = dir.GetFiles("*.xlsx",SearchOption.AllDirectories);
            List<FileInfo> FileInfos = new List<System.IO.FileInfo>();
            foreach (FileInfo finf in inf)
            {
                if (finf.Extension.Equals(".xlsx") && !finf.Name.Equals("Localization_ExportDefine.xlsx"))
                {
                    FileInfos.Add(finf);
                }
            }

            return FileInfos;
        }

        private FileInfo GetLocalDefineFile()
        {
            string path = GetLocalizationFilePath();

            DirectoryInfo dir = new DirectoryInfo(path);
            FileInfo[] inf = dir.GetFiles();
            FileInfo exportDefine = null;
            foreach (FileInfo finf in inf)
            {
                if (finf.Extension.Equals(".xlsx") && finf.Name.Equals("Localization_ExportDefine.xlsx"))
                {
                    exportDefine = finf;
                }
            }
            return exportDefine;
        }

        private void Export_Click(object sender, EventArgs e)
        {
            List<FileInfo> FileInfos = GetLocalFiles();
            FileInfo exportDefine = GetLocalDefineFile();
            if(exportDefine==null)
            {
                MessageBox.Show("can find file Localization_ExportDefine.xlsx!");
            }

            _languageNames = LoadExportDefine(exportDefine,"");
            Dictionary<string, LocalizationData> localizationData = new Dictionary<string, LocalizationData>();
            foreach (var localFile in FileInfos)
            {
                Dictionary<string, LocalizationData> data = LoadLocalizationFile(localFile);
                foreach(var d in data)
                {
                    if(!localizationData.ContainsKey(d.Key))
                    {
                        localizationData.Add(d.Key,d.Value);
                    }
                }
            }

            for(int i=0;i< _languageNames.Count;i++)
            {
                WriteLocalizationLuaFile("", _languageNames[i], localizationData);
                WriteLocalizationShenHeFile("", _languageNames[i], localizationData);
            }

       

            MessageBox.Show("Localization file export to game succeed!");
        }

        private List<string> LoadExportDefine(FileInfo fileInfo,string savePath)
        {
            XSSFWorkbook book = new XSSFWorkbook();

            #region//初始化信息  
            try
            {
                using (FileStream file = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
                {
                    book = new XSSFWorkbook(file);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + fileInfo.Name, "error");
                throw e;
            }
            #endregion

            NPOI.SS.UserModel.ISheet sheet = book.GetSheetAt(0);
            System.Collections.IEnumerator rows = sheet.GetRowEnumerator();
            DataTable dt = new DataTable();
            for (int j = 0; j < (sheet.GetRow(0).LastCellNum); j++)
            {
                dt.Columns.Add(Convert.ToChar(((int)'A') + j).ToString());
            }

            List<string> languageNames = new List<string>();
            List<string> languageNamesForDisplay = new List<string>();
            List<int> languageEnable= new List<int>();

            rows.MoveNext();
            while (rows.MoveNext())
            {
                XSSFRow row = (XSSFRow)rows.Current;
                DataRow dr = dt.NewRow();
                NPOI.SS.UserModel.ICell cell = row.GetCell(0);
                if (cell != null)
                {
                    languageNames.Add(cell.ToString());
                }

                NPOI.SS.UserModel.ICell cell2 = row.GetCell(1);
                if (cell2 != null)
                {
                    languageNamesForDisplay.Add(cell2.ToString());
                }

                NPOI.SS.UserModel.ICell cell3 = row.GetCell(2);
                if (cell3 != null)
                {
                    languageEnable.Add(int.Parse(cell3.ToString()));
                }
            }

            string fileName = "CfgLocalization_ExportDefine";
            string fullPath = Path.Combine(savePath, fileName + ".lua");

            if(File.Exists(fullPath))
            {
                // 检查文件是否为只读
                if ((File.GetAttributes(fullPath) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    // 如果是将文件的属性设置为Normal
                    File.SetAttributes(fullPath, FileAttributes.Normal);
                }

                File.Delete(fullPath);
            }


            FileStream fs = new FileStream(fullPath, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);

            sw.WriteLine(fileName + "={");

            /*["chinese"]={
		    id="chinese",
		    name="中文",
	        },*/

            for (int i=0;i< languageNames.Count;i++)
            {
                sw.WriteLine("[" + (i+1) + "] ={");
                sw.WriteLine("id=\"" + languageNames[i] + "\",");
                sw.WriteLine("name=\"" + languageNamesForDisplay[i] + "\",");
                sw.WriteLine("enable=" + languageEnable[i] + ",");
                sw.WriteLine("},");
            }

            sw.WriteLine("}");

            //清空缓冲区
            sw.Flush();
            //关闭流
            sw.Close();
            fs.Close();

            return languageNames;
        }

        private Dictionary<string,LocalizationData> LoadLocalizationFile(FileInfo fileInfo)
        {
            Dictionary<string, LocalizationData> data = new Dictionary<string, LocalizationData>();

            XSSFWorkbook book = new XSSFWorkbook();
 
            #region//初始化信息  
            try
            {
                using (FileStream file = new FileStream(fileInfo.FullName, FileMode.Open, FileAccess.Read))
                {
                    book = new XSSFWorkbook(file);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message + fileInfo.Name, "error");
                throw e;
            }
            #endregion

            for(int booki = 0; booki < book.NumberOfSheets; booki++)
            {
                NPOI.SS.UserModel.ISheet sheet = book.GetSheetAt(booki);
                System.Collections.IEnumerator rows = sheet.GetRowEnumerator();

                //not care about 3rd row
                rows.MoveNext();

                //row 2 check language name
                rows.MoveNext();

                Dictionary<int, string> languageInRowPositon = new Dictionary<int, string>();

                XSSFRow rowLanguage = (XSSFRow)rows.Current;
                for (int i = 0; i < rowLanguage.LastCellNum; i++)
                {
                    NPOI.SS.UserModel.ICell cell = rowLanguage.GetCell(i);
                    if (cell != null)
                    {
                        string languageName = cell.ToString();
                        if (_languageNames.Contains(languageName) && !languageInRowPositon.ContainsKey(i))
                        {
                            languageInRowPositon.Add(i, languageName);
                        }
                    }
                }

                //row 3 not used
                rows.MoveNext();

                while (rows.MoveNext())
                {
                    XSSFRow row = (XSSFRow)rows.Current;

                    NPOI.SS.UserModel.ICell cellKey = row.GetCell(0);
                    if (cellKey == null || cellKey.ToString() == "")
                    {
                        continue;
                    }

                    string key = cellKey.ToString();
                    if (data.ContainsKey(key))
                    {
                        MessageBox.Show("\"" + key + "\" :local key repeated in file " + fileInfo.Name, "error");
                        continue;
                    }

                    data.Add(key, new LocalizationData(key));
                    for (int i = 1; i < row.LastCellNum; i++)
                    {
                        NPOI.SS.UserModel.ICell cell = row.GetCell(i);
                        string cellValue = "";
                        if (cell != null)
                        {
                            cellValue = cell.ToString();
                        }

                        if (languageInRowPositon.ContainsKey(i))
                            data[key].languageToStr.Add(languageInRowPositon[i], cellValue);
                    }

                }
            }

            return data;
        }

        //DataTable To Excel
        public static bool DataTableToExcel(DataTable dt,FileInfo file)
        {
            bool result = false;
            IWorkbook workbook = null;
            FileStream fs = null;
            IRow row = null;
            ISheet sheet = null;
            ICell cell = null;
            try
            {
                if (dt != null && dt.Rows.Count > 0)
                {
                    workbook = new XSSFWorkbook();
                    sheet = workbook.CreateSheet("Sheet0");//创建一个名称为Sheet0的表  
                    int rowCount = dt.Rows.Count;//行数  
                    int columnCount = dt.Columns.Count;//列数  

                    //设置列头  
                    row = sheet.CreateRow(0);//excel第一行设为列头  
                    for (int c = 0; c < columnCount; c++)
                    {
                        cell = row.CreateCell(c);
                        cell.SetCellValue(dt.Columns[c].ColumnName);
                    }

                    //设置每行每列的单元格,  
                    for (int i = 0; i < rowCount; i++)
                    {
                        row = sheet.CreateRow(i + 1);
                        for (int j = 0; j < columnCount; j++)
                        {
                            cell = row.CreateCell(j);//excel第二行开始写入数据  
                            cell.SetCellValue(dt.Rows[i][j].ToString());
                        }
                    }
                    using (fs = File.OpenWrite(file.FullName))
                    {
                        workbook.Write(fs);//向打开的这个xls文件中写入数据  
                        result = true;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                if (fs != null)
                {
                    fs.Close();
                }
                return false;
            }
        }

        public void WriteLocalizationLuaFile(string path,string languageName, Dictionary<string, LocalizationData> data)
        {
            string fileName = "CfgLocalization_" + languageName.ToLower();

            string fullPath =  Path.Combine(path, fileName+ ".lua");

            if (File.Exists(fullPath))
            {
                // 检查文件是否为只读
                if ((File.GetAttributes(fullPath) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    // 如果是将文件的属性设置为Normal
                    File.SetAttributes(fullPath, FileAttributes.Normal);
                }

                File.Delete(fullPath);
            }

            FileStream fs = new FileStream(fullPath, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);
             
            sw.WriteLine(fileName + "={");

            /*
            ["word.newgame"] ={
                id="word.newgame",
                default="New Game",
                chinese="新建游戏",
                },
            */

            foreach (var d in data)
            {
                sw.WriteLine("[\"" + d.Key + "\"] ={");
                sw.WriteLine("id=\"" + d.Value.key + "\",");
                sw.WriteLine("default=\"" + d.Value.languageToStr["english"] + "\",");

                if(!d.Value.languageToStr.ContainsKey(languageName))
                {
                    sw.WriteLine(languageName.ToLower() + "=\"" + "" + "\",");
                }
                else
                {
                    sw.WriteLine(languageName.ToLower() + "=\"" + d.Value.languageToStr[languageName] + "\",");
                }
               
                sw.WriteLine("},");
            }

            sw.WriteLine("}");

            //清空缓冲区
            sw.Flush();
            //关闭流
            sw.Close();
            fs.Close();
        }

        public void WriteLocalizationShenHeFile(string path, string languageName, Dictionary<string, LocalizationData> data)
        {
            string fileName = "CfgLocalization_ShenHe_"  +languageName.ToLower(); ;

            string fullPath = Path.Combine(path, fileName + ".txt");

            if (File.Exists(fullPath))
            {
                // 检查文件是否为只读
                if ((File.GetAttributes(fullPath) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    // 如果是将文件的属性设置为Normal
                    File.SetAttributes(fullPath, FileAttributes.Normal);
                }

                File.Delete(fullPath);
            }

            FileStream fs = new FileStream(fullPath, FileMode.Create);
            StreamWriter sw = new StreamWriter(fs);

            //sw.WriteLine(fileName + "={");

            /*
            ["word.newgame"] ={
                id="word.newgame",
                default="New Game",
                chinese="新建游戏",
                },
            */

            foreach (var d in data)
            {
               // sw.WriteLine("[\"" + d.Key + "\"] ={");
               // sw.WriteLine("id=\"" + d.Value.key + "\",");
                //sw.WriteLine("default=\"" + d.Value.languageToStr["english"] + "\",");

                if (!d.Value.languageToStr.ContainsKey(languageName))
                {
                   // sw.WriteLine(languageName.ToLower() + "=\"" + "" + "\",");
                }
                else
                {
                    sw.WriteLine(d.Value.languageToStr[languageName]);
                }

                //sw.WriteLine("},");
            }

            //iteLine("}");

            //清空缓冲区
            sw.Flush();
            //关闭流
            sw.Close();
            fs.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.dataGridView1.DataSource = _localData[this.listBox1.SelectedIndex];
            this.button2.Text = "Save " + this.listBox1.SelectedItem.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTableToExcel(_localData[this.listBox1.SelectedIndex],this._localFileInfos[this.listBox1.SelectedIndex]);
        }
    }
}
