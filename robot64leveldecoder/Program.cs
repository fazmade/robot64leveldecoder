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
            decodesystem.noscalenames = convertdata[1].Split(' ');
            decodesystem.scalednames = convertdata[3].Split(' ');
            decodesystem.noscale2names = convertdata[5].Split(' ');

            string[] ASSHOLE;
            //aaaaa this is proabbly stupid.
            decodesystem.noscaletypes = new levelobject.optiontype[decodesystem.noscalenames.Length];
            for (int i = 0; i < decodesystem.noscalenames.Length; i++)
                decodesystem.noscaletypes[i] = levelobject.optiontype.noopt;
            ASSHOLE = convertdata[7].Split(' ');
            foreach (string item in ASSHOLE)
            {
                string[] splat = item.Split('|');
                decodesystem.noscaletypes[int.Parse(splat[0])] = (levelobject.optiontype)Array.IndexOf(levelobject.optiontypenames, splat[1]);
            }
            decodesystem.scaledtypes = new levelobject.optiontype[decodesystem.scalednames.Length];
            for (int i = 0; i < decodesystem.scalednames.Length; i++)
                decodesystem.scaledtypes[i] = levelobject.optiontype.abool;
            ASSHOLE = convertdata[9].Split(' ');
            foreach (string item in ASSHOLE)
            {
                string[] splat = item.Split('|');
                decodesystem.scaledtypes[int.Parse(splat[0])] = (levelobject.optiontype)Array.IndexOf(levelobject.optiontypenames, splat[1]);
            }
            decodesystem.noscale2types = new levelobject.optiontype[decodesystem.noscale2names.Length];
            for (int i = 0; i < decodesystem.noscale2names.Length; i++)
                decodesystem.noscale2types[i] = levelobject.optiontype.noopt;
            ASSHOLE = convertdata[11].Split(' ');
            foreach (string item in ASSHOLE)
            {
                string[] splat = item.Split('|');
                decodesystem.noscale2types[int.Parse(splat[0])] = (levelobject.optiontype)Array.IndexOf(levelobject.optiontypenames, splat[1]);
            }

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
                        case "decode":
                            currentloaded = decodesystem.decode_level(parameter);
                            Console.WriteLine("decoded level probably");
                            Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
                            break;
                        case "decodetxt":
                            if (!File.Exists(parameter))
                                Console.WriteLine("file doesn't exist!");
                            else if (Path.GetExtension(parameter) != ".txt")
                                Console.WriteLine("not a txt file!");
                            else
                            {
                                currentloaded = decodesystem.decode_level(File.ReadAllText(parameter));
                                Console.WriteLine("decoded level probably");
                                Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
                            }
                            break;
                        case "savepr6l":
                            if (Path.GetExtension(parameter) != ".pr6l")
                                Console.WriteLine("not a pr6l file!");
                            else
                            {
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, decodesystem.save_pr6l(currentloaded));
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
                            Console.WriteLine("comnand list:\ndecode: load a rb64 level code\ndecodetxt: load a rb64 level code from a text file\nsavepr6l: save a loaded level in the portable robot 64 level format");
                            Console.WriteLine("d: decode a single number\ndc: decode a single digit\nverbose: toggle printing extra info\nloadpr6l: load a portable robot 64 level file\nrecode: convert a level to a code\nrecodetxt: convert a level to a code and save it to a text file");
                            Console.WriteLine("pr6ltotxt: load a pr6l file and save the code to a text file\ntxttopr6l: decode a text file with a level code and save it to a pr6l file\nrotationcheck: debug option; test for differences in rotation");
                            break;
                        case "verbose":
                            decodesystem.verbose = !decodesystem.verbose;
                            Console.WriteLine("print extra information: " + decodesystem.verbose);
                            break;
                        case "loadpr6l":
                            if (!File.Exists(parameter))
                                Console.WriteLine("file doesn't exist!");
                            else if (Path.GetExtension(parameter) != ".pr6l")
                                Console.WriteLine("not a pr6l file!");
                            else
                            {
                                currentloaded = decodesystem.load_pr6l(File.ReadAllLines(parameter));
                                Console.WriteLine("loaded level probably");
                                Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
                            }
                            break;
                        case "recode":
                            Console.WriteLine(decodesystem.recode_level(currentloaded));
                            break;
                        case "recodetxt":
                            if (Path.GetExtension(parameter) != ".txt")
                                Console.WriteLine("not a txt file!");
                            else
                            {
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, decodesystem.recode_level(currentloaded));
                                Console.WriteLine("wrote data to " + Path.GetFileName(parameter));
                            }
                            break;
                        case "pr6ltotxt":
                            if (!File.Exists(parameter))
                                Console.WriteLine("file doesn't exist!");
                            else if (Path.GetExtension(parameter) != ".pr6l")
                                Console.WriteLine("not a pr6l file!");
                            else
                            {
                                currentloaded = decodesystem.load_pr6l(File.ReadAllLines(parameter));
                                Console.WriteLine("loaded level probably");
                                Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
                                parameter = Path.ChangeExtension(parameter, ".txt");
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, decodesystem.recode_level(currentloaded));
                                Console.WriteLine("wrote data to " + Path.GetFileName(parameter));
                            }
                            break;
                        case "txttopr6l":
                            if (!File.Exists(parameter))
                                Console.WriteLine("file doesn't exist!");
                            else if (Path.GetExtension(parameter) != ".txt")
                                Console.WriteLine("not a txt file!");
                            else
                            {
                                currentloaded = decodesystem.decode_level(File.ReadAllText(parameter));
                                Console.WriteLine("decoded level probably");
                                Console.WriteLine("amount of objects: " + currentloaded.levelobjects.Count);
                                parameter = Path.ChangeExtension(parameter, ".pr6l");
                                if (!File.Exists(parameter))
                                    File.Create(parameter).Dispose();
                                File.WriteAllText(parameter, decodesystem.save_pr6l(currentloaded));
                                Console.WriteLine("wrote data to " + Path.GetFileName(parameter));
                            }
                            break;
                        case "rotationcheck":
                            decodesystem.rotationcheck = !decodesystem.rotationcheck;
                            Console.WriteLine("rotation check: " + decodesystem.rotationcheck);
                            break;
                        default:
                            Console.WriteLine(inputspl[0] + " not a command bro!");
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
