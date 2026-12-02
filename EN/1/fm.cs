// ============================================================
// FileManager — English Edition
// Version: v1
// Author : Yan_Canghai
// License: MIT (see LICENSE in the release root)
//
// 说明 / Notes
//   对应 CN\1\fm.cs。
//   与中文原版的差异只有一处：补上了 using 和 public，
//   否则这个文件无法被外部项目引用。
//   方法签名（void / List 返回值）与中文版一致。
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;

namespace FileManager
{
    /// <summary>写文件。没有返回值，出错也不会告诉你。</summary>
    public class FileWriter
    {
        /// <summary>在文件末尾追加一行。</summary>
        public static void AppendLine(string file, string message)
        {
            using (StreamWriter wrt = new StreamWriter(file, true))
            {
                wrt.WriteLine(message);
            }
        }

        /// <summary>覆盖整个文件，写入一行。</summary>
        public static void OverwriteLine(string file, string message)
        {
            using (StreamWriter wrt = new StreamWriter(file))
            {
                wrt.WriteLine(message);
            }
        }
    }

    /// <summary>读文件。出错时打印提示，不向上报告。</summary>
    public class FileReader
    {
        /// <summary>按行读取。出错时打印提示并返回空列表。</summary>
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

        /// <summary>逐行打印。出错时打印提示。</summary>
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

    /// <summary>创建文件。</summary>
    public class FileCreator
    {
        /// <summary>创建一个空文件（0 字节）。文件已存在则清空。</summary>
        public static void Create(string file)
        {
            File.WriteAllText(file, "");
        }

        /// <summary>
        /// 创建带随机前缀的空文件。
        /// 注意：这是 v1 的原样行为，前缀直接拼在路径前面，
        /// 传入带目录的路径时会得到非法路径。v2 已移除该方法。
        /// </summary>
        public static void CreateUnique(string file)
        {
            Random random = new Random();
            int i = random.Next(10000, 65535);
            int i1 = random.Next(0, 10000);

            File.WriteAllText($"{i1}_{i}_{file}", "");
        }
    }
}
