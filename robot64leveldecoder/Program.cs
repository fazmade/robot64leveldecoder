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
        //private static decodesystem decoder;
        static void Main(string[] args)
        {
            //decoder = new decodesystem();
            string[] convertdata = File.ReadAllLines(Path.Combine(Directory.GetCurrentDirectory(),"convertdata.txt"));
            string[] ASSHOLE = convertdata[1].Split(' ');
            decodesystem.coloredblockids = new uint[ASSHOLE.Length];
            for (int i = 0; i < ASSHOLE.Length; i++)
                decodesystem.coloredblockids[i] = decodesystem.decode2chars(ASSHOLE[i]);
            decodesystem.noscalenames = convertdata[3].Split(' ');
            decodesystem.scalednames = convertdata[5].Split(' ');
            decodesystem.noscale2names = convertdata[7].Split(' ');
            Console.WriteLine("HI");
            try
            {
                while (true)
                {
                    string inputstr = Console.ReadLine();
                    if (inputstr.Length == 0)
                        continue;
                    string[] inputspl = inputstr.Split(' ');
                    string parameter = string.Empty;
                    if (inputspl.Length > 1)
                        parameter = inputstr.Substring(inputspl[0].Length + 1);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    switch (inputspl[0])
                    {
                        case "loadcode":
                            currentloaded = decodesystem.decode_level(parameter);
                            Console.WriteLine("decoded level probably");
                            Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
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
                                    dabuilder.Append(obg.gettxt());
                                }
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, dabuilder.ToString());
                                Console.WriteLine("wrote data to " + Path.GetFileName(parameter));
                            }
                            break;
                        case "d":
                            Console.WriteLine(decodesystem.decode2chars(parameter));
                            break;
                        case "dc":
                            Console.WriteLine(decodesystem.decodechar(parameter[0]));
                            break;
                        case "help":
                            Console.WriteLine("comnand list:\nloadcode: load a rb64 level code\nsavetxt: save a loaded level in a text format\nd: decode a single number\ndc: decode a single digit");
                            break;
                        case "verbose":
                            decodesystem.verbose = !decodesystem.verbose;
                            Console.WriteLine("print extra information: " + decodesystem.verbose);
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
