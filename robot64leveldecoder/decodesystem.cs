using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace robot64leveldecoder
{
    class decodesystem
    {
        private const string characterdigit = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
        public static uint decodechar(char character) => (uint)characterdigit.IndexOf(character);
        public static char recodechar(uint num) => characterdigit[(int)num];
        public static uint decode2chars(string twocharacters) => (decodechar(twocharacters[0]) * 64) + decodechar(twocharacters[1]);
        /*public static uint decode2chars(string twocharacters)
        {
            Console.WriteLine(twocharacters);
            Console.WriteLine((decodechar(twocharacters[0]) * 64) + decodechar(twocharacters[1]));
            return (decodechar(twocharacters[0]) * 64) + decodechar(twocharacters[1]);
        }*/
        public static uint decodenext1(ref string code)
        {
            uint decoded = decodechar(code[0]);
            if (verbose)
                Console.WriteLine(code[0].ToString() + " " + decoded);
            code = code.Substring(1);
            return decoded;
        }
        public static uint decodenext2(ref string code)
        {
            uint decoded = decode2chars(code.Substring(0, 2));
            if (verbose)
                Console.WriteLine(code.Substring(0, 2) + " " + decoded);
            code = code.Substring(2);
            return decoded;
        }
        public static string recode2chars(uint num) => characterdigit[(int)(num / 64)].ToString() + characterdigit[(int)(num % 64)];
        public static uint[] coloredblockids; //i don't feel like converting all of these manually so they're in convertdata.txt
        public static string[] noscalenames;
        public static string[] scalednames;
        public static string[] noscale2names;
        public static bool verbose = false;
        public static a_level decode_level(string code)
        {
            a_level thelevel = new a_level();
            thelevel.skyboxid = decodechar(code[1]);
            string[] parts = code.Split('-');
            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i];
                if (part != string.Empty)
                {
                    levelobject decodedobject = new levelobject();
                    decodedobject.decode(part);
                    thelevel.levelobjects.Add(decodedobject);
                }
            }
            return thelevel;
        }
    }
    class a_level
    {
        public uint skyboxid;
        public List<levelobject> levelobjects = new List<levelobject>();
    }
    class levelobject //Justaguywholooksatmyfavoriterobloxgameswikis aka Abnmostrosous03 is the GOAT https://robot-64.fandom.com/wiki/Level_Creator?commentId=4400000000000062584&replyId=4400000000000237645
    {
        public enum optiontype
        {
            noopt,
            abool,
            triplenum,
            npc,
            tele,
            doubool,
            triplenum_doubool,
            triplenum_tripool,
            triplenum_bool
        }
        public string objectname;
        public uint objectid;
        public optiontype myoptype;
        public int posx, posy, posz;
        public uint sclx, scly, sclz;
        public uint rotx, roty, rotz;
        public bool boolsetting, boolsetting2, boolsetting3;
        public uint numsetA, numsetB, numsetC;
        public string textual;
        public void decode(string code)
        {
            Console.WriteLine(code);
            objectid = decodesystem.decodenext2(ref code);
            if (decodesystem.verbose)
                Console.WriteLine("position");
            posx = (int)decodesystem.decodenext2(ref code) - 2048;
            posy = (int)decodesystem.decodenext2(ref code) - 2048;
            posz = (int)decodesystem.decodenext2(ref code) - 2048;
            if (decodesystem.verbose)
                Console.WriteLine("scale");
            sclx = decodesystem.decodenext2(ref code);
            scly = decodesystem.decodenext2(ref code);
            sclz = decodesystem.decodenext2(ref code);
            if (decodesystem.verbose)
                Console.WriteLine("rot");
            rotx = decodesystem.decodenext1(ref code);
            roty = decodesystem.decodenext1(ref code);
            rotz = decodesystem.decodenext1(ref code);
            if (decodesystem.verbose)
                Console.WriteLine("opt");
            switch (objectid)
            {
                case 0:
                    switch (sclx)
                    {
                        case 3: //AD = candy
                        case 15: //AP = island
                        case 16: //AQ = big island
                        case 29: //Ad = cactus
                            myoptype = optiontype.abool;
                            break;
                        case 5: //AF = pole
                        case 13: //AN = crayon
                            myoptype = optiontype.triplenum;
                            break;
                        case 36: //Ak = sheldon sign
                        case 37:
                        case 38:
                        case 39:
                        case 40:
                        case 41: //Ap = "J;?{%Q
                            myoptype = optiontype.npc;
                            break;
                        case 44: //As = teleporter
                            myoptype = optiontype.tele;
                            break;
                        default:
                            myoptype = optiontype.noopt;
                            break;
                    }
                    break;
                case 1:
                    switch (sclx)
                    {
                        case 4: //AE = metal roller
                        case 8: //AI = platform
                        case 14: //AO = chompin dude
                            myoptype = optiontype.triplenum;
                            break;
                        default:
                            myoptype = optiontype.noopt;
                            break;
                    }
                    break;
                case 9: //AJ = slippy block
                case 34: //Ai = leaf block
                case 37: //Al = build block
                case 38: //Am = honey block
                    myoptype = optiontype.doubool;
                    break;
                case 10: //AK = neo block
                case 31: //Af = glassy block
                    myoptype = optiontype.triplenum_doubool;
                    break;
                case 18: //AS = bright block
                    myoptype = optiontype.triplenum_tripool;
                    break;
                case 15: //AP = honey
                case 39: //An = gravity sphere
                case 40:
                case 41:
                case 42:
                case 43:
                case 44: //An = gravity custom
                    myoptype = optiontype.noopt;
                    break;
                default: //blocks
                    if (decodesystem.coloredblockids.Contains(objectid))
                        myoptype = optiontype.triplenum_bool;
                    else
                        myoptype = optiontype.abool;
                    break;
            }
            if (objectid == 0)
                objectname = decodesystem.noscalenames[sclx];
            else if (objectid == 1)
                objectname = decodesystem.noscale2names[sclx];
            else
                objectname = decodesystem.scalednames[objectid];
            switch (myoptype)
            {
                case optiontype.noopt:
                    break;
                case optiontype.abool:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    break;
                case optiontype.npc:
                    textual = code;
                    break;
                case optiontype.tele:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    numsetA = decodesystem.decodenext2(ref code);
                    break;
                case optiontype.doubool:
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_doubool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_tripool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    boolsetting2 = decodesystem.decodenext2(ref code) != 0;
                    boolsetting3 = decodesystem.decodenext2(ref code) != 0;
                    break;
                case optiontype.triplenum_bool:
                    numsetA = decodesystem.decodenext2(ref code);
                    numsetB = decodesystem.decodenext2(ref code);
                    numsetC = decodesystem.decodenext2(ref code);
                    boolsetting = decodesystem.decodenext2(ref code) != 0;
                    break;
            }
            //aaaa
        }
        public string gettxt()
        {
            StringBuilder dabuilder = new StringBuilder();
            dabuilder.AppendLine("object=" + objectname);
            dabuilder.AppendLine("posx=" + posx);
            dabuilder.AppendLine("posy=" + posy);
            dabuilder.AppendLine("posz=" + posz);
            if (objectid != 0 && objectid != 1)
            {
                dabuilder.AppendLine("sclx=" + sclx);
                dabuilder.AppendLine("scly=" + scly);
                dabuilder.AppendLine("sclz=" + sclz);
            }
            dabuilder.AppendLine("rotx=" + rotx);
            dabuilder.AppendLine("roty=" + roty);
            dabuilder.AppendLine("rotz=" + rotz);
            switch (myoptype)
            {
                case optiontype.noopt:
                    break;
                case optiontype.abool:
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    break;
                case optiontype.triplenum:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    break;
                case optiontype.npc:
                    dabuilder.AppendLine("text=" + textual);
                    break;
                case optiontype.tele:
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    break;
                case optiontype.doubool:
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    dabuilder.AppendLine("boolsetting2=" + boolsetting2);
                    break;
                case optiontype.triplenum_doubool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    dabuilder.AppendLine("boolsetting2=" + boolsetting2);
                    break;
                case optiontype.triplenum_tripool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    dabuilder.AppendLine("boolsetting2=" + boolsetting2);
                    dabuilder.AppendLine("boolsetting3=" + boolsetting3);
                    break;
                case optiontype.triplenum_bool:
                    dabuilder.AppendLine("numsetA=" + numsetA);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("numsetB=" + numsetB);
                    dabuilder.AppendLine("boolsetting=" + boolsetting);
                    break;
            }
            return dabuilder.ToString();
        }
    }
}
