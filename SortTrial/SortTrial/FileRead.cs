using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortTrial
{
    static class FileRead
    {
        private static List<char> ListDividers = new List<char>() { ' ', ',', '!', '?', '\t' };
        private static List<string> FileUnchanged = new List<string>();
        private static string FileChanged = "";
        private static int CurrentIndex = 0;
        public static void ProcessFile(string filepath)
        {
            FileUnchanged.Clear();
            FileChanged = "";
            CurrentIndex = 0;
            StringBuilder sb = new StringBuilder();
            using (var reader = new StreamReader(filepath))
            {
                string buffer;
                while ((buffer = reader.ReadLine()) != null)
                {
                    FileUnchanged.Add(buffer);
                    sb.Append(buffer);
                    sb.Append(" ");
                }
            }
            FileChanged = sb.ToString();
        }
        private static bool IsDivider(char value)
        {
            foreach (char c in ListDividers)
                if (c == value) return true;
            return false;
        }
        public static string GetNextAsText()
        {
            string word = "";
            bool Working = true;
            while (CurrentIndex < FileChanged.Length && Working)
            {
                if (!IsDivider(FileChanged[CurrentIndex]))
                    word += FileChanged[CurrentIndex];
                else
                    if (word.Length > 0)
                    Working = false;
                CurrentIndex++;
            }
            return word;
        }
        public static dynamic GetNextAsValue()
        {
            string word = GetNextAsText();
            if (int.TryParse(word, out int valueint))
                return valueint;
            if (float.TryParse(word, out float valuefloat))
                return valuefloat;
            if (word.Length == 1) return word[0];
            if (word.Length == 0) return null;
            return word;
        }
        public static bool EndOfFile()
        {
            int LastIndex = CurrentIndex;
            string word = GetNextAsText();
            if (word == null) return true;
            else
            {
                CurrentIndex = LastIndex;
                return false;
            }
        }
        public static void ReplaceDividers(char[] dividers)
        {
            ListDividers.Clear();
            for (int i = 0; i < dividers.Length; i++)
                ListDividers.Add(dividers[i]);
        }
        public static string ViewFile(int line = -1)
        {
            string ret;
            if (line >= 0)
                ret = FileUnchanged[line < FileUnchanged.Count ? line : FileUnchanged.Count - 1];
            else
            {
                StringBuilder sb = new StringBuilder();
                foreach (string s in FileUnchanged) sb.Append(s);
                ret = sb.ToString();
            }
            return ret;
        }
    }
}
