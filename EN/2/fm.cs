// ============================================================
// FileManager — English Edition
// Version: v2
// Author : Yan_Canghai
// License: MIT (see LICENSE in the release root)
//
// 说明 / Notes
//   对应 CN\2\fm.cs，方法签名与行为完全一致。
//   与 v1 的差别：
//     - 所有方法统一返回 bool
//     - ReadLines 额外用 out 返回行列表
//     - 类改为 public，可被外部项目引用
//     - PrintLines 会输出行号与统计（调试用途）
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;

namespace FileManager
{
    /// <summary>写文件。成功返回 true，失败返回 false。</summary>
    public class FileWriter
    {
        /// <summary>在文件末尾追加一行（自动带换行）。</summary>
        public static bool AppendLine(string file, string message)
        {
            try
            {
                using (StreamWriter wrr = new StreamWriter(file, true))
                {
                    try
                    {
                        wrr.WriteLine(message);
                        return true;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        /// <summary>覆盖整个文件，写入一行（自动带换行）。</summary>
        public static bool OverwriteLine(string file, string message)
        {
            try
            {
                using (StreamWriter wrr = new StreamWriter(file, false))
                {
                    try
                    {
                        wrr.WriteLine(message);
                        return true;
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>读文件。</summary>
    public class FileReader
    {
        /// <summary>按行读取。成功返回 true 并通过 out 带回行列表。</summary>
        public static bool ReadLines(string file, out List<string> lines)
        {
            lines = new List<string>();

            try
            {
                using (StreamReader wrr = new StreamReader(file))
                {
                    string? line;
                    while ((line = wrr.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                }

                return true;
            }
            catch (Exception)
            {
                lines = new List<string>();
                return false;
            }
        }

        /// <summary>
        /// 逐行打印，输出格式为调试用途：
        ///   内容行  "line0:xxx"
        ///   统计行  黄色显示 "END,File length:N" 与 "PRINT:N"
        /// 注意：输出被重定向时颜色不生效。
        /// </summary>
        public static bool PrintLines(string file)
        {
            try
            {
                int a = File.ReadAllLines(file).Length;
                int i = 0;

                using (StreamReader wrr = new StreamReader(file))
                {
                    string? line;

                    while ((line = wrr.ReadLine()) != null)
                    {
                        Console.WriteLine($"line{i}:{line}");
                        i++;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("END,File length:" + a);
                    Console.WriteLine($"PRINT:{i}");
                    Console.ResetColor();
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>创建 / 清空文件。</summary>
    public class FileCreator
    {
        /// <summary>把文件清空为 0 字节。文件不存在则创建。</summary>
        public static bool Clear(string file)
        {
            try
            {
                File.WriteAllText(file, "");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
