using System;
using System.Collections.Generic;
using System.IO;

namespace 文件管理工具
{
    public class 写文件
    {
        public static bool 追加写入(string file, string message)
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

        public static bool 覆盖写入(string file, string message)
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

    public class 读文件
    {
        public static bool 列表返回(string file, out List<string> lines)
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

        public static bool 输出返回(string file)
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

    public class 创文件
    {
        public static bool 覆盖文件(string file)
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
