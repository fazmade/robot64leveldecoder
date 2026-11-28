using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace robot64leveldecoder
{
    internal class Program
    {
        private static a_level currentloaded;
        private static decodesystem decoder;
        static void Main(string[] args)
        {
            decoder = new decodesystem();
            Console.WriteLine("HI");
            try
            {
                while (true)
                {
                    string inputstr = Console.ReadLine();
                    if (inputstr.Length == 0)
                        continue;
                    string[] inputspl = inputstr.Split(' ');
                    string parameter = inputstr.Substring(inputspl[0].Length + 1);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    switch (inputspl[0])
                    {
                        case "loadcode":
                            currentloaded = decoder.decode_level(parameter);
                            break;
                        case "savetxt":
                            if (Path.GetExtension(parameter) != ".txt")
                                Console.WriteLine("not a txt file!");
                            else
                            {
                                StringBuilder dabuilder = new StringBuilder();
                                dabuilder.AppendLine("theme=" + currentloaded.skyboxid);
                                foreach (levelobject obg in currentloaded.levelobjects)
                                {
                                    dabuilder.AppendLine("-");
                                    dabuilder.AppendLine("objectid=" + obg.objectid);
                                    dabuilder.AppendLine("posx=" + obg.posx);
                                    dabuilder.AppendLine("posy=" + obg.posy);
                                    dabuilder.AppendLine("posz=" + obg.posz);
                                    dabuilder.AppendLine("scalex=" + obg.scalex);
                                    dabuilder.AppendLine("scaley=" + obg.scaley);
                                    dabuilder.AppendLine("scalez=" + obg.scalez);
                                    dabuilder.AppendLine("rotx=" + obg.rotx);
                                    dabuilder.AppendLine("roty=" + obg.roty);
                                    dabuilder.AppendLine("rotz=" + obg.rotz);
                                    dabuilder.AppendLine("settings=" + obg.settings);
                                }
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, dabuilder.ToString());
                            }
                            break;
                    }
                    Console.ResetColor();
                }
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.ToString());
                Console.ResetColor();
                Console.WriteLine("press any key to exit... ):");
                Console.ReadKey();
            }
        }
    }
}
