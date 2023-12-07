using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPGCreator
{
    internal class Filework
    {
        static public void CreateDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        static public void WriteFile(string path, string text, bool cleartext = true)
        {
            if (!File.Exists(path))
            {
                string path_dir = "";
                string[] path_detail = path.Split('/');
                for (int i = 0; i < path_detail.Length-1; i++)
                {
                    if (i != 0){
                        path_dir = path_dir+"/"+path_detail[i];
                    }
                    else
                    {
                        path_dir = path_detail[i];
                    }
                }
                CreateDirectory(path_dir);
                File.Create(path).Close();
                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine(text);
                }
            }
            else
            {
                if (cleartext) { File.Create(path).Close(); }
                using (StreamWriter sw = File.AppendText(path))
                {
                    sw.WriteLine(text);
                }
            }
        }

        static public string ReadFile(string path)
        {
            string result = null;
            if (File.Exists(path))
            {
                StreamReader sr = new StreamReader(path);
                result = sr.ReadLine();
            }

            return result;
        }
    }
}
