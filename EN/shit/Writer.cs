// ============================================================
// FileManager — English Edition
// Version: beta (deprecated, kept for reference only)
// Author : Yan_Canghai
// License: MIT (see LICENSE in the release root)
//
// 说明 / Notes
//   对应 CN\beta\Writer.cs（现为 CN\shit，已废弃）
//   与中文原版只有一处差异：补上了 using 和 public，
//   否则这个文件在任何项目里都无法被外部引用。
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;

namespace FileManager
{
    /// <summary>写文件：追加一行。</summary>
    public class FileWriter
    {
        public static void Write(string file, string message)
        {
            using (StreamWriter wrt = new StreamWriter(file, true))
            {
                wrt.WriteLine(message);
            }
        }
    }

    /// <summary>读文件：返回行列表。出错时打印提示并返回空列表。</summary>
    public class FileReader
    {
        public static List<string> ReadLines(string file)
        {
            try
            {
                List<string> lines = new List<string>();

                using (StreamReader wrr = new StreamReader(file))
                {
                    string? line;
                    while ((line = wrr.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                }

                return lines;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
                return new List<string>();
            }
        }
    }

    /// <summary>读文件：逐行打印。出错时打印提示。</summary>
    public class FileTextReader
    {
        public static void PrintLines(string file)
        {
            try
            {
                using (StreamReader wrr = new StreamReader(file))
                {
                    string? line;
                    while ((line = wrr.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file: {ex.Message}");
            }
        }
    }
}
